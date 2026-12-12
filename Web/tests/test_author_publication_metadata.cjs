// =============================================================================
// Test tập trung: Xác thực hiển thị metadata xuất bản trong Author Console
// File: Web/tests/test_author_publication_metadata.cjs
// Task ID: PILOT_R2_PUBLICATION_METADATA
// =============================================================================

const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const FORBIDDEN_SAMPLE_VALUES = [
  '10.59876/huit.jsc.2026.42.04',
  'Số 42 (Chuyên đề AI & Chuyển đổi số)',
  'Tập 15 · Số 42 (2026)',
  'Trang 45 – 58',
  '28/11/2026'
];

function assertNoSampleData(html, contextDescription) {
  for (const sample of FORBIDDEN_SAMPLE_VALUES) {
    assert.ok(
      !html.includes(sample),
      `[${contextDescription}] Không được chứa dữ liệu mẫu tự bịa: "${sample}"`
    );
  }
}

// 1. Tải và kiểm tra cú pháp script inline thực từ Web/author.html
const htmlPath = path.resolve(__dirname, '..', 'author.html');
assert.ok(fs.existsSync(htmlPath), `Không tìm thấy file ${htmlPath}`);
const htmlSource = fs.readFileSync(htmlPath, 'utf8');

const scriptMatch = htmlSource.match(/<script>([\s\S]*?)<\/script>\s*<\/body>/);
assert.ok(scriptMatch, 'Phải tìm thấy khối inline <script> chính trong author.html');
const scriptCode = scriptMatch[1];

// Syntax check bằng vm.Script
let parsedScript;
assert.doesNotThrow(() => {
  parsedScript = new vm.Script(scriptCode, { filename: 'Web/author.html (inline)' });
}, 'Inline script trong Web/author.html phải đạt chuẩn cú pháp JavaScript');

// 2. Tạo Sandbox và nạp script thực thi thực tế (không copy logic)
const mockElements = new Map();
function getOrCreateMockElement(id) {
  if (!mockElements.has(id)) {
    mockElements.set(id, {
      id,
      innerText: '',
      innerHTML: '',
      textContent: '',
      style: {},
      disabled: false,
      hidden: false,
      append() {},
      replaceChildren() {},
      setAttribute() {},
      removeAttribute() {},
      addEventListener() {},
      removeEventListener() {},
      querySelectorAll: () => []
    });
  }
  return mockElements.get(id);
}

const sandbox = {
  document: {
    addEventListener: () => {},
    getElementById: id => getOrCreateMockElement(id),
    querySelector: () => null,
    querySelectorAll: () => []
  },
  window: {
    location: { search: '', hash: '', pathname: '/author.html' },
    addEventListener: () => {}
  },
  sessionStorage: { getItem: () => null, setItem: () => {}, removeItem: () => {} },
  localStorage: { getItem: () => null, setItem: () => {}, removeItem: () => {} },
  escapeHtml: str => {
    if (str === null || str === undefined) return '';
    return String(str)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');
  },
  console
};

const context = vm.createContext(sandbox);
parsedScript.runInContext(context);

// Lấy các helper thực đã được script định nghĩa và gán lên window / context
const renderPublishedSubmissionCard = context.renderPublishedSubmissionCard;
const formatAuthorDoi = context.formatAuthorDoi;
const formatAuthorPublicationDate = context.formatAuthorPublicationDate;
const formatAuthorIssueTitle = context.formatAuthorIssueTitle;
const formatAuthorIssueVol = context.formatAuthorIssueVol;
const formatAuthorPageRange = context.formatAuthorPageRange;

assert.equal(typeof renderPublishedSubmissionCard, 'function', 'renderPublishedSubmissionCard phải là function thực trong author.html');
assert.equal(typeof formatAuthorDoi, 'function', 'formatAuthorDoi phải là function');
assert.equal(typeof formatAuthorPublicationDate, 'function', 'formatAuthorPublicationDate phải là function');
assert.equal(typeof formatAuthorIssueTitle, 'function', 'formatAuthorIssueTitle phải là function');
assert.equal(typeof formatAuthorIssueVol, 'function', 'formatAuthorIssueVol phải là function');
assert.equal(typeof formatAuthorPageRange, 'function', 'formatAuthorPageRange phải là function');

// =============================================================================
// TEST SUITE: CÁC TRƯỜNG HỢP KIỂM THỬ TẬP TRUNG
// =============================================================================

