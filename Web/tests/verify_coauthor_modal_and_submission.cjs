const assert = require('node:assert/strict');
const path = require('node:path');
const fs = require('node:fs');
const http = require('node:http');
const { chromium } = require('../node_modules/playwright');

const root = path.resolve(__dirname, '..');
const server = http.createServer((req, res) => {
  const target = path.resolve(root, '.' + new URL(req.url, 'http://localhost').pathname);
  if (!target.startsWith(root + path.sep)) return res.writeHead(403).end();
  fs.readFile(target, (err, data) => {
    if (err) return res.writeHead(404).end();
    res.setHeader('Content-Type', {
      '.html': 'text/html',
      '.js': 'application/javascript',
      '.css': 'text/css',
      '.png': 'image/png'
    }[path.extname(target)] || 'application/octet-stream');
    res.end(data);
  });
});

(async () => {
  await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
  const base = 'http://127.0.0.1:' + server.address().port;
  console.log('Testing server running at:', base);

  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1366, height: 900 } });

  const user = {
    maNguoiDung: 278,
    hoTen: 'Nguyễn Minh Châu',
    email: 'nguyenminhchau@journal.example.invalid',
    donVi: 'Khoa Công nghệ Thực phẩm',
    vaiTros: ['Tác giả']
  };

  await context.addInitScript((mockUser) => {
    localStorage.setItem('journal_token', 'mock-token-chau');
    localStorage.setItem('journal_user', JSON.stringify(mockUser));
  }, user);

  await context.route('**/*', async route => {
    const req = route.request();
    const url = new URL(req.url());
    const json = (data, status = 200) => route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(data) });

    if (url.pathname.includes('/api/')) {
      const endpoint = url.pathname.split('/api/')[1];
      if (endpoint === 'auth/profile') return json(user);
      if (endpoint === 'chuyennganh') return json([{ maChuyenNganh: 1, tenChuyenNganh: 'Khoa học Công nghệ Thực phẩm' }]);
      if (endpoint === 'auth/lookup' || endpoint.startsWith('auth/lookup?')) {
        const query = url.searchParams.get('email') || '';
        if (query.includes('txh20122005')) {
          return json({
            maNguoiDung: 289,
            hoTen: 'Trần Xuân Hướng',
            email: 'txh20122005@gmail.com',
            donVi: 'Trường Đại Học Công Thương TP.HCM',
            maORCID: '0000-0002-1825-0097',
            maORCIDDaXacThuc: true
          });
        }
        return json({ success: false });
      }
      if (endpoint === 'workflows/submission-draft') {
        if (req.method() === 'GET') return json(null);
        return json({ id: '11111111-2222-3333-4444-555555555555', version: 'v1' });
      }
      if (endpoint === 'baibao/submit') {
        return json({
          success: true,
          maBaiBao: 375,
          maDinhDanh: 'JST-2026-SUB0375',
          message: 'Nộp bản thảo thành công!'
        });
      }
      return json({ message: 'Not found' }, 404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });

  const page = await context.newPage();
  await page.goto(base + '/submit-paper.html');
  await page.waitForLoadState('networkidle');

  // Chuyển sang Bước 2 (Tác giả)
  console.log('-> Chuyển sang Bước 2...');
  await page.evaluate(() => switchStep(2));

  // Mở modal Thêm đồng tác giả
  console.log('-> Mở modal Thêm đồng tác giả...');
  await page.evaluate(() => openAddAuthorModal());
  await page.waitForSelector('#add-author-modal.open');

  // 1. Kiểm tra kích thước và bố cục ngang của Modal
  const modalBox = await page.locator('.modal-box-author');
  const boxBounds = await modalBox.boundingBox();
  console.log(`Modal width: ${boxBounds.width}px, height: ${boxBounds.height}px`);
  assert.ok(boxBounds.width >= 800, `Modal width should be >= 800px for horizontal landscape feel, got ${boxBounds.width}px`);

  const gridDisplay = await page.evaluate(() => {
    const grid = document.querySelector('.author-form-grid');
    return window.getComputedStyle(grid).display;
  });
  assert.equal(gridDisplay, 'grid', 'author-form-grid must be display: grid');

  // 2. Kiểm tra việc xóa icon ở phần khớp tài khoản
  console.log('-> Nhập email để kiểm tra khớp tài khoản...');
  await page.locator('#modal-author-email').fill('txh20122005@gmail.com');
  await page.waitForTimeout(600); // Đợi debounce

  const statusBoxHtml = await page.locator('#author-email-status-box').innerHTML();
  console.log('Status box HTML:', statusBoxHtml);

  // Khẳng định không có icon nào (không có thẻ svg, không có ✓, không có ℹ️)
  assert.ok(!statusBoxHtml.includes('<svg'), 'Status box MUST NOT contain any <svg> icon');
  assert.ok(!statusBoxHtml.includes('✓'), 'Status box MUST NOT contain checkmark character ✓');
  assert.ok(!statusBoxHtml.includes('ℹ️'), 'Status box MUST NOT contain info emoji ℹ️');
  assert.ok(statusBoxHtml.includes('Khớp tài khoản hệ thống:'), 'Status box must display clean text title');
  assert.ok(statusBoxHtml.includes('Trần Xuân Hướng'), 'Status box must display author name');
  assert.ok(!statusBoxHtml.includes('Thành viên hệ thống'), 'Status box MUST NOT contain "Thành viên hệ thống"');
  assert.ok(!statusBoxHtml.includes('MaNguoiDung'), 'Status box MUST NOT expose MaNguoiDung');
  assert.ok(!statusBoxHtml.includes('Đơn vị:'), 'Status box MUST NOT display extra unit subtext');

  // Kiểm tra không còn chuỗi kỹ thuật "ThuMucBaiBao" xuất hiện trong giao diện
  const pageContent = await page.content();
  assert.ok(!pageContent.includes('(ThuMucBaiBao)'), 'Page MUST NOT display (ThuMucBaiBao) anywhere in UI');

  // Chụp ảnh bằng chứng modal ngang và không icon
  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');
  const screenshotPath = path.join(artifactDir, 'verified_coauthor_modal_wide_no_icon.png');
  await page.screenshot({ path: screenshotPath });
  console.log('Saved screenshot to:', screenshotPath);

  // 3. Thử thêm đồng tác giả
  console.log('-> Lưu đồng tác giả...');
  await page.evaluate(() => confirmAddAuthor());
  await page.waitForTimeout(300);

  const authorsCount = await page.evaluate(() => paperAuthors.length);
  assert.equal(authorsCount, 2, 'Must have 2 authors (1 main + 1 co-author)');
  console.log('Authors count:', authorsCount);

  // 4. Kiểm tra submissionDraft.renewSubmissionId hoạt động tốt
  const oldId = await page.evaluate(() => submissionDraft.id);
  const newId = await page.evaluate(() => submissionDraft.renewSubmissionId());
  assert.notEqual(oldId, newId, 'renewSubmissionId must generate a new distinct ID');
  assert.ok(newId && newId.length >= 32, 'renewed ID must be a valid UUID');
  console.log(`Renewed submission ID: ${oldId} -> ${newId}`);

  console.log('ALL TESTS PASSED SUCCESSFULLY!');
  await browser.close();
  server.close();
  process.exit(0);
})().catch(err => {
  console.error('TEST FAILED:', err);
  process.exit(1);
});
