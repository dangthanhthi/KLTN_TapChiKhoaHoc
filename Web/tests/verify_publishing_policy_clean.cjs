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
  const page = await context.newPage();

  await page.goto(base + '/publishing-policy.html');
  await page.waitForLoadState('networkidle');

  const pageHtml = await page.content();
  assert.ok(!pageHtml.includes('10 Điều khoản'), 'Must not contain "10 Điều khoản"');
  assert.ok(!pageHtml.includes('Chuẩn mực COPE'), 'Must not contain "Chuẩn mực COPE"');

  const headers = await page.$$eval('.part-header', els => els.map(el => el.innerText.trim()));
  console.log('Part headers text:', headers);
  assert.equal(headers[0], 'PHẦN I: CHÍNH SÁCH XUẤT BẢN');
  assert.equal(headers[1], 'PHẦN II: CHUẨN MỰC ĐẠO ĐỨC XUẤT BẢN');

  const artifactDir = path.resolve('C:/Users/MSIIIIII/.gemini/antigravity/brain/2d768ef8-fc1d-49c3-94fc-8635ba4a8e61');
  
  // Chụp ảnh bằng chứng Phần I
  const part1 = await page.locator('.part-header').nth(0);
  await part1.scrollIntoViewIfNeeded();
  await page.screenshot({ path: path.join(artifactDir, 'verified_publishing_policy_part1_clean.png') });
  console.log('Saved screenshot Part I.');

  // Chụp ảnh bằng chứng Phần II
  const part2 = await page.locator('.part-header').nth(1);
  await part2.scrollIntoViewIfNeeded();
  await page.screenshot({ path: path.join(artifactDir, 'verified_publishing_policy_part2_clean.png') });
  console.log('Saved screenshot Part II.');

  await browser.close();
  server.close();
  console.log('ALL PUBLISHING POLICY VERIFICATIONS PASSED!');
  process.exit(0);
})().catch(err => {
  console.error('VERIFICATION FAILED:', err);
  process.exit(1);
});
