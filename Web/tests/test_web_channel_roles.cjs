const assert = require('assert');
const fs = require('fs');
const path = require('path');
const vm = require('vm');

const ROOT = path.resolve(__dirname, '..');
const interactionsCode = fs.readFileSync(path.join(ROOT, 'journal-interactions.js'), 'utf8');
const editorialWorkflowCode = fs.readFileSync(path.join(ROOT, 'editorial-workflow.js'), 'utf8');
const loginHtml = fs.readFileSync(path.join(ROOT, 'login.html'), 'utf8');

// Trích xuất hàm getSafeLoginDestination thực từ login.html
const loginFnMatch = loginHtml.match(/function getSafeLoginDestination\(\)\s*\{[\s\S]*?\n  \}/);
assert(loginFnMatch, 'Phải tìm thấy getSafeLoginDestination trong login.html');
const loginFnCode = loginFnMatch[0];

// Tạo phần tử DOM mock đa năng hỗ trợ cả truy cập thuộc tính và lắng nghe sự kiện
function createMockElement(id = 'mock-element') {
  return {
    id,
    hidden: true,
    value: '',
    textContent: '',
    innerText: '',
    dataset: {},
    style: {},
    disabled: false,
    classList: {
      add() {},
      remove() {},
      contains() { return false; }
    },
    setAttribute() {},
    removeAttribute() {},
    addEventListener() {},
    replaceChildren() {},
    append() {},
    querySelector: () => createMockElement(id + '-child'),
    querySelectorAll: () => [],
    focus() {},
    scrollIntoView() {},
    dispatchEvent() {},
    onclick: null,
    onsubmit: null,
    oninput: null
  };
}

// Hàm khởi tạo môi trường sandbox nạp journal-interactions.js và login.html
function createInteractionsSandbox(userFixture) {
  const elements = {};
  function getEl(id) {
    if (!elements[id]) elements[id] = createMockElement(id);
    return elements[id];
  }

  const authContainer = {
    dataset: {},
    innerHTML: '',
    querySelector: () => null,
    querySelectorAll: () => [],
    contains: () => false
  };

  const documentMock = {
    getElementById: getEl,
    querySelectorAll: (sel) => {
      if (sel === '.auth-links') return [authContainer];
      return [];
    },
    querySelector: () => null,
    createElement: (tag) => createMockElement(tag),
    addEventListener: () => {}
  };

  let redirectedLocation = null;
  const windowMock = {
    location: {
      href: 'https://huitjournal.test/profile.html',
      pathname: '/profile.html',
      search: '',
      replace: (loc) => { redirectedLocation = loc; }
    },
    localStorage: {
      getItem: (k) => {
        if (k === 'journal_token') return 'mock-token-123';
        if (k === 'journal_user') return JSON.stringify({ isLoggedIn: true, ...userFixture });
        return null;
      },
      setItem: () => {},
      removeItem: () => {}
    },
    sessionStorage: {
      getItem: () => null,
      setItem: () => {},
      removeItem: () => {}
    },
    document: documentMock,
    addEventListener: () => {},
    setInterval: () => 1,
    clearInterval: () => {},
    setTimeout: (fn) => typeof fn === 'function' && fn(),
    clearTimeout: () => {},
    URLSearchParams
  };

  const sandbox = {
    window: windowMock,
    document: documentMock,
    localStorage: windowMock.localStorage,
    sessionStorage: windowMock.sessionStorage,
    location: windowMock.location,
    setInterval: windowMock.setInterval,
    clearInterval: windowMock.clearInterval,
    setTimeout: windowMock.setTimeout,
    clearTimeout: windowMock.clearTimeout,
    console,
    URLSearchParams,
    Headers: globalThis.Headers,
    FormData: globalThis.FormData,
    AbortController: globalThis.AbortController,
    API_BASE: 'https://api.test',
    fetchWithTimeout: () => Promise.resolve({ ok: true, json: () => Promise.resolve({}) }),
    getAuthContainerHtml: () => authContainer.innerHTML
  };

  vm.createContext(sandbox);
  vm.runInContext(interactionsCode, sandbox);
  vm.runInContext(loginFnCode, sandbox);

  return sandbox;
}