// CASE 1: Đầy đủ metadata thật hợp lệ
{
  const fullSub = {
    maBaiBao: 101,
    maDinhDanh: 'JST-2026-SUB101',
    tieuDe: 'Nghiên cứu kiến trúc vi dịch vụ & AI',
    tieuDeTiengAnh: 'Study on Microservices & AI Architecture',
    chuyenNganh: 'Công nghệ thông tin & Trí tuệ nhân tạo',
    tenSoTapChi: 'Số 50 (Chuyên đề Kỷ nguyên số)',
    so: 1,
    tap: 20,
    nam: 2026,
    trangBatDau: 10,
    trangKetThuc: 25,
    ngayPhatHanh: '2026-10-18T08:30:00Z',
    maDOI: '10.59876/huit.jsc.2026.50.01',
    laDongTacGia: false
  };

  const html = renderPublishedSubmissionCard(fullSub);
  assertNoSampleData(html, 'Full Metadata');

  assert.ok(html.includes('MÃ BẢN THẢO: JST-2026-SUB101'));
  assert.ok(html.includes('Số 50 (Chuyên đề Kỷ nguyên số)'));
  assert.ok(html.includes('Tập 20 · Số 1 (2026)'));
  assert.ok(html.includes('Trang 10 – 25'));
  assert.ok(html.includes('Tác giả chính / Liên hệ'));
  assert.ok(html.includes('href="article-detail.html?id=101"'));
  assert.ok(html.includes('href="article-detail.html?id=101#pdf"'));
  assert.ok(html.includes('href="article-workflow.html?id=101"'));
  assert.ok(html.includes('openSubmissionDetailModal(101)'));

  // Kiểm tra thẻ link DOI
  assert.ok(html.includes('href="https://doi.org/10.59876/huit.jsc.2026.50.01"'));
  assert.ok(html.includes('https://doi.org/10.59876/huit.jsc.2026.50.01'));
  assert.ok(html.includes('target="_blank"'));
  assert.ok(html.includes('rel="noopener noreferrer"'));
}

// CASE 2: Tái hiện đúng fixture Codex reproduce (MaDOI = null, Đồng tác giả)
{
  const codexFixtureSub = {
    maBaiBao: 1715,
    maDinhDanh: 'JST-2026-SUB1715',
    tieuDe: '[PILOT LOCAL] Bài đã công bố 2b96aabdc',
    tieuDeTiengAnh: 'Local coauthor acceptance',
    chuyenNganh: 'Công nghệ thông tin & Trí tuệ nhân tạo',
    tenSoTapChi: 'Số nghiệm thu local 2b8a3e4bc842',
    so: 11246,
    tap: 99,
    nam: 2026,
    trangBatDau: 1,
    trangKetThuc: 3,
    ngayPhatHanh: '2026-10-18',
    maDOI: null,
    laDongTacGia: true
  };

  const html = renderPublishedSubmissionCard(codexFixtureSub);
  assertNoSampleData(html, 'Codex Fixture');

  // Khẳng định KHÔNG tạo link doi.org khi DOI = null
  assert.ok(!html.includes('href="https://doi.org/'), 'Không được tạo thẻ <a href="https://doi.org/..."> khi DOI null');
  assert.ok(!html.includes('10.59876/huit.jsc.2026.42.04'), 'Không được fallback DOI 10.59876/huit.jsc.2026.42.04');
  assert.ok(html.includes('Chưa cập nhật'), 'Chỉ số DOI phải hiển thị Chưa cập nhật');

  // Khẳng định bảo toàn vai trò đồng tác giả và các thông số khác
  assert.ok(html.includes('Đồng tác giả (Chỉ xem)'));
  assert.ok(html.includes('Số nghiệm thu local 2b8a3e4bc842'));
  assert.ok(html.includes('Tập 99 · Số 11246 (2026)'));
  assert.ok(html.includes('Trang 1 – 3'));
}

