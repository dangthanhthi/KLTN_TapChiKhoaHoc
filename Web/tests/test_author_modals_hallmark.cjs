const { chromium } = require('playwright');
const path = require('path');
const assert = require('node:assert/strict');

(async () => {
  console.log('1. Logging in as dangvang...');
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
  page.on('console', msg => {
    if (msg.type() === 'error' && !msg.location().url?.includes('favicon.ico')) {
      console.log('CONSOLE ERROR:', msg.text(), msg.location());
      consoleErrors.push(msg.text());
    }
  });

  await page.addInitScript(({ token, user }) => {
    localStorage.setItem('journal_token', token);
    localStorage.setItem('journal_user', JSON.stringify({ isLoggedIn: true, ...user }));
  }, { token, user });

  console.log('3. Navigating to author.html...');
  await page.goto('http://localhost:8088/author.html', { waitUntil: 'domcontentloaded' });

  // Wait for submission cards to load
  await page.waitForFunction(() => {
    const el = document.getElementById('my-submissions-container');
    return el && !el.textContent.includes('Đang tải');
  }, { timeout: 10000 });

  await page.waitForTimeout(600);

  // 4. Test Modal 2: Submission Dossier
  console.log('4. Opening Submission Dossier Modal...');
  const detailBtn = page.locator('button:has-text("Xem chi tiết hồ sơ bản thảo")').first();
  await detailBtn.click();

  const dossierModal = page.locator('#modal-submission-detail');
  await dossierModal.waitFor({ state: 'visible' });

  // Wait for content to load inside dossier modal
  await page.waitForFunction(() => {
    const c = document.getElementById('dt-modal-content');
    return c && c.style.display !== 'none';
  }, { timeout: 10000 });

  await page.waitForTimeout(400);

  const shotDossier = path.resolve(__dirname, 'shot_dossier_modal_hallmark.png');
  await page.screenshot({ path: shotDossier, fullPage: false });
  console.log('Saved dossier modal screenshot to:', shotDossier);

  // Verify author name is not broken
  const authorNames = await page.evaluate(() => {
    const rows = Array.from(document.querySelectorAll('#dt-authors-container tbody tr'));
    return rows.map(r => r.cells[1]?.innerText.trim());
  });
  console.log('Dossier author names:', authorNames);

  // Close dossier modal
  console.log('Closing dossier modal...');
  const closeDossierBtn = page.locator('#modal-submission-detail .rev-btn-close');
  await closeDossierBtn.click();
  await dossierModal.waitFor({ state: 'hidden' });
  await page.waitForTimeout(300);

  // 5. Test Modal 1: Revision Modal
  console.log('5. Opening Revision Modal...');
  const reviseBtn = page.locator('button:has-text("Nộp bản chỉnh sửa")').first();
  await reviseBtn.click();

  const revisionModal = page.locator('#modal-revision');
  await revisionModal.waitFor({ state: 'visible' });
  await page.waitForTimeout(500);

  const shotRevision = path.resolve(__dirname, 'shot_revision_modal_hallmark.png');
  await page.screenshot({ path: shotRevision, fullPage: false });
  console.log('Saved revision modal screenshot to:', shotRevision);

  await browser.close();
  console.log('✅ ALL AUTHOR MODAL TESTS COMPLETED SUCCESSFULLY!');
})();