// Nạp và thực thi mã THẬT editorial-workflow.js trong VM bằng cách bắt callback DOMContentLoaded
async function executeEditorialWorkflowInVM(userFixture, codeToRun = editorialWorkflowCode) {
  const elements = {};
  function getEl(id) {
    if (!elements[id]) elements[id] = createMockElement(id);
    return elements[id];
  }

  elements['staff-work'] = createMockElement('staff-work');
  elements['final-work'] = createMockElement('final-work');
  elements['status'] = createMockElement('status');
  elements['inbox'] = createMockElement('inbox');

  let domContentLoadedCallback = null;
  let redirectedLocation = null;
  let metricsCalled = false;
  let inboxCalled = false;

  const documentMock = {
    getElementById: getEl,
    querySelectorAll: () => [],
    querySelector: () => null,
    createElement: (tag) => createMockElement(tag),
    addEventListener: (evt, cb) => {
      if (evt === 'DOMContentLoaded') domContentLoadedCallback = cb;
    }
  };

  const windowMock = {
    location: {
      href: 'https://huitjournal.test/editorial-workflow.html',
      pathname: '/editorial-workflow.html',
      search: '',
      replace: (loc) => { redirectedLocation = loc; }
    },
    localStorage: {
      getItem: (k) => {
        if (k === 'journal_token') return 'mock-editorial-token';
        if (k === 'journal_user') return JSON.stringify({ isLoggedIn: true, ...userFixture });
        return null;
      },
      setItem: () => {},
      removeItem: () => {}
    },
    sessionStorage: {
      getItem: () => null,
      setItem: () => {},
      removeItem: () => {}
    },
    document: documentMock,
    addEventListener: () => {},
    setInterval: () => 1,
    clearInterval: () => {},
    setTimeout: (fn) => typeof fn === 'function' && fn(),
    clearTimeout: () => {},
    URLSearchParams
  };

  const sandbox = {
    window: windowMock,
    document: documentMock,
    localStorage: windowMock.localStorage,
    sessionStorage: windowMock.sessionStorage,
    location: windowMock.location,
    setInterval: windowMock.setInterval,
    clearInterval: windowMock.clearInterval,
    setTimeout: windowMock.setTimeout,
    clearTimeout: windowMock.clearTimeout,
    console,
    URLSearchParams,
    Headers: globalThis.Headers,
    FormData: globalThis.FormData,
    AbortController: globalThis.AbortController,
    API_BASE: 'https://api.test',
    fetch: async (url) => {
      if (url.includes('desktop-editorial/metrics')) {
        metricsCalled = true;
        return { ok: true, json: async () => ({ tongBaiBao: 10, dangPhanBien: 5, canChinhSua: 2, daXuatBan: 3 }) };
      }
      return { ok: true, json: async () => ({}) };
    },
    journalWorkflow: {
      request: async (path) => {
        if (path.startsWith('inbox/page')) {
          inboxCalled = true;
          return { total: 0, pageSize: 20, items: [] };
        }
        return {};
      }
    }
  };

  vm.createContext(sandbox);
  // Nạp journal-interactions.js trước để cung cấp helper và apiGetProfile
  vm.runInContext(interactionsCode, sandbox);
  // Override apiGetProfile sau khi nạp để trả về fixture người dùng đang test
  sandbox.apiGetProfile = () => Promise.resolve(userFixture);
  // Nạp mã editorial-workflow.js (hoặc mã đột biến)
  vm.runInContext(codeToRun, sandbox);

  assert(typeof domContentLoadedCallback === 'function', 'Phải đăng ký callback DOMContentLoaded trong editorial-workflow.js');
  // Thực thi callback DOMContentLoaded thật
  await domContentLoadedCallback();

  return {
    redirectedLocation,
    metricsCalled,
    inboxCalled,
    staffWorkHidden: elements['staff-work'].hidden,
    finalWorkHidden: elements['final-work'].hidden,
    statusText: elements['status'].textContent
  };
}

