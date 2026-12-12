const { chromium } = require('playwright');

(async () => {
  let browser;
  try {
    browser = await chromium.launch({ channel: 'msedge', headless: true });
    const page = await browser.newPage();
    
    console.log('Navigating to http://localhost:5000/article-detail.html?id=19 ...');
    await page.goto('http://localhost:5000/article-detail.html?id=19', { waitUntil: 'networkidle', timeout: 15000 });

    // 1. Kiểm tra tiêu đề bài báo và khối preview xuất hiện
    const title = await page.locator('.article-title-vn').innerText();
    console.log('Tiêu đề bài báo:', title);

    const section = page.locator('#article-pdf-preview');
    const isSectionVisible = await section.isVisible();
    console.log('Khối preview section hiển thị:', isSectionVisible);

    // 2. Ban đầu: Thân preview (iframe/pdf-body) PHẢI ĐANG ẨN (hidden)
    const body = page.locator('#article-pdf-body');
    const isBodyVisibleInitial = await body.isVisible();
    console.log('Thân xem trước ban đầu đang ẩn (phải là false):', isBodyVisibleInitial);

    const btn = page.locator('#btn-toggle-pdf-preview');
    const ariaExpandedInitial = await btn.getAttribute('aria-expanded');
    console.log('Trạng thái nút ban đầu aria-expanded (phải là false):', ariaExpandedInitial);

    // 3. Nhấn vào icon con mắt
    console.log('Clicking eye icon button...');
    await btn.click();
    await page.waitForTimeout(1000);

    const isBodyVisibleAfterClick = await body.isVisible();
    const ariaExpandedAfterClick = await btn.getAttribute('aria-expanded');
    console.log('Thân xem trước sau khi click (phải là true):', isBodyVisibleAfterClick);
    console.log('Trạng thái nút sau khi click aria-expanded (phải là true):', ariaExpandedAfterClick);

    // 4. Nhấn lần nữa để thu gọn
    console.log('Clicking eye icon button again to collapse...');
    await btn.click();
    await page.waitForTimeout(500);

    const isBodyVisibleAfterSecondClick = await body.isVisible();
    const ariaExpandedAfterSecondClick = await btn.getAttribute('aria-expanded');
    console.log('Thân xem trước sau khi click lại (phải là false):', isBodyVisibleAfterSecondClick);
    console.log('Trạng thái nút sau khi click lại (phải là false):', ariaExpandedAfterSecondClick);

    if (!isBodyVisibleInitial && isBodyVisibleAfterClick && !isBodyVisibleAfterSecondClick) {
      console.log('>>> TEST THÀNH CÔNG: Icon con mắt bật/tắt xem trước hoạt động hoàn hảo! <<<');
      process.exit(0);
    } else {
      console.error('>>> TEST THẤT BẠI: Trạng thái hiển thị không khớp kỳ vọng.');
      process.exit(1);
    }
  } catch (err) {
    console.error('Lỗi kiểm thử Playwright:', err.message);
    process.exit(1);
  } finally {
    if (browser) await browser.close();
  }
})();
