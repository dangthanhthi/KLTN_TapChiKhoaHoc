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
      maBaiBao: 297,
      maDinhDanh: 'JST-2026-SUB0297',
      tieuDe: 'Nghiên cứu thuật toán điều khiển thích nghi cho hệ truyền động servo trong máy công cụ CNC',
      chuyenNganh: 'Cơ khí - Chế tạo máy - Tự động hóa',
      trangThai: 'Chờ sơ duyệt',
      ngayGui: '2026-08-28T09:00:00Z',
      soDongTacGia: 1,
      laDongTacGia: false
    },
    {
      maBaiBao: 296,
      maDinhDanh: 'JST-2026-SUB0296',
      tieuDe: 'Nghiên cứu ứng dụng thị giác máy tính',
      chuyenNganh: 'Cơ khí - Chế tạo máy - Tự động hóa',
      trangThai: 'Đang phản biện',
      ngayGui: '2026-08-09T09:00:00Z',
      soDongTacGia: 1,
      laDongTacGia: false
    }
  ];

  const detail297 = {
    maBaiBao: 297,
    maDinhDanh: 'JST-2026-SUB0297',
    tieuDe: 'Nghiên cứu thuật toán điều khiển thích nghi cho hệ truyền động servo trong máy công cụ CNC',
    tenChuyenNganh: 'Cơ khí - Chế tạo máy - Tự động hóa',
    trangThai: 'Chờ sơ duyệt',
    ngayGui: '2026-08-28T09:00:00Z',
    tomTat: 'Tóm tắt nghiên cứu...',
    tuKhoa: 'Điều khiển thích nghi, Động cơ servo',
    dongTacGias: [],
    thuMucBaiBaos: [],
    lichSuTrangThais: []
  };

  const detail296 = {
    maBaiBao: 296,
    maDinhDanh: 'JST-2026-SUB0296',
    tieuDe: 'Nghiên cứu ứng dụng thị giác máy tính',
    tenChuyenNganh: 'Cơ khí - Chế tạo máy - Tự động hóa',
    trangThai: 'Đang phản biện',
    ngayGui: '2026-08-09T09:00:00Z',
    tomTat: 'Tóm tắt nghiên cứu...',
    tuKhoa: 'Thị giác máy tính',
    dongTacGias: [],
    thuMucBaiBaos: [],
    lichSuTrangThais: []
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
          total: view === 'progress' ? sampleSubmissions.length : 0,
          page: 1,
          pageSize: 10,
          summary: { total: 2, progress: 2, published: 0, revising: 0, reviewing: 2 }
        });
      }
      if (endpoint.startsWith('baibao/my-submissions')) {
        return json(sampleSubmissions);
      }
      if (endpoint === 'baibao/297') {
        return json(detail297);
      }
      if (endpoint === 'baibao/296') {
        return json(detail296);
      }
      return json({ message: 'Not found' }, 404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });

  const page = await context.newPage();
  await page.goto(base + '/author.html');
  await page.waitForLoadState('networkidle');

  // 1. Kiểm tra màu vàng bên ngoài cho "Chờ sơ duyệt" và "Đang phản biện"
  console.log('-> Kiểm tra thẻ bên ngoài danh sách...');
  const badges = await page.locator('.sub-stage-badge.stage-review').all();
  assert.equal(badges.length, 2, 'Must have 2 stage-review badges outside');

  for (const b of badges) {
    const text = (await b.innerText()).trim();
    const colors = await b.evaluate(el => {
      const s = window.getComputedStyle(el);
      return { bg: s.backgroundColor, color: s.color };
    });
    console.log(`Card badge "${text}":`, colors);
    // #fef9e7 is rgb(254, 249, 231), #8f6004 is rgb(143, 96, 4)
    assert.ok(colors.bg.includes('254, 249, 231'), 'Card badge background must be yellow #fef9e7');
    assert.ok(colors.color.includes('143, 96, 4'), 'Card badge text must be amber #8f6004');
  }

  // 2. Mở modal chi tiết của "Chờ sơ duyệt" (ID 297)
  console.log('-> Mở modal chi tiết cho "Chờ sơ duyệt" (ID 297)...');
  await page.evaluate(() => openSubmissionDetailModal(297));
  await page.waitForSelector('#modal-submission-detail.open');
  await page.waitForTimeout(500);

  const modalBadge297 = page.locator('#dt-modal-subtitle .badge-tag');
  const text297 = (await modalBadge297.innerText()).trim();
  console.log('Modal badge text:', text297);
  assert.equal(text297, 'Chờ sơ duyệt');

  const colors297 = await modalBadge297.evaluate(el => {
    const s = window.getComputedStyle(el);
    return { bg: s.backgroundColor, color: s.color, border: s.borderColor };
  });
  console.log('Modal badge "Chờ sơ duyệt" colors:', colors297);
  assert.ok(colors297.bg.includes('254, 249, 231'), 'Modal badge background must be yellow rgb(254, 249, 231)');
  assert.ok(colors297.color.includes('143, 96, 4'), 'Modal badge color must be amber rgb(143, 96, 4)');

  // Chụp ảnh bằng chứng "Chờ sơ duyệt" màu vàng
  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');
  await page.screenshot({ path: path.join(artifactDir, 'verified_cho_so_duyet_yellow.png') });

  // 3. Mở modal chi tiết của "Đang phản biện" (ID 296)
  console.log('-> Mở modal chi tiết cho "Đang phản biện" (ID 296)...');
  await page.evaluate(() => openSubmissionDetailModal(296));
  await page.waitForTimeout(500);

  const modalBadge296 = page.locator('#dt-modal-subtitle .badge-tag');
  const text296 = (await modalBadge296.innerText()).trim();
  console.log('Modal badge text:', text296);
  assert.equal(text296, 'Đang phản biện');

  const colors296 = await modalBadge296.evaluate(el => {
    const s = window.getComputedStyle(el);
    return { bg: s.backgroundColor, color: s.color, border: s.borderColor };
  });
  console.log('Modal badge "Đang phản biện" colors:', colors296);
  assert.ok(colors296.bg.includes('254, 249, 231'), 'Modal badge background must be yellow rgb(254, 249, 231)');
  assert.ok(colors296.color.includes('143, 96, 4'), 'Modal badge color must be amber rgb(143, 96, 4)');

  // Chụp ảnh bằng chứng "Đang phản biện" màu vàng
  await page.screenshot({ path: path.join(artifactDir, 'verified_dang_phan_bien_yellow.png') });

  console.log('ALL COLOR VERIFICATIONS PASSED SUCCESSFULLY!');
  await browser.close();
  server.close();
  process.exit(0);
})().catch(err => {
  console.error('TEST FAILED:', err);
  process.exit(1);
});
