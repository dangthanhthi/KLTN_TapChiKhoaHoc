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
      if (endpoint === 'workflows/submission-draft') {
        if (req.method() === 'GET') return json(null);
        return json({ id: '11111111-2222-3333-4444-555555555555', version: 'v1' });
      }
      return json({ message: 'Not found' }, 404);
    }
    if (url.hostname === '127.0.0.1') return route.continue();
    return route.abort();
  });

  const page = await context.newPage();
  await page.goto(base + '/submit-paper.html');
  await page.waitForLoadState('networkidle');

  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');

  // Chuyển sang Bước 4 (Tài liệu đính kèm)
  console.log('-> Chuyển sang Bước 4...');
  await page.evaluate(() => switchStep(4));
  await page.waitForTimeout(300);

  const step4Text = await page.locator('#panel-step-4').innerText();
  assert.ok(!step4Text.includes('ThuMucBaiBao'), 'Step 4 UI text must not contain ThuMucBaiBao');
  assert.ok(step4Text.includes('Danh mục hồ sơ đính kèm bài nộp'), 'Step 4 must contain clean label');

  await page.screenshot({ path: path.join(artifactDir, 'verified_submit_step4_clean.png') });
  console.log('Step 4 verified and screenshot saved.');

  // Chuyển sang Bước 5 (Kiểm tra và hoàn tất)
  console.log('-> Chuyển sang Bước 5...');
  await page.evaluate(() => switchStep(5));
  await page.waitForTimeout(300);

  const step5Text = await page.locator('#panel-step-5').innerText();
  assert.ok(!step5Text.includes('ThuMucBaiBao'), 'Step 5 UI text must not contain ThuMucBaiBao');
  assert.ok(step5Text.includes('3. Thư Mục Tài Liệu Đính Kèm'), 'Step 5 must contain clean section title');

  await page.screenshot({ path: path.join(artifactDir, 'verified_submit_step5_clean.png') });
  console.log('Step 5 verified and screenshot saved.');

  await browser.close();
  server.close();
  console.log('ALL VISUAL VERIFICATIONS PASSED!');
  process.exit(0);
})().catch(err => {
  console.error('VERIFICATION FAILED:', err);
  process.exit(1);
});