// CASE 3: Thiếu từng trường riêng lẻ (Partial missing fields)
{
  // 3a. Thiếu tenSoTapChi nhưng có so và tap
  const subPartial1 = {
    maBaiBao: 102,
    so: 3,
    tap: 12,
    nam: 2025
  };
  const htmlPartial1 = renderPublishedSubmissionCard(subPartial1);
  assertNoSampleData(htmlPartial1, 'Missing tenSoTapChi');
  assert.ok(htmlPartial1.includes('Số 3 · Tập 12 (2025)'));

  // 3b. Thiếu tap (chỉ có so và nam) -> không được tự điền Tập 15
  const subNoVol = {
    maBaiBao: 103,
    so: 4,
    nam: 2027
  };
  const htmlNoVol = renderPublishedSubmissionCard(subNoVol);
  assertNoSampleData(htmlNoVol, 'Missing tap');
  assert.ok(!htmlNoVol.includes('Tập 15'));
  assert.ok(htmlNoVol.includes('Số 4 (2027)'));

  // 3c. Thiếu so (chỉ có tap và nam) -> không được tự điền Số 42
  const subNoIssue = {
    maBaiBao: 104,
    tap: 8,
    nam: 2025
  };
  const htmlNoIssue = renderPublishedSubmissionCard(subNoIssue);
  assertNoSampleData(htmlNoIssue, 'Missing so');
  assert.ok(!htmlNoIssue.includes('Số 42'));
  assert.ok(htmlNoIssue.includes('Tập 8 (2025)'));

  // 3d. Thiếu nam -> không được tự điền 2026
  const subNoYear = {
    maBaiBao: 105,
    tap: 5,
    so: 2
  };
  const htmlNoYear = renderPublishedSubmissionCard(subNoYear);
  assertNoSampleData(htmlNoYear, 'Missing year');
  assert.ok(!htmlNoYear.includes('2026'));
  assert.ok(htmlNoYear.includes('Tập 5 · Số 2'));

  // 3e. Thiếu trangKetThuc -> chỉ hiện trangBatDau, không được điền Trang 45 – 58
  const subStartPageOnly = {
    maBaiBao: 106,
    trangBatDau: 88
  };
  const htmlStartOnly = renderPublishedSubmissionCard(subStartPageOnly);
  assertNoSampleData(htmlStartOnly, 'Start page only');
  assert.ok(htmlStartOnly.includes('Trang 88'));
  assert.ok(!htmlStartOnly.includes('45 – 58'));

  // 3f. Thiếu trangBatDau -> chỉ hiện trangKetThuc
  const subEndPageOnly = {
    maBaiBao: 107,
    trangKetThuc: 99
  };
  const htmlEndOnly = renderPublishedSubmissionCard(subEndPageOnly);
  assertNoSampleData(htmlEndOnly, 'End page only');
  assert.ok(htmlEndOnly.includes('Trang 99'));
}

// CASE 4: Thiếu toàn bộ metadata (Empty object / All null)
{
  const emptySub = {};
  const htmlEmpty = renderPublishedSubmissionCard(emptySub);
  assertNoSampleData(htmlEmpty, 'Empty Sub');

  // Khẳng định nhãn trung thực khi thiếu toàn bộ
  assert.ok(htmlEmpty.includes('Chưa cập nhật số tạp chí'), 'Pill số tạp chí phải là Chưa cập nhật số tạp chí');
  assert.ok(!htmlEmpty.includes('href="https://doi.org/'), 'Không có liên kết DOI');
  assert.ok(!htmlEmpty.includes('Invalid Date'), 'Tuyệt đối không hiện Invalid Date');

  // Kiểm tra từng helper đơn lẻ với object rỗng / null
  assert.equal(formatAuthorIssueTitle({}), 'Chưa cập nhật số tạp chí');
  assert.equal(formatAuthorIssueVol({}), 'Chưa cập nhật');
  assert.equal(formatAuthorPageRange({}), 'Chưa cập nhật');
  assert.equal(formatAuthorPublicationDate(null), 'Chưa cập nhật');
  assert.equal(formatAuthorPublicationDate(undefined), 'Chưa cập nhật');
  assert.equal(formatAuthorPublicationDate(''), 'Chưa cập nhật');
  const resNull = formatAuthorDoi(null);
  assert.equal(resNull.hasDoi, false);
  assert.equal(resNull.cleanDoi, '');
  assert.equal(resNull.doiUrl, '');
  const resEmpty = formatAuthorDoi('');
  assert.equal(resEmpty.hasDoi, false);
  assert.equal(resEmpty.cleanDoi, '');
  assert.equal(resEmpty.doiUrl, '');
}

