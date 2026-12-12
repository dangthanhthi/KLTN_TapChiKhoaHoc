const http = require('node:http');
const path = require('node:path');
const fs = require('node:fs');
const assert = require('node:assert/strict');
const { chromium } = require('../node_modules/playwright');

const artifactDir = 'C:\\Users\\MSIIIIII\\.gemini\\antigravity\\brain\\c5cb2214-b547-4d00-86d7-6fd52d81836f';
const interactionsCss = fs.readFileSync(path.join(__dirname, '../journal-interactions.css'), 'utf8');
const navigationCss = fs.readFileSync(path.join(__dirname, '../journal-navigation.css'), 'utf8');
const interactionsJs = fs.readFileSync(path.join(__dirname, '../journal-interactions.js'), 'utf8');
const layoutJs = fs.readFileSync(path.join(__dirname, '../journal-layout.js'), 'utf8');

const htmlContent = `<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Test Notification Badge Visual</title>
  <link rel="stylesheet" href="journal-interactions.css">
  <link rel="stylesheet" href="journal-navigation.css">
  <style>
    body { margin: 0; font-family: 'Inter', system-ui, sans-serif; background: #f8fafc; }
  </style>
</head>
<body>
  <div id="huit-header" data-active="home"></div>
  <script>
    window.HUIT_JOURNAL_API_URL = 'http://127.0.0.1:9999/api';
    localStorage.setItem('journal_token', 'mock_token');
    localStorage.setItem('journal_user', JSON.stringify({
      isLoggedIn: true,
      maNguoiDung: 10,
      hoTen: 'Nguyễn Minh Châu',
      chucVu: 'Tác giả',
      email: 'chau@example.com'
    }));
  </script>
  <script src="journal-layout.js"></script>
  <script src="journal-interactions.js"></script>
</body>
</html>`;

const server = http.createServer((req, res) => {
  const url = req.url.split('?')[0];
  if (url === '/journal-interactions.css') {
    res.setHeader('Content-Type', 'text/css; charset=utf-8');
    return res.end(interactionsCss);
  }
  if (url === '/journal-navigation.css') {
    res.setHeader('Content-Type', 'text/css; charset=utf-8');
    return res.end(navigationCss);
  }
  if (url === '/journal-interactions.js') {
    res.setHeader('Content-Type', 'application/javascript; charset=utf-8');
    return res.end(interactionsJs);
  }
  if (url === '/journal-layout.js') {
    res.setHeader('Content-Type', 'application/javascript; charset=utf-8');
    return res.end(layoutJs);
  }
  res.setHeader('Content-Type', 'text/html; charset=utf-8');
  res.end(htmlContent);
});

(async () => {
  await new Promise(r => server.listen(0, '127.0.0.1', r));
  const port = server.address().port;
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const page = await browser.newPage({ viewport: { width: 1280, height: 400 } });

  await page.goto(`http://127.0.0.1:${port}`);
  await page.waitForSelector('#global-notification-bell-btn');

  const bellBtn = page.locator('#global-notification-bell-btn');
  const badge = page.locator('#global-notification-badge');
  const navActions = page.locator('.nav-actions');

  // Verify button dimensions
  const btnBox = await bellBtn.boundingBox();
  console.log('Bell button size:', btnBox.width, 'x', btnBox.height);
  assert.ok(Math.abs(btnBox.width - 38) < 1, 'Button width is 38px');
  assert.ok(Math.abs(btnBox.height - 38) < 1, 'Button height is 38px');

  // Verify SVG dimensions
  const svg = bellBtn.locator('svg');
  const svgBox = await svg.boundingBox();
  console.log('Bell SVG size:', svgBox.width, 'x', svgBox.height);
  assert.ok(Math.abs(svgBox.width - 20) < 1, 'SVG width is 20px');
  assert.ok(Math.abs(svgBox.height - 20) < 1, 'SVG height is 20px');

  // 1. Case 0 unread
  await page.evaluate(() => updateNotificationBadges({ totalUnread: 0, authorUnread: 0, reviewerUnread: 0 }));
  assert.ok(await badge.evaluate(el => el.style.display === 'none'), 'Badge is hidden when unread is 0');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_0.png') });

  // 2. Case 3 unread (1 digit)
  await page.evaluate(() => updateNotificationBadges({ totalUnread: 3, authorUnread: 1, reviewerUnread: 2 }));
  assert.equal(await badge.textContent(), '3');
  assert.ok(await badge.isVisible(), 'Badge is visible');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_3.png') });

  // 3. Case 31 unread (2 digits - user issue)
  await page.evaluate(() => updateNotificationBadges({ totalUnread: 31, authorUnread: 15, reviewerUnread: 16 }));
  assert.equal(await badge.textContent(), '31');
  assert.ok(await badge.isVisible(), 'Badge is visible');
  const badgeBox31 = await badge.boundingBox();
  console.log('Badge 31 box:', badgeBox31);
  console.log('SVG box:', svgBox);
  // Verify badge does NOT fully overlap the bell SVG
  // SVG bottom is svgBox.y + svgBox.height. Badge bottom should not reach SVG bottom!
  assert.ok(badgeBox31.y + badgeBox31.height < svgBox.y + svgBox.height, 'Badge does not cover bell bottom/flare');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_31.png') });

  // 4. Case 120 unread (3 digits -> 99+)
  await page.evaluate(() => updateNotificationBadges({ totalUnread: 120, authorUnread: 60, reviewerUnread: 60 }));
  assert.equal(await badge.textContent(), '99+');
  assert.ok(await badge.isVisible(), 'Badge is visible');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_99plus.png') });

  // 5. Hover test with 31 unread
  await page.evaluate(() => updateNotificationBadges({ totalUnread: 31, authorUnread: 15, reviewerUnread: 16 }));
  await bellBtn.hover();
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_hover_31.png') });

  // 6. Narrow viewport test (1024px and 768px)
  await page.setViewportSize({ width: 1024, height: 500 });
  const btnBox1024 = await bellBtn.boundingBox();
  assert.ok(Math.abs(btnBox1024.width - 38) < 1, 'Button remains 38px at 1024px (flex-shrink: 0)');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_1024px.png') });

  await page.setViewportSize({ width: 768, height: 500 });
  const btnBox768 = await bellBtn.boundingBox();
  assert.ok(Math.abs(btnBox768.width - 38) < 1, 'Button remains 38px at 768px (flex-shrink: 0)');
  await navActions.screenshot({ path: path.join(artifactDir, 'shot_bell_fixed_768px.png') });

  console.log('ALL VISUAL & SIZING CHECKS PASSED!');
  await browser.close();
  server.close();
})();