// Khẳng định tĩnh (Static Assertions) trên mã nguồn thật của editorial-workflow.js
function runStaticAssertions() {
  console.log('--- KHẲNG ĐỊNH TĨNH (STATIC ASSERTIONS) TRÊN MÃ NGUỒN THẬT ---');

  // 1. Kiểm tra guard role nằm trước lời gọi loadMetrics / load
  const profileIndex = editorialWorkflowCode.indexOf('apiGetProfile()');
  const guardIndex = editorialWorkflowCode.indexOf('if (!isEditorial)');
  const loadIndex = editorialWorkflowCode.indexOf('Promise.all([loadMetrics(), load()])');
  assert(profileIndex > -1 && guardIndex > -1 && loadIndex > -1, 'Mã nguồn phải có đủ apiGetProfile, guard if (!isEditorial) và Promise.all');
  assert(profileIndex < guardIndex, 'apiGetProfile phải được gọi trước guard check');
  assert(guardIndex < loadIndex, 'Guard check if (!isEditorial) phải nằm trước Promise.all([loadMetrics(), load()])');

  // 2. Kiểm tra return ngay sau window.location.replace
  const redirectIndex = editorialWorkflowCode.indexOf('window.location.replace(destination);');
  assert(redirectIndex > -1, 'Mã nguồn phải có window.location.replace(destination)');
  const sliceAfterRedirect = editorialWorkflowCode.slice(redirectIndex, redirectIndex + 80);
  assert(/window\.location\.replace\(destination\);\s*return;/.test(sliceAfterRedirect), 'Ngay sau window.location.replace(destination) bắt buộc phải có return;');

  // 3. Kiểm tra final-work luôn ẩn và canDecide = false
  assert(editorialWorkflowCode.includes("canDecide = false;"), 'canDecide phải được gán cố định = false trên Web');
  assert(editorialWorkflowCode.includes("document.getElementById('final-work').hidden = true;"), 'final-work phải được gán hidden = true');

  console.log('[STATIC PASS] Rào chắn mã nguồn, thứ tự khởi tạo, lệnh return và khóa final-work đạt 100%.\n');
}

