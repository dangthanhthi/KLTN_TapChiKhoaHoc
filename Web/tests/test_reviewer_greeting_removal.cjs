const { chromium } = require('playwright');
const path = require('path');
const assert = require('node:assert/strict');

(async () => {
  console.log('1. Logging in to get token for dangvang...');
  const loginRes = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ usernameOrEmail: 'dangvang', password: '123456' })
  });
  const loginData = await loginRes.json();
  assert.equal(loginData.success, true);
  const token = loginData.token;
  const user = loginData.user;

  console.log('2. Launching browser...');
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1440, height: 950 } });
  const page = await context.newPage();

  const consoleErrors = [];
  page.on('requestfailed', req => {
    console.log('REQ FAILED:', req.url(), req.failure());
  });
  page.on('response', res => {
    if (res.status() >= 400) console.log('HTTP', res.status(), res.url());
  });
  page.on('console', msg => {
    if (msg.type() === 'error' && !msg.location().url?.includes('favicon.ico')) {
      console.log('CONSOLE ERROR:', msg.text(), msg.location());
      consoleErrors.push(msg.text());
    }
  });
  page.on('pageerror', err => consoleErrors.push(err.message));

  await page.addInitScript(({ token, user }) => {
    localStorage.setItem('journal_token', token);
    localStorage.setItem('journal_user', JSON.stringify({ isLoggedIn: true, ...user }));
  }, { token, user });

  console.log('3. Navigating to reviewer.html?assignmentId=5...');
  await page.goto('http://localhost:8088/reviewer.html?assignmentId=5', { waitUntil: 'domcontentloaded' });

  // Wait for workspace to become visible
  await page.waitForFunction(() => {
    const ws = document.getElementById('workspace');
    return ws && !ws.hidden;
  }, { timeout: 10000 });

  await page.waitForTimeout(600);

  // Verify that greeting element does not exist or has no text
  const greetingEl = await page.$('#greeting');
  assert.equal(greetingEl, null, '#greeting element should not exist in DOM');

  // Verify the page content does not contain "Xin chào, PGS.TS. Đặng Văn G"
  const bodyText = await page.evaluate(() => document.body.innerText);
  assert.equal(bodyText.includes('Xin chào'), false, 'Page must not contain "Xin chào"');

  // Take screenshot
  const shotPath = path.resolve(__dirname, 'shot_reviewer_console_no_greeting.png');
  await page.screenshot({ path: shotPath, fullPage: false });
  console.log('Saved screenshot to:', shotPath);

  // Check console errors
  console.log('Console errors:', consoleErrors);
  assert.equal(consoleErrors.length, 0, 'No console errors should have occurred');

  await browser.close();
  console.log('✅ TEST PASSED: Greeting line successfully removed with zero errors!');
})();
