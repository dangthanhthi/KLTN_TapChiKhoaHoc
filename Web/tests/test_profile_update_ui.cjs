const assert = require('node:assert/strict');
const path = require('node:path');
const { chromium } = require('playwright');

async function main() {
  console.log('1. Logging in via API to get auth token...');
  const loginRes = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ usernameOrEmail: 'dangvang', password: '123456' })
  });
  const loginData = await loginRes.json();
  assert.equal(loginData.success, true, 'Login should succeed');
  const token = loginData.token;
  const user = loginData.user;
  console.log('Logged in user:', user.hoTen);

  console.log('2. Launching Edge browser at 1440x950 presentation viewport...');
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1440, height: 950 } });
  const page = await context.newPage();

  // Set auth credentials in localStorage before navigating
  await page.addInitScript(({ token, user }) => {
    localStorage.setItem('journal_token', token);
    localStorage.setItem('journal_user', JSON.stringify({
      isLoggedIn: true,
      ...user
    }));
  }, { token, user });

  console.log('3. Navigating to profile page...');
  await page.goto('http://localhost:8088/profile.html', { waitUntil: 'domcontentloaded' });

  // Wait for author-heading-name to be populated
  const headingEl = page.locator('#author-heading-name');
  await page.waitForFunction(() => {
    const el = document.getElementById('author-heading-name');
    return el && el.textContent && !el.textContent.includes('Đang tải');
  }, { timeout: 10000 });

  const initialHeading = (await headingEl.textContent()).trim();
  console.log('Initial Heading Name on page:', initialHeading);

  // Take screenshot of main specs page to verify alignment and no text breaking
  await page.evaluate(() => window.scrollTo(0, 320));
  await page.waitForTimeout(400);
  const pageShotPath = path.resolve(__dirname, 'shot_profile_page_specs.png');
  await page.screenshot({ path: pageShotPath, fullPage: false });
  console.log('Saved screenshot of page specs to:', pageShotPath);

  // Take screenshot scrolled down to verify Card 4 (Tài khoản & Bảo mật)
  await page.evaluate(() => window.scrollTo(0, 650));
  await page.waitForTimeout(400);
  const secShotPath = path.resolve(__dirname, 'shot_profile_page_security.png');
  await page.screenshot({ path: secShotPath, fullPage: false });
  console.log('Saved screenshot of security card to:', secShotPath);

  // Click edit button
  console.log('4. Opening profile edit modal...');
  const editBtn = page.locator('button[onclick="openProfileEditModal()"]').first();
  await editBtn.click();

  const modal = page.locator('#modal-edit-profile');
  await modal.waitFor({ state: 'visible' });

  // Wait for modal transition and category dropdown
  await page.waitForTimeout(600);

  // Take screenshot of modal in presentation mode
  const shotPath = path.resolve(__dirname, 'shot_profile_modal_presentation.png');
  await page.screenshot({ path: shotPath, fullPage: false });
  console.log('Saved screenshot of modal to:', shotPath);

  const hoDemInput = page.locator('#modal-input-hodem');
  const tenInput = page.locator('#modal-input-ten');

  const currentHoDem = await hoDemInput.inputValue();
  const currentTen = await tenInput.inputValue();
  console.log('Modal loaded values:', { hoDem: currentHoDem, ten: currentTen });

  assert.equal(currentHoDem, 'Đặng Văn', 'Họ đệm must be "Đặng Văn"');

  // Toggle between "G2" and "G"
  const newTen = currentTen === 'G2' ? 'G' : 'G2';
  console.log(`5. Typing new ten: "${newTen}"...`);
  await tenInput.fill(newTen);

  // Click Save button (.btn-modal-save in sticky footer)
  console.log('Clicking Save button in sticky footer...');
  const saveBtn = modal.locator('.btn-modal-save');
  await saveBtn.click();

  // Wait for modal to close (it removes class .open)
  await page.waitForFunction(() => {
    const m = document.getElementById('modal-edit-profile');
    return m && !m.classList.contains('open');
  }, { timeout: 8000 });
  console.log('Modal closed successfully.');

  // Check updated text on page
  await page.waitForTimeout(1000);
  const updatedHeading = (await headingEl.textContent()).trim();
  const specName = (await page.locator('#spec-name').textContent()).trim();
  console.log('Updated Heading:', updatedHeading);
  console.log('Updated Spec Name:', specName);
  assert.ok(updatedHeading.includes(`Đặng Văn ${newTen}`), `Heading should include "Đặng Văn ${newTen}"`);
  assert.ok(specName.includes(`Đặng Văn ${newTen}`), `Spec name should include "Đặng Văn ${newTen}"`);

  // Refresh page to verify persistence from server
  console.log('6. Reloading page to verify persistence from database...');
  await page.reload({ waitUntil: 'domcontentloaded' });
  await page.waitForFunction(() => {
    const el = document.getElementById('author-heading-name');
    return el && el.textContent && !el.textContent.includes('Đang tải');
  }, { timeout: 10000 });

  const reloadedHeading = (await headingEl.textContent()).trim();
  const reloadedSpecName = (await page.locator('#spec-name').textContent()).trim();
  console.log('Reloaded Heading:', reloadedHeading);
  console.log('Reloaded Spec Name:', reloadedSpecName);
  assert.ok(reloadedHeading.includes(`Đặng Văn ${newTen}`), `Persisted heading must include "Đặng Văn ${newTen}"`);
  assert.ok(reloadedSpecName.includes(`Đặng Văn ${newTen}`), `Persisted spec name must include "Đặng Văn ${newTen}"`);

  // Verify modal values on re-open
  console.log('7. Re-opening modal to verify input fields...');
  await editBtn.click();
  await modal.waitFor({ state: 'visible' });
  const recheckedHoDem = await hoDemInput.inputValue();
  const recheckedTen = await tenInput.inputValue();
  console.log('Rechecked Modal values:', { hoDem: recheckedHoDem, ten: recheckedTen });
  assert.equal(recheckedHoDem, 'Đặng Văn', 'Họ đệm must still be "Đặng Văn"');
  assert.equal(recheckedTen, newTen, `Tên must be "${newTen}"`);

  await browser.close();
  console.log('🎉 ALL PRESENTATION MODAL UI TESTS PASSED SUCCESSFULLY!');
}

main().catch(err => {
  console.error('❌ Test failed:', err);
  process.exit(1);
});