// CASE 5: Kiểm tra ngày phát hành sai / bất thường (Invalid Dates)
{
  const invalidDateInputs = [
    'invalid-date',
    '2026-99-99',
    'undefined',
    'null',
    'abcxyz',
    NaN,
    1e25
  ];

  for (const badDate of invalidDateInputs) {
    const formatted = formatAuthorPublicationDate(badDate);
    assert.equal(formatted, 'Chưa cập nhật', `Ngày sai "${badDate}" phải trả về "Chưa cập nhật"`);
    assert.notEqual(formatted, 'Invalid Date', 'Không bao giờ được trả về "Invalid Date"');
    assert.notEqual(formatted, '28/11/2026', 'Không được fallback "28/11/2026"');
  }

  // Ngày hợp lệ phải định dạng thành công
  const validFormatted = formatAuthorPublicationDate('2026-05-15T00:00:00Z');
  assert.ok(validFormatted.includes('2026'), 'Ngày hợp lệ phải chứa năm 2026');
  assert.notEqual(validFormatted, 'Chưa cập nhật');
}

// CASE 6: Kiểm tra định dạng DOI thiếu / bất thường / chống XSS injection
{
  const abnormalDoiInputs = [
    '',
    '   ',
    'garbage',
    'not_a_doi',
    '10.1234/test with spaces',
    '10.1234/<script>alert(1)</script>',
    '10.1234/abc" onclick="alert(1)',
    '10.1234/test{evil}',
    'javascript:alert(1)'
  ];

  for (const badDoi of abnormalDoiInputs) {
    const res = formatAuthorDoi(badDoi);
    assert.equal(res.hasDoi, false, `DOI bất thường "${badDoi}" phải có hasDoi = false`);
    assert.equal(res.cleanDoi, '');
    assert.equal(res.doiUrl, '');

    const cardHtml = renderPublishedSubmissionCard({ maBaiBao: 1, maDOI: badDoi });
    assert.ok(!cardHtml.includes('href="https://doi.org/'), `DOI bất thường "${badDoi}" không được tạo liên kết`);
    assert.ok(!cardHtml.includes('<script>'), 'Không bị chèn mã script');
    assert.ok(!cardHtml.includes('onclick="alert(1)"'), 'Không bị chèn thuộc tính onclick');
    assertNoSampleData(cardHtml, `Abnormal DOI: ${badDoi}`);
  }

  // Các tiền tố URL chuẩn phải được chuẩn hóa sạch
  const validDoiPrefixes = [
    { input: '10.59876/huit.jsc.2026.1', expected: '10.59876/huit.jsc.2026.1' },
    { input: 'https://doi.org/10.59876/huit.jsc.2026.2', expected: '10.59876/huit.jsc.2026.2' },
    { input: 'http://doi.org/10.59876/huit.jsc.2026.3', expected: '10.59876/huit.jsc.2026.3' },
    { input: 'https://dx.doi.org/10.59876/huit.jsc.2026.4', expected: '10.59876/huit.jsc.2026.4' }
  ];

  for (const item of validDoiPrefixes) {
    const res = formatAuthorDoi(item.input);
    assert.equal(res.hasDoi, true);
    assert.equal(res.cleanDoi, item.expected);
    assert.equal(res.doiUrl, `https://doi.org/${item.expected}`);
  }
}

// CASE 7: Thoát ký tự HTML (XSS Sanitization) trên toàn bộ trường dữ liệu
{
  const maliciousSub = {
    maBaiBao: 999,
    maDinhDanh: '<script>alert(1)</script>',
    tieuDe: 'Bài viết <img src=x onerror=alert(2)> & "test"',
    tieuDeTiengAnh: 'English <b onmouseover=alert(3)>title</b>',
    chuyenNganh: 'Khoa học & <Công nghệ>',
    tenSoTapChi: 'Số <1> "đặc biệt" & hot',
    maDOI: '10.59876/huit.<evil>'
  };

  const safeHtml = renderPublishedSubmissionCard(maliciousSub);
  assert.ok(!safeHtml.includes('<script>alert(1)</script>'), 'Mã định danh phải được escape');
  assert.ok(!safeHtml.includes('<img src=x onerror=alert(2)>'), 'Tiêu đề phải được escape');
  assert.ok(!safeHtml.includes('<b onmouseover=alert(3)>'), 'Tiêu đề tiếng Anh phải được escape');
  assert.ok(safeHtml.includes('&amp;'), 'Ký tự & phải được chuyển đổi thành &amp;');
}

console.log('PASS: test_author_publication_metadata.cjs hoàn thành xuất sắc tất cả 7 nhóm ca kiểm thử!');
