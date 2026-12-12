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

  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1366, height: 900 } });

  const mockArticle = {
    maBaiBao: 378,
    tieuDe: 'abcdxyz',
    tieuDeTiengAnh: 'abcdxyz',
    chuyenNganh: 'Công nghệ thông tin & Trí tuệ nhân tạo',
    tenSoTapChi: 'Tạp chí Khoa học và Công nghệ - Số 56',
    tomTat: 'công nghệ thông tin vẫn luôn là ngành công nghệ dẫn đầu xu thế phát triển tự hiện tại và tương lai',
    tuKhoa: 'công nghệ abcdxyz',
    tacGias: [
      {
        hoTen: 'Nguyễn Minh Châu',
        donVi: 'Nhóm nghiên cứu kinh tế và phát triển bền vững',
        laTacGiaLienHe: true,
        daLienKetTaiKhoan: true,
        thuTu: 1
      },
      {
        hoTen: 'Trần Xuân Hướng',
        donVi: 'Trường Đại Học Công Thương TP.HCM',
        laTacGiaLienHe: true,
        daLienKetTaiKhoan: true,
        thuTu: 2
      }
    ]
  };

  await context.route('**/*', async route => {
    const req = route.request();
    const url = new URL(req.url());
    const json = (data, status = 200) => route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(data) });

    if (url.pathname.includes('/api/')) {
      if (url.pathname.includes('baibao/public/378')) return json(mockArticle);
      if (url.pathname.includes('workflows/article/378/publication-notices')) return json([]);
      return json({ success: false }, 404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });

  const page = await context.newPage();
  await page.goto(base + '/article-detail.html?id=378');
  await page.waitForLoadState('networkidle');

  const authorListHtml = await page.locator('.author-list').innerHTML();
  console.log('Author list HTML:', authorListHtml);

  assert.ok(authorListHtml.includes('Nguyễn Minh Châu'), 'Must show author Nguyen Minh Chau');
  assert.ok(authorListHtml.includes('Trần Xuân Hướng'), 'Must show author Tran Xuan Huong');
  assert.ok(authorListHtml.includes('Tác giả liên hệ'), 'Must retain Tac gia lien he badge');
  assert.ok(!authorListHtml.includes('Tài khoản hệ thống'), 'MUST NOT contain "Tài khoản hệ thống"');
  assert.ok(!authorListHtml.includes('✓'), 'MUST NOT contain checkmark ✓');

  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');
  const screenshotPath = path.join(artifactDir, 'verified_article_detail_no_system_account_badge.png');
  await page.screenshot({ path: screenshotPath });
  console.log('Saved screenshot to:', screenshotPath);

  await browser.close();
  server.close();
  console.log('ALL VERIFICATIONS PASSED SUCCESSFULLY!');
  process.exit(0);
})().catch(err => {
  console.error('VERIFICATION FAILED:', err);
  process.exit(1);
});
