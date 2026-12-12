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
    vaiTros: ['Tác giả']
  };

  const sampleSubmissions = [
    {
      maBaiBao: 376,
      maDinhDanh: 'JST-2026-SUB0376',
      tieuDe: 'tôi không biết',
      tieuDeTiengAnh: 'i dont know',
      chuyenNganh: 'Công nghệ thông tin & Trí tuệ nhân tạo',
      trangThai: 'Từ chối',
      ngayGui: '2026-10-28T09:00:00Z',
      soDongTacGia: 1,
      laDongTacGia: false
    }
  ];

  const detailData = {
    maBaiBao: 376,
    maDinhDanh: 'JST-2026-SUB0376',
    tieuDe: 'tôi không biết',
    tieuDeTiengAnh: 'i dont know',
    tenChuyenNganh: 'Công nghệ thông tin & Trí tuệ nhân tạo',
    trangThai: 'Từ chối',
    ngayGui: '2026-10-28T09:00:00Z',
    tomTat: 'queiqwhwwdaiudqwmdppa',
    tuKhoa: 'khoa học dữ liệu',
    dongTacGias: [],
    thuMucBaiBaos: [],
    lichSuTrangThais: [
      {
        trangThaiMoi: 'Từ chối',
        ngayChuyen: '2026-10-28T10:00:00Z',
        nguoiThucHien: 'Tổng biên tập',
        ghiChu: 'Bản thảo không phù hợp với tôn chỉ tạp chí.'
      }
    ]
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
      if (endpoint.startsWith('baibao/my-submissions/page')) {
        const view = url.searchParams.get('view') || 'progress';
        return json({
          items: view === 'progress' ? sampleSubmissions : [],
          total: view === 'progress' ? 1 : 0,
          page: 1,
          pageSize: 10,
          summary: { total: 1, progress: 1, published: 0, revising: 0, reviewing: 0 }
        });
      }
      if (endpoint.startsWith('baibao/my-submissions')) {
        return json(sampleSubmissions);
      }
      if (endpoint === 'baibao/376') {
        return json(detailData);
      }
      return json({ message: 'Not found' }, 404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });

  const page = await context.newPage();
  await page.goto(base + '/author.html');
  await page.waitForLoadState('networkidle');

  await page.waitForTimeout(1000);
  console.log('Container HTML:', await page.locator('#my-submissions-container').innerHTML());

  // 1. Kiểm tra huy hiệu thẻ ngoài danh sách
  console.log('-> Kiểm tra huy hiệu thẻ ngoài danh sách...');
  const badgeCard = page.locator('.sub-stage-badge.stage-rejected');
  await badgeCard.waitFor({ timeout: 5000 });
  const cardBadgeText = await badgeCard.innerText();
  console.log('Card badge text:', cardBadgeText);
  assert.equal(cardBadgeText.trim(), 'Từ chối');

  const cardBadgeStyle = await badgeCard.evaluate(el => {
    const s = window.getComputedStyle(el);
    return { bg: s.backgroundColor, color: s.color };
  });
  console.log('Card badge colors:', cardBadgeStyle);
  // #fee2e2 is rgb(254, 226, 226), #b91c1c is rgb(185, 28, 28)
  assert.ok(cardBadgeStyle.bg.includes('254, 226, 226') || cardBadgeStyle.bg.includes('254, 242, 242') || cardBadgeStyle.bg.includes('253, 242, 242'), 'Background must be red');
  assert.ok(cardBadgeStyle.color.includes('185, 28, 28') || cardBadgeStyle.color.includes('159, 24, 24') || cardBadgeStyle.color.includes('220, 38, 38'), 'Text must be red');

  // 2. Mở modal chi tiết hồ sơ bản thảo
  console.log('-> Mở modal chi tiết bản thảo...');
  await page.evaluate(() => openSubmissionDetailModal(376));
  await page.waitForSelector('#modal-submission-detail.open');
  await page.waitForTimeout(500);

  // 3. Kiểm tra ô trạng thái trong modal
  const modalBadge = page.locator('#dt-modal-subtitle .badge-tag');
  const modalBadgeText = await modalBadge.innerText();
  console.log('Modal badge text:', modalBadgeText);
  assert.equal(modalBadgeText.trim(), 'Từ chối');

  const modalBadgeStyle = await modalBadge.evaluate(el => {
    const s = window.getComputedStyle(el);
    return { bg: s.backgroundColor, color: s.color, border: s.borderColor };
  });
  console.log('Modal badge colors:', modalBadgeStyle);
  assert.ok(modalBadgeStyle.bg.includes('254, 226, 226'), 'Modal badge background must be #fee2e2 (rgb(254, 226, 226))');
  assert.ok(modalBadgeStyle.color.includes('185, 28, 28'), 'Modal badge text must be #b91c1c (rgb(185, 28, 28))');

  // Chụp ảnh bằng chứng
  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');
  const screenshotPath = path.join(artifactDir, 'verified_author_rejected_status_red.png');
  await page.screenshot({ path: screenshotPath });
  console.log('Saved screenshot to:', screenshotPath);

  console.log('TEST PASSED SUCCESSFULLY!');
  await browser.close();
  server.close();
  process.exit(0);
})().catch(err => {
  console.error('TEST FAILED:', err);
  process.exit(1);
});
