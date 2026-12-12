const assert = require('node:assert/strict');
const fs = require('node:fs'), path = require('node:path'), http = require('node:http');
const { chromium } = require('../node_modules/playwright');
const root = path.resolve(__dirname, '..');
const server = http.createServer((req, res) => {
  const file = path.resolve(root, '.' + new URL(req.url, 'http://localhost').pathname);
  if (!file.startsWith(root + path.sep)) return res.writeHead(403).end();
  fs.readFile(file, (error, data) => {
    if (error) return res.writeHead(404).end();
    res.setHeader('Content-Type', { '.html': 'text/html', '.js': 'application/javascript', '.css': 'text/css' }[path.extname(file)] || 'application/octet-stream');
    res.end(data);
  });
});
let browser, passed = 0;
const check = (value, name) => { assert.ok(value, name); passed++; console.log('PASS ' + name); };
(async () => {
  await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
  browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1366, height: 1000 } });
  const inboxQueries = [], posts = [], errors = [];
  let failInbox = false, failInvite = false, failMetrics = false;
  await context.addInitScript(() => localStorage.setItem('journal_token', 'test-token'));
  await context.route('**/*', async route => {
    const request = route.request(), url = new URL(request.url());
    const json = (body, status = 200) => route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(body) });
    if (!url.pathname.includes('/api/')) return url.hostname === '127.0.0.1' ? route.continue() : route.abort();
    const endpoint = url.pathname.split('/api/')[1];
    if (endpoint === 'auth/profile') return json({ maNguoiDung: 2, hoTen: 'Biên tập viên thử', vaiTros: ['Ban biên tập'] });
    if (endpoint === 'desktop-editorial/metrics') return failMetrics ? json({ message: 'Không lấy được thống kê.' }, 503) : json({ tongBaiBao: 47, dangPhanBien: 13, canChinhSua: 8, daXuatBan: 21 });
    if (endpoint === 'workflows/inbox/page') {
      inboxQueries.push(url.searchParams.toString());
      if (failInbox) return json({ message: 'Mất kết nối hộp công việc.' }, 503);
      const page = Number(url.searchParams.get('page')), kind = url.searchParams.get('kind'), state = url.searchParams.get('state');
      const items = kind === 'Contact' ? [{ id: 'older', kind: 'Contact', state: 'Pending', payload: JSON.stringify({ Email: 'old@example.test', Message: 'Hồ sơ cũ cần phản hồi.' }) }] : [
        { id: 'broken', kind: 'Contact', state: 'Pending', payload: 'invalid JSON' },
        { id: 'queue-' + page, articleId: 342, kind: 'ReviewQueueExhausted', state: 'Exhausted', payload: JSON.stringify({ Round: 1, Message: '<img src=x onerror=window.injected=true>' }) }
      ];
      return json({ items, total: kind || state ? 1 : 41, page, pageSize: 20 });
    }
    if (endpoint === 'desktop-editorial/articles/342') return json({ maBaiBao: 342, tieuDe: 'Bài kiểm thử phản biện', trangThai: 'Đang phản biện' });
    if (endpoint === 'desktop-editorial/reviewers') {
      check(url.searchParams.get('maBaiBao') === '342', 'Candidate request uses the selected article for specialty and COI filtering');
      return json([1, 2, 3, 4, 5].map(i => ({ maNguoiDung: i, hoTen: 'Chuyên gia ' + i, email: `reviewer${i}@example.test` })));
    }
    if (endpoint.startsWith('phanbien/assign-')) {
      posts.push({ endpoint, data: request.postDataJSON() });
      return failInvite ? json({ message: 'Bài chưa sơ duyệt đạt.' }, 409) : json({ success: true, message: 'Đã tạo lời mời phản biện.' });
    }
    if (endpoint === 'workflows/article/342/screening') { posts.push({ endpoint, data: request.postDataBuffer().toString() }); return json({ success: true }); }
    return json({ message: 'Not found' }, 404);
  });
  const page = await context.newPage(); page.on('pageerror', e => errors.push(e.message));
  await page.goto('http://127.0.0.1:' + server.address().port + '/editorial-workflow.html');
  await page.waitForFunction(() => document.querySelector('#inbox-page').textContent.includes('41 hồ sơ'));
  check(await page.locator('#metric-total-count').innerText() === '47' && await page.locator('#metric-reviewing-count').innerText() === '13', 'Office statistics use all articles and the actual reviewing state');
  check((await page.locator('#inbox').innerText()).includes('không đọc được') && (await page.locator('#inbox').innerText()).includes('Hàng đợi'), 'Malformed payload does not hide the remaining records');
  check(!await page.evaluate(() => window.injected), 'Inbox payload is rendered as text');
  check(await page.locator('#final-work').isHidden(), 'Editorial staff cannot use final publication controls');
  await page.locator('#inbox-next').click(); await page.waitForFunction(() => document.querySelector('#inbox-page').textContent.includes('Trang 2/3'));
  check(inboxQueries.at(-1).includes('page=2'), 'Next page loads records from the server');
  await page.locator('#inbox-kind').selectOption('Contact'); await page.waitForFunction(() => document.querySelector('#inbox').textContent.includes('Hồ sơ cũ'));
  check(inboxQueries.at(-1).includes('page=1') && inboxQueries.at(-1).includes('kind=Contact'), 'Changing filter resets pagination and filters on the server');
  await page.locator('#inbox-state').selectOption('Pending'); await page.waitForFunction(() => document.querySelector('#inbox').getAttribute('aria-busy') === 'false');
  check(inboxQueries.at(-1).includes('state=Pending'), 'Pending filter reaches the API');
  failInbox = true; await page.locator('#refresh').click(); await page.waitForFunction(() => document.querySelector('#inbox-page').textContent.includes('Chưa tải được'));
  check((await page.locator('#inbox').innerText()).includes('Hồ sơ cũ') && await page.locator('#inbox-next').isDisabled(), 'Failed refresh preserves records and prevents stale pagination');
  failInbox = false; await page.locator('#refresh').click(); await page.waitForFunction(() => document.querySelector('#inbox-page').textContent.includes('Trang 1/1'));
  await page.locator('#inbox-kind').selectOption(''); await page.locator('#inbox-state').selectOption('');
  await page.waitForFunction(() => document.querySelector('#inbox-page').textContent.includes('41 hồ sơ'));
  await page.getByRole('button', { name: 'Mời chuyên gia thay thế', exact: true }).click();
  check(await page.locator('#direct-article').inputValue() === '342', 'Exhaustion shortcut opens the Web invitation form for the correct article');
  await page.locator('#direct-load').click(); await page.waitForFunction(() => document.querySelector('#direct-reviewer').options.length === 6);
  await page.locator('#direct-reviewer').selectOption('5');
  await page.locator('#direct-response').fill('2026-12-01'); await page.locator('#direct-completion').fill('2026-12-02');
  await page.locator('#direct-reason').fill('Cần ý kiến độc lập của chuyên gia thứ ba.');
  await page.locator('#review-direct button[type=submit]').click();
  check(posts.length === 0 && (await page.locator('#status').innerText()).includes('ít nhất 3 ngày'), 'Impossible review dates are rejected before sending');
  await page.locator('#direct-completion').fill('2026-12-21'); failInvite = true;
  await page.locator('#review-direct button[type=submit]').click(); await page.waitForFunction(() => document.querySelector('#status').textContent.includes('chưa sơ duyệt'));
  check(await page.locator('#direct-reason').inputValue() === 'Cần ý kiến độc lập của chuyên gia thứ ba.' && await page.locator('#review-direct button[type=submit]').isEnabled(), 'Rejected invitation preserves entered details and allows retry');
  failInvite = false; await page.locator('#review-direct button[type=submit]').click(); await page.waitForFunction(() => document.querySelector('#status').textContent.includes('Đã tạo lời mời'));
  check(posts.at(-1).data.maNguoiDungReviewer === 5 && posts.at(-1).data.maBaiBao === 342 && posts.at(-1).data.lyDoChiDinh.includes('thứ ba'), 'Direct invitation sends reviewer, article, round, deadlines and reason');
  await page.locator('#queue-article').fill('342'); await page.locator('#queue-load').click(); await page.waitForFunction(() => document.querySelector('#queue-reviewer-1').options.length === 6);
  for (let i = 1; i <= 4; i++) await page.locator('#queue-reviewer-' + i).selectOption(i === 4 ? '3' : String(i));
  await page.locator('#queue-response').fill('2026-12-01'); await page.locator('#queue-completion').fill('2026-12-21');
  const before = posts.length; await page.locator('#review-queue button[type=submit]').click();
  check(posts.length === before && (await page.locator('#status').innerText()).includes('khác nhau'), 'Queue rejects duplicate reviewers');
  await page.locator('#queue-reviewer-4').selectOption('4'); await page.locator('#review-queue button[type=submit]').click(); await page.waitForFunction(() => !document.querySelector('#review-queue button[type=submit]').disabled);
  assert.deepEqual(posts.at(-1).data.danhSachPhanBien.map(r => r.thuTuUuTien), [1, 2, 3, 4]); check(posts.at(-1).endpoint === 'phanbien/assign-priority-queue', 'Queue sends all four reviewers in priority order');
  await page.locator('#queue-article').fill('999');
  check(await page.locator('#queue-reviewer-1').inputValue() === '', 'Changing article clears candidate selection from the previous article');
  await page.locator('#article').fill('342'); await page.locator('#similarity').fill('23'); await page.locator('#single-source').fill('6');
  await page.locator('#screen-exception').check(); await page.locator('#exception-reason').fill('Trích dẫn hợp lệ đã được tòa soạn đối chiếu.');
  await page.locator('#screen-note').fill('Đã đối chiếu nội dung tương đồng với báo cáo.');
  await page.locator('#report').setInputFiles({ name: 'report.pdf', mimeType: 'application/pdf', buffer: Buffer.from('%PDF-1.4\nreport') });
  await page.locator('#screening button[type=submit]').click(); await page.waitForFunction(() => !document.querySelector('#screening button[type=submit]').disabled);
  check(posts.at(-1).data.includes('HighestSingleSourcePercent') && posts.at(-1).data.includes('ExceptionApproved') && posts.at(-1).data.includes('Trích dẫn hợp lệ'), 'Screening includes single-source measurement and explicit exception reason');
  failMetrics = true; await page.locator('#refresh').click(); await page.waitForFunction(() => document.querySelector('#metric-total-count').textContent === '—');
  check(await page.locator('#metric-reviewing-count').innerText() === '—', 'Failed statistics show unavailable values instead of fabricated zero counts');
  for (const width of [320, 375, 414, 768, 1024]) {
    await page.setViewportSize({ width, height: 1000 });
    check(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth + 1), `Visible editorial forms fit ${width}px`);
  }
  await page.screenshot({ path: path.resolve(root, '../output/editorial-workbench-20261011.png'), fullPage: true });
  check(errors.length === 0, 'No JavaScript errors: ' + errors.join(';'));
  console.log(JSON.stringify({ passed }));
})().catch(e => { console.error(e); process.exitCode = 1; }).finally(async () => { if (browser) await browser.close(); await new Promise(resolve => server.close(resolve)); });
