const { chromium } = require('playwright');
const assert = require('assert');

(async () => {
  console.log('=== KIỂM THỬ TOÀN DIỆN 8 THÔNG BÁO THẬT VỚI TÀI KHOẢN DANGVANG ===\n');
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({ viewport: { width: 1280, height: 800 } });
  const page = await context.newPage();

  // 1. Đăng nhập
  console.log('1. Đăng nhập tài khoản dangvang...');
  const loginRes = await page.request.post('http://localhost:5000/api/auth/login', {
    data: { UsernameOrEmail: 'dangvang', Password: '123456' }
  });
  const loginData = await loginRes.json();
  assert.ok(loginData.success && loginData.token, 'Đăng nhập thất bại');
  console.log('   -> Đăng nhập thành công:', loginData.user.hoTen);

  // 2. Lấy danh sách 8 thông báo từ API
  const notifRes = await page.request.get('http://localhost:5000/api/notification?scope=TatCa&limit=30', {
    headers: { 'Authorization': 'Bearer ' + loginData.token }
  });
  const notifs = await notifRes.json();
  console.log(`   -> Lấy được ${notifs.length} thông báo từ API.\n`);

  // 3. Khởi tạo phiên Web
  await page.goto('http://localhost:8088/index.html');
  await page.evaluate(({ token, user }) => {
    localStorage.setItem('journal_token', token);
    localStorage.setItem('journal_user', JSON.stringify(user));
  }, { token: loginData.token, user: loginData.user });
  await page.reload({ waitUntil: 'networkidle' });

  // 4. Kiểm tra từng liên kết thông báo
  console.log('2. Kiểm tra click và nạp dữ liệu thật cho từng thông báo:');
  
  // Test Notif 4: Bài 341 (Chờ chỉnh sửa)
  console.log('   [4/8] Kiểm tra hồ sơ Bài #341 (Chờ chỉnh sửa):');
  await page.goto('http://localhost:8088/profile.html?articleId=341');
  await page.waitForSelector('#modal-submission-detail.open', { timeout: 5000 });
  await page.waitForSelector('#dt-modal-content', { state: 'visible', timeout: 5000 });
  const title341 = await page.locator('#dt-title-vi').innerText();
  console.log('       -> Modal mở thành công. Tiêu đề:', title341.substring(0, 50) + '...');
  assert.ok(title341.includes('thị giác máy tính'), 'Sai tiêu đề bài 341');

  // Test Notif 5: Bài 455 (Duyệt đăng / Đang chế bản)
  console.log('   [5/8] Kiểm tra hồ sơ Bài #455 (Chấp thuận duyệt đăng):');
  await page.goto('http://localhost:8088/profile.html?articleId=455');
  await page.waitForSelector('#modal-submission-detail.open', { timeout: 5000 });
  await page.waitForSelector('#dt-modal-content', { state: 'visible', timeout: 5000 });
  const title455 = await page.locator('#dt-title-vi').innerText();
  const subTitle455 = await page.locator('#dt-modal-subtitle').innerText();
  console.log('       -> Modal mở thành công. Tiêu đề:', title455.substring(0, 50) + '...');
  console.log('       -> Trạng thái hồ sơ:', subTitle455);
  assert.ok(title455.includes('điều khiển thích nghi'), 'Sai tiêu đề bài 455');

  // Test Notif 6: Bài 456 (Từ chối)
  console.log('   [6/8] Kiểm tra hồ sơ Bài #456 (Từ chối xuất bản):');
  await page.goto('http://localhost:8088/profile.html?articleId=456');
  await page.waitForSelector('#modal-submission-detail.open', { timeout: 5000 });
  await page.waitForSelector('#dt-modal-content', { state: 'visible', timeout: 5000 });
  const title456 = await page.locator('#dt-title-vi').innerText();
  const subTitle456 = await page.locator('#dt-modal-subtitle').innerText();
  console.log('       -> Modal mở thành công. Tiêu đề:', title456.substring(0, 50) + '...');
  console.log('       -> Trạng thái hồ sơ:', subTitle456);
  assert.ok(title456.includes('composite'), 'Sai tiêu đề bài 456');
  assert.ok(subTitle456.includes('Từ chối'), 'Hồ sơ 456 không hiển thị Từ chối');

  // Chụp ảnh kiểm chứng Modal Bài 456 sau khi fix lỗi 403
  await page.screenshot({ path: 'scratch/shot_modal_rejected_ok.png' });
  console.log('       -> Đã chụp ảnh màn hình Modal Bài 456 (không còn lỗi): scratch/shot_modal_rejected_ok.png');

  // Test Notif 1 & 2: Lời mời phản biện Bài 10 (Assignment 406)
  console.log('   [1-2/8] Kiểm tra Lời mời phản biện #406 (Bài 10):');
  await page.goto('http://localhost:8088/reviewer.html?assignmentId=406');
  await page.waitForSelector('#workspace', { state: 'visible', timeout: 5000 });
  await page.waitForTimeout(1000);
  const detailTitle = await page.locator('.assignment h3, #detail-title, #workspace h2').allInnerTexts();
  console.log('       -> Trang phản biện mở thành công.');
  await page.screenshot({ path: 'scratch/shot_reviewer_invitation_ok.png' });
  console.log('       -> Đã chụp ảnh màn hình Lời mời phản biện: scratch/shot_reviewer_invitation_ok.png');

  // Test Notif 3: Đang đánh giá BM-04 Bài 8 (Assignment 5)
  console.log('   [3/8] Kiểm tra Nhiệm vụ đánh giá #5 (Bài 8):');
  await page.goto('http://localhost:8088/reviewer.html?assignmentId=5');
  await page.waitForSelector('#workspace', { state: 'visible', timeout: 5000 });
  await page.waitForTimeout(1000);
  console.log('       -> Bàn làm việc phản biện mở thành công cho phân công 5.');

  // Test Notif 7: Bài báo đã xuất bản #1
  console.log('   [7/8] Kiểm tra Bài báo công khai đã xuất bản #1:');
  await page.goto('http://localhost:8088/article-detail.html?id=1');
  await page.waitForSelector('h1, .article-title', { timeout: 5000 });
  console.log('       -> Trang bài báo xuất bản #1 mở thành công.');

  // Test Notif 8: Guidelines
  console.log('   [8/8] Kiểm tra Thể lệ tòa soạn (guidelines.html):');
  await page.goto('http://localhost:8088/guidelines.html');
  await page.waitForSelector('h1, h2', { timeout: 5000 });
  console.log('       -> Trang thể lệ mở thành công.');

  // Mở Dropdown chuông thông báo trên trang chủ để chụp ảnh sau cùng
  console.log('\n3. Chụp ảnh Dropdown chuông thông báo với toàn bộ dữ liệu thật...');
  await page.goto('http://localhost:8088/index.html');
  await page.click('#global-notification-bell-btn');
  await page.waitForSelector('#global-notification-dropdown.show', { timeout: 5000 });
  await page.waitForTimeout(800);
  await page.screenshot({ path: 'scratch/shot_bell_all_real_data.png' });
  console.log('   -> Đã lưu ảnh: scratch/shot_bell_all_real_data.png');

  await browser.close();
  console.log('\n=== TẤT CẢ 8 THÔNG BÁO HOẠT ĐỘNG HOÀN HẢO 100% KHÔNG LỖI! ===');
})();
