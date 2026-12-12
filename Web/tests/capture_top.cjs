const { chromium } = require('playwright');
const path = require('path');

(async () => {
  const loginRes = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ usernameOrEmail: 'dangvang', password: '123456' })
  });
  const loginData = await loginRes.json();
  const token = loginData.token;
  const user = loginData.user;

  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1440, height: 950 } });
  const page = await context.newPage();

  await page.addInitScript(({ token, user }) => {
    localStorage.setItem('journal_token', token);
    localStorage.setItem('journal_user', JSON.stringify({ isLoggedIn: true, ...user }));
  }, { token, user });

  await page.goto('http://localhost:8088/profile.html', { waitUntil: 'domcontentloaded' });
  await page.waitForFunction(() => {
    const el = document.getElementById('author-heading-name');
    return el && el.textContent && !el.textContent.includes('Đang tải');
  }, { timeout: 10000 });

  await page.waitForTimeout(500);

  const topShot = path.resolve(__dirname, 'shot_top_navbar_sidebar.png');
  await page.screenshot({ path: topShot, fullPage: false });
  console.log('Saved top screenshot to:', topShot);

  await page.evaluate(() => window.scrollTo(0, 480));
  await page.waitForTimeout(400);
  const sideShot = path.resolve(__dirname, 'shot_profile_page_no_badges.png');
  await page.screenshot({ path: sideShot, fullPage: false });
  console.log('Saved side screenshot to:', sideShot);

  await browser.close();
})();
