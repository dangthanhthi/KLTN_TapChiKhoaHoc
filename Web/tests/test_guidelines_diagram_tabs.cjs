const assert = require('node:assert/strict');
const path = require('node:path');
const { chromium } = require('../node_modules/playwright');

const artifactDir = 'C:\\Users\\MSIIIIII\\.gemini\\antigravity\\brain\\2d768ef8-fc1d-49c3-94fc-8635ba4a8e61';
const base = 'http://localhost:8088';

(async () => {
  console.log('Launching browser for guidelines diagram testing...');
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const context = await browser.newContext({
    viewport: { width: 1440, height: 960 },
    deviceScaleFactor: 1
  });
  const page = await context.newPage();

  const pageErrors = [];
  page.on('pageerror', err => {
    console.error('Page error:', err);
    pageErrors.push(err.message);
  });
  page.on('response', res => {
    if (res.status() >= 400) console.log('HTTP 400+ status:', res.status(), res.url());
  });
  page.on('console', msg => {
    if (msg.type() === 'error') {
      console.log('Browser console message:', msg.text(), msg.location());
    }
  });

  console.log('Navigating to guidelines.html#submission...');
  await page.goto(base + '/guidelines.html#submission', { waitUntil: 'networkidle' });

  // Verify tab-submission is active
  const submissionTab = page.locator('#tab-submission');
  assert.ok(await submissionTab.isVisible(), 'Tab submission is visible');

  // Verify workflow section is open and visible directly
  const workflowSection = page.locator('#section-publication-workflow');
  assert.ok(await workflowSection.isVisible(), 'Workflow section is directly open and visible');

  // Check tab switcher
  const btnDiagram = page.locator('#btn-diag-tab-image');
  const btnText = page.locator('#btn-diag-tab-text');
  assert.ok(await btnDiagram.isVisible(), 'Diagram tab button is visible');
  assert.ok(await btnText.isVisible(), 'Text tab button is visible');
  assert.equal(await btnDiagram.getAttribute('aria-selected'), 'true', 'Diagram tab is selected by default');

  // Check diagram pane
  const paneDiagram = page.locator('#pane-diag-image');
  const paneText = page.locator('#pane-diag-text');
  assert.ok(await paneDiagram.isVisible(), 'Diagram pane is visible');
  assert.ok(!(await paneText.isVisible()), 'Text pane is hidden initially');

  // Verify vertical order: Heading -> Tab switcher -> Action buttons ("Phóng to sơ đồ")
  const heading = workflowSection.locator('h2');
  const firstActionBtn = paneDiagram.locator('.btn-diagram-tool').first();
  const headingBox = await heading.boundingBox();
  const tabBox = await btnDiagram.boundingBox();
  const actionBox = await firstActionBtn.boundingBox();
  console.log('Vertical order layout check:', {
    headingY: headingBox.y,
    tabY: tabBox.y,
    actionY: actionBox.y
  });
  assert.ok(tabBox.y > headingBox.y, 'Tab switcher is positioned BELOW the section heading');
  assert.ok(actionBox.y > tabBox.y, 'Action buttons ("Phóng to sơ đồ") are positioned BELOW the tab switcher');

  // Check the image
  const diagramImg = paneDiagram.locator('img');
  const imgSrc = await diagramImg.getAttribute('src');
  console.log('Diagram img src:', imgSrc);
  assert.ok(imgSrc.includes('So_Do_1_Quy_Trinh_Xuat_Ban_Tong_The.svg'), 'Image uses author diagram So_Do_1');

  // Check unconstrained container (max-height should be none)
  const imgWrap = paneDiagram.locator('.diagram-img-wrap');
  const wrapMaxHeight = await imgWrap.evaluate(el => window.getComputedStyle(el).maxHeight);
  console.log('Wrap max-height:', wrapMaxHeight);
  assert.equal(wrapMaxHeight, 'none', 'Container is unconstrained and fullview');

  // Check download links
  const downloadLink = paneDiagram.locator('a[download]');
  assert.ok(await downloadLink.isVisible(), 'Download PNG action is present');
  assert.ok((await downloadLink.getAttribute('href')).includes('So_Do_1_Quy_Trinh_Xuat_Ban_Tong_The.png'), 'Download link points to PNG');

  // Capture screenshot of Diagram Tab
  const shotDiagramPath = path.join(artifactDir, 'shot_guidelines_diagram_tab.png');
  await page.screenshot({ path: shotDiagramPath, fullPage: false });
  console.log('Captured screenshot of Diagram tab:', shotDiagramPath);

  const shotWorkflowPath = path.join(artifactDir, 'shot_guidelines_workflow_repositioned.png');
  await workflowSection.screenshot({ path: shotWorkflowPath });
  console.log('Captured focused screenshot of repositioned workflow:', shotWorkflowPath);

  // Switch to Text Tab
  console.log('Clicking Text tab...');
  await btnText.click();
  await page.waitForTimeout(300);

  assert.equal(await btnText.getAttribute('aria-selected'), 'true', 'Text tab is selected');
  assert.equal(await btnDiagram.getAttribute('aria-selected'), 'false', 'Diagram tab is unselected');
  assert.ok(!(await paneDiagram.isVisible()), 'Diagram pane is now hidden');
  assert.ok(await paneText.isVisible(), 'Text pane is now visible');

  // Check 6 stages inside text pane
  const flowCards = paneText.locator('.wf-step-card');
  const count = await flowCards.count();
  console.log('Flow cards count:', count);
  assert.equal(count, 6, 'Contains all 6 stage cards in text flow');

  // Check text content and typography of first card
  const firstNumEl = flowCards.first().locator('.flow-step-badge, .wf-step-num');
  const firstHeadingEl = flowCards.first().locator('h4, h3');
  const firstNum = await firstNumEl.innerText();
  const firstHeading = await firstHeadingEl.innerText();
  console.log('First step:', firstNum, '-', firstHeading);
  assert.ok(firstNum.includes('Bước 1') || firstNum.includes('01'), 'Badge shows Bước 1');
  assert.ok(firstHeading.includes('Gửi hồ sơ'), 'First stage heading matches');

  const numFontSize = await firstNumEl.evaluate(el => window.getComputedStyle(el).fontSize);
  const headingFontSize = await firstHeadingEl.evaluate(el => window.getComputedStyle(el).fontSize);
  console.log('Synchronized typography sizes:', { numFontSize, headingFontSize });
  assert.ok(parseFloat(numFontSize) >= 14, 'Step badge is clearly legible (>= 14px)');
  assert.ok(parseFloat(headingFontSize) >= 18, 'Headings are clearly legible (>= 18px)');

  // Capture screenshot of Text Tab
  const shotTextPath = path.join(artifactDir, 'shot_guidelines_text_tab.png');
  await page.screenshot({ path: shotTextPath, fullPage: false });
  console.log('Captured screenshot of Text tab:', shotTextPath);

  // Switch back to Diagram Tab to test inline zoom and projector mode
  console.log('Switching back to Diagram tab...');
  await btnDiagram.click();
  await page.waitForTimeout(300);

  // Test Inline Zoom
  console.log('Testing inline zoom controls...');
  const zoomBadge = page.locator('#inline-zoom-badge');
  assert.ok(await zoomBadge.isVisible(), 'Inline zoom badge is visible');
  assert.equal(await zoomBadge.innerText(), '100%', 'Initial scale is 100%');

  await page.evaluate(() => window.changeInlineScale(0.2));
  await page.waitForTimeout(200);
  assert.equal(await zoomBadge.innerText(), '120%', 'Scale increased to 120%');

  await page.evaluate(() => window.changeInlineScale(0.2));
  await page.waitForTimeout(200);
  assert.equal(await zoomBadge.innerText(), '140%', 'Scale increased to 140%');

  const shotZoomedDiagramPath = path.join(artifactDir, 'shot_guidelines_diagram_zoomed140.png');
  await workflowSection.screenshot({ path: shotZoomedDiagramPath });
  console.log('Captured screenshot of 140% zoomed diagram:', shotZoomedDiagramPath);

  // Verify Projector Mode button is removed as requested
  const projectorToggleBtnCount = await page.locator('.btn-projector-toggle').count();
  assert.equal(projectorToggleBtnCount, 0, 'Projector mode button has been removed');

  // Reset scale back to 100%
  await page.evaluate(() => window.resetInlineScale());
  await page.waitForTimeout(200);
  assert.ok(await paneDiagram.isVisible(), 'Diagram pane is visible again');

  // Test Lightbox Dialog
  console.log('Testing Lightbox Modal...');
  const zoomBtn = paneDiagram.locator('button[data-diagram="1"]');
  await zoomBtn.click();
  await page.waitForTimeout(400);

  const lightbox = page.locator('#diagram-lightbox');
  assert.ok(await lightbox.evaluate(el => el.open), 'Lightbox modal is open');

  const modalImg = page.locator('#diagram-modal-img');
  const modalImgSrc = await modalImg.getAttribute('src');
  console.log('Modal img src:', modalImgSrc);
  assert.ok(modalImgSrc.includes('So_Do_1_Quy_Trinh_Xuat_Ban_Tong_The.svg'), 'Modal displays So_Do_1 SVG');

  // Test zoom controls
  const zoomInBtn = page.locator('#diagram-zoom-in');
  await zoomInBtn.click();
  const scaleText = await page.locator('#diagram-scale').innerText();
  console.log('Scale after zoom in:', scaleText);
  assert.equal(scaleText, '125%', 'Zoom in scales by 25%');

  // Capture screenshot of Modal
  const shotModalPath = path.join(artifactDir, 'shot_guidelines_modal.png');
  await page.screenshot({ path: shotModalPath, fullPage: false });
  console.log('Captured screenshot of Modal:', shotModalPath);

  // Close modal
  await page.locator('#diagram-close').click();
  await page.waitForTimeout(200);
  assert.ok(!(await lightbox.evaluate(el => el.open)), 'Lightbox modal is closed');

  // Navigate to #tab-review
  console.log('Navigating to #tab-review...');
  await page.locator('#btn-review').click();
  await page.waitForTimeout(300);

  // Check Review Diagram 2 (Opened out in the open as section)
  const reviewWorkflowList = page.locator('#tab-review .workflow-list');
  const shotReviewStepsPath = path.join(artifactDir, 'shot_guidelines_review_steps_synchronized.png');
  await reviewWorkflowList.screenshot({ path: shotReviewStepsPath });
  console.log('Captured screenshot of synchronized review steps:', shotReviewStepsPath);

  const reviewWorkflow = page.locator('#detail-review-diagram');
  assert.ok(await reviewWorkflow.isVisible(), 'Review workflow section is visible out in the open');
  await page.waitForTimeout(300);

  const btnReviewImg = page.locator('#btn-diag-tab-review-image');
  const btnReviewText = page.locator('#btn-diag-tab-review-text');
  const paneReviewImg = page.locator('#pane-diag-review-image');
  const paneReviewText = page.locator('#pane-diag-review-text');

  assert.ok(await btnReviewImg.isVisible(), 'Review diagram image tab button is visible');
  assert.ok(await btnReviewText.isVisible(), 'Review diagram text tab button is visible');
  assert.equal(await btnReviewImg.getAttribute('aria-selected'), 'true', 'Review diagram image tab is default selected');

  const reviewImgSrc = await paneReviewImg.locator('img').getAttribute('src');
  console.log('Review diagram img src:', reviewImgSrc);
  assert.ok(reviewImgSrc.includes('So_Do_2_Quy_Trinh_Phan_Bien_Chi_Tiet.svg'), 'Review diagram uses So_Do_2');

  const reviewWrapMaxHeight = await paneReviewImg.locator('.diagram-img-wrap').evaluate(el => window.getComputedStyle(el).maxHeight);
  assert.equal(reviewWrapMaxHeight, 'none', 'Review diagram wrap is fullview');

  await reviewWorkflow.locator('h2').scrollIntoViewIfNeeded();
  const shotReviewImgPath = path.join(artifactDir, 'shot_guidelines_review_img_tab.png');
  await page.screenshot({ path: shotReviewImgPath, fullPage: false });
  console.log('Captured screenshot of Review diagram tab:', shotReviewImgPath);

  // Switch to review text tab
  console.log('Clicking Review text tab...');
  await btnReviewText.click();
  await page.waitForTimeout(300);
  assert.ok(await paneReviewText.isVisible(), 'Review text pane is visible');
  assert.ok(!(await paneReviewImg.isVisible()), 'Review img pane is hidden');
  const reviewFlowCards = await paneReviewText.locator('.diagram-flow-card').count();
  console.log('Review flow cards count:', reviewFlowCards);
  assert.equal(reviewFlowCards, 5, 'Review flow has 5 steps');

  await reviewWorkflow.locator('h2').scrollIntoViewIfNeeded();
  const shotReviewTextPath = path.join(artifactDir, 'shot_guidelines_review_text_tab.png');
  await page.screenshot({ path: shotReviewTextPath, fullPage: false });
  console.log('Captured screenshot of Review text tab:', shotReviewTextPath);

  // Switch back to review img tab
  await btnReviewImg.click();
  await page.waitForTimeout(200);

  // Check Review Inline Zoom
  console.log('Testing Review Diagram inline zoom...');
  const reviewBadge = paneReviewImg.locator('#inline-zoom-badge-review');
  assert.ok(await reviewBadge.isVisible(), 'Review zoom badge is visible');
  assert.equal(await reviewBadge.innerText(), '100%', 'Review initial scale is 100%');
  const reviewZoomIn = paneReviewImg.locator('.btn-zoom-step').nth(1);
  await reviewZoomIn.click();
  await page.waitForTimeout(200);
  assert.equal(await reviewBadge.innerText(), '120%', 'Review scale zoomed to 120%');
  const reviewReset = paneReviewImg.locator('button:has-text("Mặc định")');
  await reviewReset.click();
  await page.waitForTimeout(200);
  assert.equal(await reviewBadge.innerText(), '100%', 'Review scale reset to 100%');

  // Check Disagreement Diagram 3
  console.log('Testing Disagreement Diagram 3...');
  const disagreeDetail = page.locator('#detail-disagreement-diagram');
  await disagreeDetail.locator('summary').click();
  await page.waitForTimeout(300);

  const btnDisagreeImg = page.locator('#btn-diag-tab-disagree-image');
  const btnDisagreeText = page.locator('#btn-diag-tab-disagree-text');
  const paneDisagreeImg = page.locator('#pane-diag-disagree-image');
  const paneDisagreeText = page.locator('#pane-diag-disagree-text');

  assert.ok(await btnDisagreeImg.isVisible(), 'Disagree diagram image tab button is visible');
  assert.ok(await btnDisagreeText.isVisible(), 'Disagree diagram text tab button is visible');
  assert.ok((await btnDisagreeText.innerText()).includes('Mô tả 5 bước'), 'Disagree text tab says Mô tả 5 bước');
  assert.equal(await btnDisagreeImg.getAttribute('aria-selected'), 'true', 'Disagree diagram image tab is default selected');

  const disagreeImgSrc = await paneDisagreeImg.locator('img').getAttribute('src');
  console.log('Disagree diagram img src:', disagreeImgSrc);
  assert.ok(disagreeImgSrc.includes('So_Do_3_Quy_Trinh_Moi_Chuyen_Gia_Thu_3.svg'), 'Disagree diagram uses So_Do_3');

  const disagreeWrapMaxHeight = await paneDisagreeImg.locator('.diagram-img-wrap').evaluate(el => window.getComputedStyle(el).maxHeight);
  assert.equal(disagreeWrapMaxHeight, 'none', 'Disagree diagram wrap is fullview');

  // Check Disagree Inline Zoom
  console.log('Testing Disagree Diagram inline zoom...');
  const disagreeBadge = paneDisagreeImg.locator('#inline-zoom-badge-disagree');
  assert.ok(await disagreeBadge.isVisible(), 'Disagree zoom badge is visible');
  assert.equal(await disagreeBadge.innerText(), '100%', 'Disagree initial scale is 100%');
  const disagreeZoomIn = paneDisagreeImg.locator('.btn-zoom-step').nth(1);
  await disagreeZoomIn.click();
  await page.waitForTimeout(200);
  assert.equal(await disagreeBadge.innerText(), '120%', 'Disagree scale zoomed to 120%');
  const disagreeReset = paneDisagreeImg.locator('button:has-text("Mặc định")');
  await disagreeReset.click();
  await page.waitForTimeout(200);
  assert.equal(await disagreeBadge.innerText(), '100%', 'Disagree scale reset to 100%');

  await disagreeDetail.locator('summary').scrollIntoViewIfNeeded();
  const shotDisagreeImgPath = path.join(artifactDir, 'shot_guidelines_disagree_img_tab.png');
  await page.screenshot({ path: shotDisagreeImgPath, fullPage: false });
  console.log('Captured screenshot of Disagree diagram tab:', shotDisagreeImgPath);

  // Switch to disagree text tab
  console.log('Clicking Disagree text tab...');
  await btnDisagreeText.click();
  await page.waitForTimeout(300);
  assert.ok(await paneDisagreeText.isVisible(), 'Disagree text pane is visible');
  assert.ok(!(await paneDisagreeImg.isVisible()), 'Disagree img pane is hidden');
  const disagreeFlowCards = await paneDisagreeText.locator('.diagram-flow-card').count();
  console.log('Disagree flow cards count:', disagreeFlowCards);
  assert.equal(disagreeFlowCards, 5, 'Disagree flow has 5 steps');

  await disagreeDetail.locator('summary').scrollIntoViewIfNeeded();
  const shotDisagreeTextPath = path.join(artifactDir, 'shot_guidelines_disagree_text_tab.png');
  await page.screenshot({ path: shotDisagreeTextPath, fullPage: false });
  console.log('Captured screenshot of Disagree text tab:', shotDisagreeTextPath);

  // Switch back to disagree img tab
  await btnDisagreeImg.click();
  await page.waitForTimeout(200);

  console.log('Checking for JS page errors...');
  if (pageErrors.length > 0) {
    console.error('JS Errors found:', pageErrors);
  }
  assert.equal(pageErrors.length, 0, 'No JavaScript errors occurred during test');

  await browser.close();
  console.log('ALL DIAGRAM TESTS PASSED SUCCESSFULLY!');
})().catch(err => {
  console.error('Test failed:', err);
  process.exit(1);
});
