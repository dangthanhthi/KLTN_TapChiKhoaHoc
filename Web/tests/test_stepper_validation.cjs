const { chromium } = require('playwright');
const path = require('path');
const fs = require('fs');

(async () => {
  let browser;
  try {
    browser = await chromium.launch({ channel: 'msedge', headless: true });
    const page = await browser.newPage();

    console.log('1. Navigating to http://localhost:5000/submit-paper.html ...');
    await page.goto('http://localhost:5000/submit-paper.html', { waitUntil: 'networkidle' });

    // 1. Kiểm tra trạng thái ban đầu: Không có bước nào có icon tick xanh (✓)
    for (let i = 1; i <= 5; i++) {
      const tab = page.locator(`#tab-step-${i}`);
      const isCompleted = await tab.evaluate(el => el.classList.contains('completed'));
      const text = await page.locator(`#num-${i}`).innerText();
      console.log(`Bước ${i}: completed=${isCompleted}, text="${text}"`);
      if (isCompleted || text === '✓') {
        throw new Error(`LỖI: Bước ${i} hiển thị tick xanh dù chưa nhập gì!`);
      }
    }
    console.log('=> Kiểm tra 1: Tất cả các bước ban đầu đều sạch sẽ, KHÔNG có tick xanh. ĐẠT!');

    // 2. Thử bấm "Sang bước 2" khi chưa nhập tệp bản thảo
    console.log('2. Bấm nút Sang bước 2 khi chưa tải tệp bản thảo...');
    const nextBtn = page.locator('#panel-step-1 .btn-primary');
    await nextBtn.click();
    await page.waitForTimeout(500);

    // Xác minh vẫn ở bước 1
    const isStep1Active = await page.locator('#panel-step-1').evaluate(el => el.classList.contains('active'));
    const isStep2Active = await page.locator('#panel-step-2').evaluate(el => el.classList.contains('active'));
    console.log(`Vẫn ở Bước 1: ${isStep1Active}, Bước 2 không mở: ${!isStep2Active}`);
    if (!isStep1Active || isStep2Active) {
      throw new Error('LỖI: Hệ thống cho phép qua bước 2 khi chưa tải bản thảo!');
    }
    console.log('=> Kiểm tra 2: Chặn qua bước 2 khi thiếu bản thảo thành công. ĐẠT!');

    // 3. Thử bấm trực tiếp vào Tab Bước 2 ở thanh tiến trình trên cùng
    console.log('3. Bấm trực tiếp tab Bước 2 trên thanh tiến trình...');
    await page.locator('#tab-step-2').click();
    await page.waitForTimeout(500);

    const isStep1StillActive = await page.locator('#panel-step-1').evaluate(el => el.classList.contains('active'));
    const step1Num = await page.locator('#num-1').innerText();
    console.log(`Vẫn ở Bước 1: ${isStep1StillActive}, Số bước 1 là "${step1Num}" (không được là ✓)`);
    if (!isStep1StillActive || step1Num === '✓') {
      throw new Error('LỖI: Bấm tab bước 2 làm bước 1 nhảy cóc hoặc hiện tick xanh sai!');
    }
    console.log('=> Kiểm tra 3: Chặn click tab nhảy cóc và không hiện tick xanh ảo. ĐẠT!');

    // 4. Tải lên tệp bản thảo mẫu và chọn chuyên ngành
    console.log('4. Tải tệp bản thảo mẫu và chọn chuyên ngành...');
    const dummyFilePath = path.join(__dirname, 'dummy_paper.pdf');
    fs.writeFileSync(dummyFilePath, '%PDF-1.4 dummy content for test');

    const fileInput = page.locator('#paper-file-input');
    await fileInput.setInputFiles(dummyFilePath);
    await page.waitForTimeout(2000); // Đợi kiểm tra tệp

    // Chọn chuyên ngành (option thứ 2)
    const categorySelect = page.locator('#major-category-select');
    await categorySelect.selectOption({ index: 1 });
    await page.waitForTimeout(500);

    // 5. Lúc này bấm "Sang bước 2"
    console.log('5. Bấm Sang bước 2 sau khi đã đủ tệp và chuyên ngành...');
    await nextBtn.click();
    await page.waitForTimeout(500);

    const isStep2ActiveNow = await page.locator('#panel-step-2').evaluate(el => el.classList.contains('active'));
    const step1CompletedNow = await page.locator('#tab-step-1').evaluate(el => el.classList.contains('completed'));
    const step1IconNow = await page.locator('#num-1').innerText();
    console.log(`Đã sang Bước 2: ${isStep2ActiveNow}`);
    console.log(`Bước 1 completed: ${step1CompletedNow}, Icon bước 1: "${step1IconNow}"`);

    if (isStep2ActiveNow && step1CompletedNow && step1IconNow === '✓') {
      console.log('=> Kiểm tra 4: Đủ điều kiện mới sang Bước 2 và hiển thị tick xanh. ĐẠT!');
      console.log('>>> TẤT CẢ CÁC BÀI TEST STEPPER ĐỀU THÀNH CÔNG RỰC RỠ! <<<');
      if (fs.existsSync(dummyFilePath)) fs.unlinkSync(dummyFilePath);
      process.exit(0);
    } else {
      throw new Error('LỖI: Sau khi đủ điều kiện, bước 1 không hiện tick xanh hoặc không sang được bước 2.');
    }
  } catch (err) {
    console.error('Test thất bại:', err.message);
    process.exit(1);
  } finally {
    if (browser) await browser.close();
  }
})();