// Kiểm thử đột biến (Mutation Checks) chỉ trên chuỗi mã trong bộ nhớ
async function runMutationChecks() {
  console.log('--- KIỂM THỬ ĐỘT BIẾN (IN-MEMORY MUTATION CHECKS) ---');

  const bbtUser = { maNguoiDung: 901, hoTen: 'Mutation Test BBT', vaiTros: ['Ban biên tập'] };
  const adminUser = { maNguoiDung: 902, hoTen: 'Mutation Test Admin', vaiTros: ['Quản trị hệ thống'] };

  // Đột biến (a): Cố tình mở final-work ở mã thật
  const targetFinalWorkRegex = /canDecide\s*=\s*false;\s*document\.getElementById\('final-work'\)\.hidden\s*=\s*true;/;
  if (!targetFinalWorkRegex.test(editorialWorkflowCode)) {
    throw new Error(`[MUTATION SETUP ERROR] Không tìm thấy chuỗi ẩn final-work đích khớp biểu thức chính quy`);
  }
  const mutatedCodeA = editorialWorkflowCode.replace(
    targetFinalWorkRegex,
    "canDecide = true;\n    document.getElementById('final-work').hidden = false;"
  );

  let caughtMutationA = false;
  let mutationAReason = '';
  try {
    const resultA = await executeEditorialWorkflowInVM(bbtUser, mutatedCodeA);
    assert.strictEqual(resultA.finalWorkHidden, true, 'final-work bắt buộc phải ẩn (hidden = true)');
  } catch (err) {
    if (err.name === 'AssertionError' && err.message.includes('final-work bắt buộc phải ẩn')) {
      caughtMutationA = true;
      mutationAReason = err.message;
    } else {
      throw err;
    }
  }
  assert.strictEqual(caughtMutationA, true, 'Đột biến A (mở final-work) phải bị chặn bởi assert');
  console.log(`[PASS] Đột biến (a) mở final-work: ĐÃ PHÁT HIỆN VÀ CHẶN THÀNH CÔNG.`);
  console.log(`       - Bị chặn bởi assert: "${mutationAReason}"`);

  // Đột biến (b1): Bỏ lệnh return sau khi redirect unauthorized
  const targetRedirectReturnRegex = /window\.location\.replace\(destination\);\s*return;/;
  if (!targetRedirectReturnRegex.test(editorialWorkflowCode)) {
    throw new Error(`[MUTATION SETUP ERROR] Không tìm thấy chuỗi redirect+return đích khớp biểu thức chính quy`);
  }
  const mutatedCodeB1 = editorialWorkflowCode.replace(
    targetRedirectReturnRegex,
    "window.location.replace(destination); /* omitted return */"
  );

  let caughtMutationB1 = false;
  let mutationB1Reason = '';
  try {
    const resultB1 = await executeEditorialWorkflowInVM(adminUser, mutatedCodeB1);
    assert.strictEqual(resultB1.metricsCalled, false, 'Tài khoản không được phép KHÔNG ĐƯỢC gọi loadMetrics');
    assert.strictEqual(resultB1.inboxCalled, false, 'Tài khoản không được phép KHÔNG ĐƯỢC gọi loadInbox');
  } catch (err) {
    if (err.name === 'AssertionError' && (err.message.includes('KHÔNG ĐƯỢC gọi loadMetrics') || err.message.includes('KHÔNG ĐƯỢC gọi loadInbox'))) {
      caughtMutationB1 = true;
      mutationB1Reason = err.message;
    } else {
      throw err;
    }
  }
  assert.strictEqual(caughtMutationB1, true, 'Đột biến B1 (bỏ return sau guard) phải bị chặn bởi assert');
  console.log(`[PASS] Đột biến (b1) bỏ return sau guard: ĐÃ PHÁT HIỆN VÀ CHẶN THÀNH CÔNG.`);
  console.log(`       - Bị chặn bởi assert: "${mutationB1Reason}"`);

  // Đột biến (b2): Cố tình gọi load() startup trước khi guard kiểm tra role
  const targetStartupBeforeGuardRegex = /try\s*\{\s*const\s+user\s*=\s*await\s+apiGetProfile\(\);/;
  if (!targetStartupBeforeGuardRegex.test(editorialWorkflowCode)) {
    throw new Error(`[MUTATION SETUP ERROR] Không tìm thấy chuỗi bắt đầu guard đích khớp biểu thức chính quy`);
  }
  const mutatedCodeB2 = editorialWorkflowCode.replace(
    targetStartupBeforeGuardRegex,
    "try {\n    await load();\n    const user = await apiGetProfile();"
  );

  let caughtMutationB2 = false;
  let mutationB2Reason = '';
  try {
    const resultB2 = await executeEditorialWorkflowInVM(adminUser, mutatedCodeB2);
    assert.strictEqual(resultB2.inboxCalled, false, 'Tài khoản không được phép KHÔNG ĐƯỢC gọi loadInbox');
  } catch (err) {
    if (err.name === 'AssertionError' && err.message.includes('KHÔNG ĐƯỢC gọi loadInbox')) {
      caughtMutationB2 = true;
      mutationB2Reason = err.message;
    } else {
      throw err;
    }
  }
  assert.strictEqual(caughtMutationB2, true, 'Đột biến B2 (gọi inbox trước guard) phải bị chặn bởi assert');
  console.log(`[PASS] Đột biến (b2) gọi inbox trước guard: ĐÃ PHÁT HIỆN VÀ CHẶN THÀNH CÔNG.`);
  console.log(`       - Bị chặn bởi assert: "${mutationB2Reason}"\n`);
}

async function runTests() {
  console.log('=== KIỂM THỬ THỰC THI MÃ THẬT & PHÂN KÊNH VAI TRÒ GIAO DIỆN WEB (WEB_CHANNEL_TEST_02A) ===\n');

  // Chạy các khẳng định tĩnh trước
  runStaticAssertions();

  const testCases = [
    {
      name: 'Ca 1: Admin đơn role',
      user: { maNguoiDung: 101, hoTen: 'Nguyễn Admin', vaiTros: ['Quản trị hệ thống'] },
      expected: {
        isEditorial: false,
        isAuthor: false,
        isReviewer: false,
        defaultConsole: 'profile.html',
        safeNextEditorial: 'profile.html',
        menuHasEditorial: false,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: 'profile.html',
        metricsCalled: false,
        inboxCalled: false,
        staffWorkHidden: true,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 2: Tổng biên tập đơn role',
      user: { maNguoiDung: 102, hoTen: 'Trần Tổng Biên Tập', vaiTros: ['Tổng biên tập'] },
      expected: {
        isEditorial: false,
        isAuthor: false,
        isReviewer: false,
        defaultConsole: 'profile.html',
        safeNextEditorial: 'profile.html',
        menuHasEditorial: false,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: 'profile.html',
        metricsCalled: false,
        inboxCalled: false,
        staffWorkHidden: true,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 3: Admin + Tác giả',
      user: { maNguoiDung: 103, hoTen: 'Lê Admin Tác Giả', vaiTros: ['Quản trị hệ thống', 'Tác giả'] },
      expected: {
        isEditorial: false,
        isAuthor: true,
        isReviewer: false,
        defaultConsole: 'author.html',
        safeNextEditorial: 'author.html',
        menuHasEditorial: false,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: 'author.html',
        metricsCalled: false,
        inboxCalled: false,
        staffWorkHidden: true,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 4: Tổng biên tập + Chuyên gia phản biện',
      user: { maNguoiDung: 104, hoTen: 'Phạm TBT Phản Biện', vaiTros: ['Tổng biên tập', 'Chuyên gia phản biện'] },
      expected: {
        isEditorial: false,
        isAuthor: false,
        isReviewer: true,
        defaultConsole: 'reviewer.html',
        safeNextEditorial: 'reviewer.html',
        menuHasEditorial: false,
        menuHasReviewer: true,
        menuHasAuthor: true,
        guardRedirect: 'reviewer.html',
        metricsCalled: false,
        inboxCalled: false,
        staffWorkHidden: true,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 5: Ban biên tập đơn role',
      user: { maNguoiDung: 105, hoTen: 'Võ Ban Biên Tập', vaiTros: ['Ban biên tập'] },
      expected: {
        isEditorial: true,
        isAuthor: false,
        isReviewer: false,
        defaultConsole: 'editorial-workflow.html',
        safeNextEditorial: 'editorial-workflow.html',
        menuHasEditorial: true,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: null,
        metricsCalled: true,
        inboxCalled: true,
        staffWorkHidden: false,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 6: Ban biên tập + Admin',
      user: { maNguoiDung: 106, hoTen: 'Đỗ BBT kiêm Admin', vaiTros: ['Ban biên tập', 'Quản trị hệ thống'] },
      expected: {
        isEditorial: true,
        isAuthor: false,
        isReviewer: false,
        defaultConsole: 'editorial-workflow.html',
        safeNextEditorial: 'editorial-workflow.html',
        menuHasEditorial: true,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: null,
        metricsCalled: true,
        inboxCalled: true,
        staffWorkHidden: false,
        finalWorkHidden: true
      }
    },
    {
      name: 'Ca 7: Ban biên tập + Tổng biên tập',
      user: { maNguoiDung: 107, hoTen: 'Hoàng BBT kiêm TBT', vaiTros: ['Ban biên tập', 'Tổng biên tập'] },
      expected: {
        isEditorial: true,
        isAuthor: false,
        isReviewer: false,
        defaultConsole: 'editorial-workflow.html',
        safeNextEditorial: 'editorial-workflow.html',
        menuHasEditorial: true,
        menuHasReviewer: false,
        menuHasAuthor: true,
        guardRedirect: null,
        metricsCalled: true,
        inboxCalled: true,
        staffWorkHidden: false,
        finalWorkHidden: true
      }
    }
  ];

  console.log('--- KIỂM THỬ THỰC THI 7 CA VAI TRÒ TRÊN MÃ THẬT ---');
  let passedCases = 0;

  for (const tc of testCases) {
    const sb = createInteractionsSandbox(tc.user);

    // 1. Kiểm tra Predicates thực
    const isEditorial = sb.hasEditorialRole(tc.user);
    const isAuthor = sb.hasAuthorRole(tc.user);
    const isReviewer = sb.hasReviewerRole(tc.user);
    assert.strictEqual(isEditorial, tc.expected.isEditorial, `${tc.name}: hasEditorialRole không khớp`);
    assert.strictEqual(isAuthor, tc.expected.isAuthor, `${tc.name}: hasAuthorRole không khớp`);
    assert.strictEqual(isReviewer, tc.expected.isReviewer, `${tc.name}: hasReviewerRole không khớp`);

    // 2. Kiểm tra Default Console Path thực
    const defaultConsole = sb.getDefaultConsolePath(tc.user);
    assert.strictEqual(defaultConsole, tc.expected.defaultConsole, `${tc.name}: getDefaultConsolePath không khớp`);

    // 3. Kiểm tra Next URL destination thực từ login.html
    sb.window.location.search = '?next=editorial-workflow.html';
    const nextDestination = sb.getSafeLoginDestination();
    assert.strictEqual(nextDestination, tc.expected.safeNextEditorial, `${tc.name}: getSafeLoginDestination với next=editorial-workflow không khớp`);

    // 4. Kiểm tra HTML Menu Render thực tế từ renderAuthNavbar()
    sb.renderAuthNavbar();
    const renderedMenuHtml = sb.getAuthContainerHtml();
    const hasEditorialInMenu = renderedMenuHtml.includes('editorial-workflow.html');
    const hasReviewerInMenu = renderedMenuHtml.includes('reviewer.html');
    const hasAuthorInMenu = renderedMenuHtml.includes('author.html');
    const hasProfileInMenu = renderedMenuHtml.includes('profile.html');

    assert.strictEqual(hasEditorialInMenu, tc.expected.menuHasEditorial, `${tc.name}: Menu editorial-workflow.html không khớp`);
    assert.strictEqual(hasReviewerInMenu, tc.expected.menuHasReviewer, `${tc.name}: Menu reviewer.html không khớp`);
    assert.strictEqual(hasAuthorInMenu, tc.expected.menuHasAuthor, `${tc.name}: Menu author.html không khớp`);
    assert.strictEqual(hasProfileInMenu, true, `${tc.name}: Menu profile.html bắt buộc phải có`);

    // 5. Thực thi mã THẬT editorial-workflow.js trong VM và kiểm tra các trạng thái
    const runtimeResult = await executeEditorialWorkflowInVM(tc.user);
    assert.strictEqual(runtimeResult.redirectedLocation, tc.expected.guardRedirect, `${tc.name}: redirectLocation không khớp`);
    assert.strictEqual(runtimeResult.metricsCalled, tc.expected.metricsCalled, `${tc.name}: metricsCalled không khớp`);
    assert.strictEqual(runtimeResult.inboxCalled, tc.expected.inboxCalled, `${tc.name}: inboxCalled không khớp`);
    assert.strictEqual(runtimeResult.staffWorkHidden, tc.expected.staffWorkHidden, `${tc.name}: staffWorkHidden không khớp`);
    assert.strictEqual(runtimeResult.finalWorkHidden, tc.expected.finalWorkHidden, `${tc.name}: finalWorkHidden không khớp`);

    console.log(`[PASS] ${tc.name}`);
    console.log(`       - Predicate: editorial=${isEditorial}, author=${isAuthor}, reviewer=${isReviewer}`);
    console.log(`       - Default Console: ${defaultConsole} | Next safe: ${nextDestination}`);
    console.log(`       - Menu render: editorial=${hasEditorialInMenu}, reviewer=${hasReviewerInMenu}, author=${hasAuthorInMenu}`);
    console.log(`       - Mã thật VM: redirect=${runtimeResult.redirectedLocation || 'none'}, metrics=${runtimeResult.metricsCalled}, inbox=${runtimeResult.inboxCalled}, staffHidden=${runtimeResult.staffWorkHidden}, finalHidden=${runtimeResult.finalWorkHidden}`);
    passedCases++;
  }

  console.log(`\n=> KẾT QUẢ 7 CA VAI TRÒ: ${passedCases}/${testCases.length} ca test ĐẠT 100%!\n`);

  // Chạy kiểm thử đột biến
  await runMutationChecks();

  console.log('=== TẤT CẢ CÁC PHẦN KIỂM THỬ WEB_CHANNEL_TEST_02A ĐÃ HOÀN TẤT THÀNH CÔNG ===');
}

runTests().catch(err => {
  console.error('\n[FAIL] Kiểm thử thất bại:', err);
  process.exit(1);
});
