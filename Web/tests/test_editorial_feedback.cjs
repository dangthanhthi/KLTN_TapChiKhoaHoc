const assert = require('assert');
const fs = require('fs');
const path = require('path');
const vm = require('vm');

const ROOT = path.resolve(__dirname, '..');
const interactionsCode = fs.readFileSync(path.join(ROOT, 'journal-interactions.js'), 'utf8');
const editorialWorkflowCode = fs.readFileSync(path.join(ROOT, 'editorial-workflow.js'), 'utf8');

// Tạo mock element DOM đa năng mô phỏng cây phân cấp và ngắt kết nối (detachment)
function createMockElement(tagOrId = 'mock-elem') {
  const children = [];
  const listeners = {};
  const attrs = {};
  const dataset = {};
  const classListSet = new Set();

  const elem = {
    tagName: tagOrId.toUpperCase(),
    id: tagOrId,
    name: tagOrId,
    value: '',
    textContent: '',
    innerText: '',
    innerHTML: '',
    dataset,
    style: {},
    disabled: false,
    hidden: false,
    checked: false,
    files: [{ name: 'test.pdf', size: 1024 }],
    required: false,
    minLength: 0,
    maxLength: 0,
    rows: 0,
    parentElement: null,
    onclick: null,
    onsubmit: null,
    oninput: null,
    onchange: null,
    _lastScrollOpts: undefined,

    get isConnected() {
      let curr = elem;
      while (curr) {
        if (curr._isDocument || curr.id === 'root') return true;
        curr = curr.parentElement;
      }
      return false;
    },

    get className() {
      return [...classListSet].join(' ');
    },
    set className(val) {
      classListSet.clear();
      if (val) val.split(/\s+/).filter(Boolean).forEach(c => classListSet.add(c));
    },
    classList: {
      add(cls) { classListSet.add(cls); },
      remove(cls) { classListSet.delete(cls); },
      contains(cls) { return classListSet.has(cls); }
    },
    setAttribute(k, v) { attrs[k] = String(v); },
    getAttribute(k) { return attrs[k] || null; },
    removeAttribute(k) { delete attrs[k]; },
    addEventListener(evt, fn) {
      if (!listeners[evt]) listeners[evt] = [];
      listeners[evt].push(fn);
    },
    dispatchEvent(evt) {
      const type = evt?.type || evt;
      if (listeners[type]) listeners[type].forEach(fn => fn(evt));
      if (typeof elem['on' + type] === 'function') elem['on' + type](evt);
    },
    replaceChildren(...newChildren) {
      // Ngắt kết nối tất cả các con hiện tại (mô phỏng chính xác DOM detach)
      for (const old of children) {
        if (old && typeof old === 'object') {
          old.parentElement = null;
        }
      }
      children.length = 0;
      newChildren.forEach(c => {
        if (c && typeof c === 'object') {
          c.parentElement = elem;
          children.push(c);
        }
      });
    },
    before(newElem) {
      if (elem.parentElement) {
        newElem.parentElement = elem.parentElement;
        const idx = elem.parentElement.children.indexOf(elem);
        if (idx !== -1) {
          elem.parentElement.children.splice(idx, 0, newElem);
        } else {
          elem.parentElement.children.unshift(newElem);
        }
      }
    },
    after(newElem) {
      if (elem.parentElement) {
        newElem.parentElement = elem.parentElement;
        const idx = elem.parentElement.children.indexOf(elem);
        if (idx !== -1) {
          elem.parentElement.children.splice(idx + 1, 0, newElem);
        } else {
          elem.parentElement.children.push(newElem);
        }
      }
    },
    append(...newChildren) {
      newChildren.forEach(c => {
        if (c && typeof c === 'object') {
          c.parentElement = elem;
          children.push(c);
        } else if (typeof c === 'string') {
          elem.textContent += c;
        }
      });
    },
    querySelector(sel) {
      const all = elem.querySelectorAll(sel);
      return all.length > 0 ? all[0] : null;
    },
    querySelectorAll(sel) {
      const results = [];
      function collect(node) {
        if (!node || !node.children) return;
        for (const c of node.children) {
          if (sel === 'button' && (c.tagName === 'BUTTON' || (c.getAttribute && c.getAttribute('type') === 'submit'))) {
            results.push(c);
          } else if (sel === '.form-feedback' && ((c.classList && c.classList.contains('form-feedback')) || (c.className && c.className.includes('form-feedback')))) {
            results.push(c);
          } else if (sel === '.workflow-actions' && ((c.classList && c.classList.contains('workflow-actions')) || (c.className && c.className.includes('workflow-actions')))) {
            results.push(c);
          }
          collect(c);
        }
      }
      collect(elem);
      return results;
    },
    closest(sel) {
      if (sel === 'form') {
        let curr = elem;
        while (curr) {
          if (curr.tagName === 'FORM') return curr;
          curr = curr.parentElement;
        }
      } else if (sel === '#inbox') {
        let curr = elem;
        while (curr) {
          if (curr.id === 'inbox') return curr;
          curr = curr.parentElement;
        }
      }
      return null;
    },
    focus() {},
    scrollIntoView(opts) { elem._lastScrollOpts = opts; },
    children
  };
  return elem;
}

// Khởi tạo môi trường VM nạp editorial-workflow.js
function setupFeedbackTestEnvironment() {
  const root = createMockElement('root');
  root._isDocument = true;

  const elements = {};
  function getEl(id) {
    if (!elements[id]) {
      const el = createMockElement(id);
      el.parentElement = root;
      root.children.push(el);

      if (['screening', 'release-author-response', 'review-queue', 'review-direct', 'upload-document', 'replace-reviewer', 'publication', 'notice', 'doi-management'].includes(id)) {
        el.tagName = 'FORM';
        const actions = createMockElement('workflow-actions');
        actions.classList.add('workflow-actions');
        actions.parentElement = el;
        el.children.push(actions);
        const submitBtn = createMockElement('button');
        submitBtn.tagName = 'BUTTON';
        submitBtn.setAttribute('type', 'submit');
        submitBtn.parentElement = actions;
        actions.children.push(submitBtn);
      }
      elements[id] = el;
    }
    return elements[id];
  }

  // Pre-seed các phần tử quan trọng
  const statusEl = getEl('status');
  statusEl.classList.add('workflow-status');

  const inboxFeedbackEl = getEl('inbox-feedback');
  inboxFeedbackEl.classList.add('form-feedback');
  inboxFeedbackEl.hidden = true;

  const inboxEl = getEl('inbox');
  inboxEl.classList.add('inbox-container');

  let domContentLoadedCallback = null;
  const documentMock = {
    _isDocument: true,
    getElementById: (id) => getEl(id),
    contains: (node) => {
      let curr = node;
      while (curr) {
        if (curr === documentMock || curr._isDocument || curr === root) return true;
        curr = curr.parentElement;
      }
      return false;
    },
    querySelector: () => null,
    querySelectorAll: () => [],
    createElement: (tag) => createMockElement(tag),
    addEventListener: (evt, cb) => {
      if (evt === 'DOMContentLoaded') domContentLoadedCallback = cb;
    }
  };

  const userFixture = { maNguoiDung: 201, hoTen: 'Biên Tập Viên Test', vaiTros: ['Ban biên tập'] };

  let workflowRequestHandler = () => Promise.resolve({});
  let fetchHandler = (url) => {
    if (url && url.includes('desktop-editorial/metrics')) {
      return Promise.resolve({ ok: true, json: () => Promise.resolve({ tongBaiBao: 10, dangPhanBien: 5, canChinhSua: 2, daXuatBan: 3 }) });
    }
    return Promise.resolve({ ok: true, json: () => Promise.resolve({}) });
  };

  const windowMock = {
    location: {
      href: 'https://huitjournal.test/editorial-workflow.html',
      pathname: '/editorial-workflow.html',
      search: '',
      replace: () => {}
    },
    localStorage: {
      getItem: (k) => k === 'journal_user' ? JSON.stringify({ isLoggedIn: true, ...userFixture }) : (k === 'journal_token' ? 'test-token' : null),
      setItem: () => {},
      removeItem: () => {}
    },
    sessionStorage: { getItem: () => null, setItem: () => {}, removeItem: () => {} },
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
    FormData: class MockFormData { append() {} },
    AbortController: globalThis.AbortController,
    API_BASE: 'https://api.test',
    apiGetProfile: () => Promise.resolve(userFixture),
    fetchWithTimeout: (url, opts) => fetchHandler(url, opts),
    fetch: (url, opts) => fetchHandler(url, opts),
    journalWorkflow: {
      request: async (path, opts) => {
        const res = await workflowRequestHandler(path, opts);
        if (path && path.startsWith('inbox/page')) {
          return (res && Array.isArray(res.items)) ? res : { total: 0, pageSize: 20, items: [] };
        }
        return res;
      }
    }
  };

  vm.createContext(sandbox);
  vm.runInContext(interactionsCode, sandbox);
  sandbox.apiGetProfile = () => Promise.resolve(userFixture);
  vm.runInContext(editorialWorkflowCode, sandbox);

  return {
    sandbox,
    getEl,
    statusEl,
    documentMock,
    domContentLoadedCallback,
    setWorkflowRequestHandler: (fn) => { workflowRequestHandler = fn; },
    setFetchHandler: (fn) => { fetchHandler = fn; }
  };
}

async function runFeedbackTests() {
  console.log('=== KIỂM THỬ THÔNG BÁO PHẢN HỒI TẬP TRUNG GẦN BIỂU MẪU (WEB_FEEDBACK_FIX_03A) ===\n');

  const env = setupFeedbackTestEnvironment();
  assert(typeof env.domContentLoadedCallback === 'function', 'Phải đăng ký callback DOMContentLoaded');
  await env.domContentLoadedCallback();

  // Test 1: Lỗi / Success gắn đúng phạm vi biểu mẫu liên quan (Form Scope)
  console.log('--- TEST 1: HIỂN THỊ PHẢN HỒI ĐÚNG SCOPE BIỂU MẪU (KHÔNG DÙNG #STATUS TOÀN TRANG) ---');
  const screeningForm = env.getEl('screening');
  const articleInput = env.getEl('article');
  articleInput.value = '19';

  // 1a. Submit thành công
  env.setWorkflowRequestHandler((route) => {
    if (route.includes('screening')) {
      return Promise.resolve({ success: true, message: 'Đã lưu hồ sơ sơ duyệt thành công.' });
    }
    return Promise.resolve({});
  });

  screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
  await new Promise(resolve => setTimeout(resolve, 10));

  const screeningFeedback = screeningForm.querySelector('.form-feedback');
  assert(screeningFeedback, 'Biểu mẫu screening phải có phần tử .form-feedback cục bộ');
  assert.strictEqual(screeningFeedback.textContent, 'Đã lưu trên hệ thống.', 'Thông báo thành công phải hiển thị trên form');
  assert.strictEqual(screeningFeedback.dataset.error, 'false', 'data-error phải là false khi thành công');
  assert.strictEqual(screeningFeedback.getAttribute('role'), 'status', 'Phải có role="status" cho trợ năng');
  assert.strictEqual(screeningFeedback.getAttribute('aria-live'), 'polite', 'Phải có aria-live="polite"');
  assert.strictEqual(env.statusEl.textContent, '', '#status ở đầu trang không được hiển thị thông báo thành công của form');
  console.log('[PASS] 1a. Submit thành công gắn đúng .form-feedback của form; #status đầu trang không bị ghi đè.');

  // 1b. Lỗi validation phía client trên nút thao tác của form
  articleInput.value = '-1'; // Giá trị không hợp lệ
  const sendProofBtn = env.getEl('send-proof');
  sendProofBtn.dispatchEvent('click');
  await new Promise(resolve => setTimeout(resolve, 10));

  assert.strictEqual(screeningFeedback.textContent, 'Nhập mã bài hợp lệ.', 'Lỗi validation phải hiển thị ngay trên form');
  assert.strictEqual(screeningFeedback.dataset.error, 'true', 'data-error phải là true khi có lỗi');
  assert.strictEqual(env.statusEl.textContent, '', '#status đầu trang không bị ghi lỗi cục bộ');
  console.log('[PASS] 1b. Lỗi validation client gắn đúng .form-feedback của form, không đẩy lên #status.');

  // 1c. Lỗi API từ chối thao tác
  articleInput.value = '25';
  env.setWorkflowRequestHandler(() => Promise.reject(new Error('Bài báo không ở trạng thái hợp lệ để sơ duyệt.')));
  screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
  await new Promise(resolve => setTimeout(resolve, 10));

  assert.strictEqual(screeningFeedback.textContent, 'Bài báo không ở trạng thái hợp lệ để sơ duyệt.', 'Lỗi API phải hiển thị trên form');
  assert.strictEqual(screeningFeedback.dataset.error, 'true', 'data-error phải là true khi API lỗi');
  assert.strictEqual(env.statusEl.textContent, '', '#status đầu trang không bị ảnh hưởng');
  console.log('[PASS] 1c. Lỗi API hiển thị trực tiếp tại .form-feedback của form; phân biệt rõ với toàn trang.');

  // Test 2: An toàn XSS - Nội dung lỗi API không được diễn dịch thành HTML
  console.log('\n--- TEST 2: AN TOÀN NỘI DUNG (DÙNG TEXTCONTENT, KHÔNG DIỄN DỊCH HTML) ---');
  const xssPayload = '<img src=x onerror=alert(1)><strong>Lỗi mã độc HTML</strong>';
  env.setWorkflowRequestHandler(() => Promise.reject(new Error(xssPayload)));
  screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
  await new Promise(resolve => setTimeout(resolve, 10));

  assert.strictEqual(screeningFeedback.textContent, xssPayload, 'textContent phải chứa nguyên bản chuỗi lỗi');
  assert(!screeningFeedback.children.some(c => c.tagName === 'IMG'), 'Tuyệt đối không render thẻ <img> từ nội dung lỗi');
  assert(!screeningFeedback.children.some(c => c.tagName === 'STRONG'), 'Tuyệt đối không render thẻ <strong> từ nội dung lỗi');
  console.log('[PASS] 2. Nội dung API trả về được gán an toàn qua textContent, không tạo phần tử DOM HTML.');

  // Test 3: Lặp submit không nhân bản DOM hoặc thông báo trùng
  console.log('\n--- TEST 3: SUBMIT NHIỀU LẦN KHÔNG NHÂN BẢN PHẦN TỬ FEEDBACK ---');
  env.setWorkflowRequestHandler(() => Promise.resolve({ success: true }));
  for (let i = 0; i < 5; i++) {
    articleInput.value = String(10 + i);
    screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
    await new Promise(resolve => setTimeout(resolve, 5));
  }

  const feedbackList = screeningForm.querySelectorAll('.form-feedback');
  assert.strictEqual(feedbackList.length, 1, 'Chỉ duy nhất một phần tử .form-feedback tồn tại trên biểu mẫu');
  assert.strictEqual(screeningFeedback.textContent, 'Đã lưu trên hệ thống.');
  console.log('[PASS] 3. Submit 5 lần liên tục chỉ duy trì đúng 1 phần tử .form-feedback, không nhân DOM.');

  // Test 4: Thao tác đồng thời giữa hai biểu mẫu độc lập không gán nhầm form
  console.log('\n--- TEST 4: HAI BIỂU MẪU ĐỒNG THỜI KHÔNG GÁN NHẦM PHẢN HỒI ---');
  const replaceForm = env.getEl('replace-reviewer');
  env.getEl('replace-assignment').value = '55';
  env.getEl('replace-user').value = '401';
  env.getEl('replace-reason').value = 'Lý do thay thế chuyên gia phản biện';

  let rejectReplace;
  let resolveScreening;
  env.setWorkflowRequestHandler((path) => {
    if (path.includes('screening')) {
      return new Promise((res) => { resolveScreening = () => res({ success: true }); });
    }
    if (path.includes('assignments')) {
      return new Promise((_, rej) => { rejectReplace = () => rej(new Error('Chuyên gia đã có trong danh sách phân công.')); });
    }
    return Promise.resolve({});
  });

  screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
  replaceForm.dispatchEvent({ type: 'submit', target: replaceForm, preventDefault() {} });

  resolveScreening();
  rejectReplace();
  await new Promise(resolve => setTimeout(resolve, 30));

  const replaceFeedback = replaceForm.querySelector('.form-feedback');
  assert(replaceFeedback, 'Biểu mẫu replace-reviewer phải có .form-feedback riêng');
  assert.notStrictEqual(screeningFeedback, replaceFeedback, 'Hai biểu mẫu phải có hai phần tử feedback độc lập');
  assert.strictEqual(screeningFeedback.textContent, 'Đã lưu trên hệ thống.', 'Screening phải giữ kết quả thành công');
  assert.strictEqual(screeningFeedback.dataset.error, 'false', 'Screening error phải là false');
  assert.strictEqual(replaceFeedback.textContent, 'Chuyên gia đã có trong danh sách phân công.', 'Replace phải nhận đúng lỗi của mình');
  assert.strictEqual(replaceFeedback.dataset.error, 'true', 'Replace error phải là true');
  console.log('[PASS] 4. Thao tác đồng thời được phân lập chuẩn xác, không gán nhầm giữa các biểu mẫu.');

  // Test 5: Nút bấm được phục hồi enabled, không bị kẹt disabled sau hoàn tất hoặc lỗi
  console.log('\n--- TEST 5: NÚT BẤM KHÔNG BỊ KẸT DISABLED SAU THAO TÁC HOẶC LỖI ---');
  const submitBtn = screeningForm.querySelector('button');
  assert(submitBtn, 'Biểu mẫu phải có nút submit');
  assert.strictEqual(submitBtn.disabled, false, 'Nút bấm phải ở trạng thái enabled sau khi xong');

  env.setWorkflowRequestHandler(() => Promise.reject(new Error('Server Internal Error 500')));
  screeningForm.dispatchEvent({ type: 'submit', target: screeningForm, preventDefault() {} });
  await new Promise(resolve => setTimeout(resolve, 10));

  assert.strictEqual(submitBtn.disabled, false, 'Nút bấm bắt buộc phải được phục hồi enabled trong khối finally');
  console.log('[PASS] 5. Khối finally bảo đảm nút bấm không bị kẹt disabled khi có ngoại lệ API.');

  // Test 6: Dynamic Inbox Form Success, Subtree Replace & Persistence in Document
  console.log('\n--- TEST 6: THÀNH CÔNG TỪ FORM ĐỘNG TỒN TẠI TRONG TÀI LIỆU SAU KHI INBOX REPLACE ---');
  let currentInboxItems = [{
    id: 88,
    kind: 'Contact',
    state: 'Pending',
    payload: JSON.stringify({ Subject: 'Hỏi về quy trình nộp bài', Email: 'author@huit.edu.vn' })
  }];

  env.setWorkflowRequestHandler((path) => {
    if (path.includes('inbox/page')) {
      return Promise.resolve({ total: currentInboxItems.length, pageSize: 20, items: currentInboxItems });
    }
    if (path.includes('contact/88/reply')) {
      // Khi trả lời thành công, hồ sơ chuyển sang Replied (bị lọc khỏi danh sách Pending)
      currentInboxItems = [];
      return Promise.resolve({ success: true, message: 'Đã lưu phản hồi liên hệ.' });
    }
    return Promise.resolve({});
  });

  // Tải lại inbox để render form Contact #88
  env.getEl('refresh').dispatchEvent('click');
  await new Promise(resolve => setTimeout(resolve, 20));

  const inboxEl = env.getEl('inbox');
  assert(inboxEl.children.length > 0, 'Hộp thư phải hiển thị hồ sơ Pending');
  const recordRow = inboxEl.children[0];
  const dynamicInboxForm = recordRow.children.find(c => c.tagName === 'FORM');
  assert(dynamicInboxForm, 'Hồ sơ Pending phải sinh ra biểu mẫu form phản hồi động');
  assert.strictEqual(env.documentMock.contains(dynamicInboxForm), true, 'Form động ban đầu phải gắn trong tài liệu');
  assert.strictEqual(dynamicInboxForm.isConnected, true, 'Form động ban đầu phải có isConnected = true');

  // Submit form động thành công
  dynamicInboxForm.dispatchEvent({
    type: 'submit',
    target: dynamicInboxForm,
    submitter: { value: 'reply' },
    preventDefault() {}
  });
  await new Promise(resolve => setTimeout(resolve, 30));

  // Kiểm chứng sau khi load() replaceChildren() thực hiện:
  // 1. Cụm form động cũ BẮT BUỘC ĐÃ BỊ NGẮT KẾT NỐI (detached) KHỎI TÀI LIỆU
  assert.strictEqual(recordRow.parentElement, null, 'Hàng chứa form cũ phải có parentElement = null sau inbox.replaceChildren()');
  assert.strictEqual(env.documentMock.contains(dynamicInboxForm), false, 'Form động cũ KHÔNG ĐƯỢC còn gắn trong tài liệu');
  assert.strictEqual(dynamicInboxForm.isConnected, false, 'Form động cũ phải có isConnected = false');

  // 2. Vùng phản hồi ổn định #inbox-feedback BẮT BUỘC CÒN GẮN TRONG TÀI LIỆU
  const inboxFeedback = env.getEl('inbox-feedback');
  assert(inboxFeedback, 'Phần tử #inbox-feedback phải tồn tại');
  assert.strictEqual(env.documentMock.contains(inboxFeedback), true, '#inbox-feedback phải được gắn chặt trong document');
  assert.strictEqual(inboxFeedback.isConnected, true, '#inbox-feedback phải có isConnected = true');
  assert.strictEqual(inboxFeedback.hidden, false, '#inbox-feedback phải hiển thị (hidden = false)');
  assert.strictEqual(inboxFeedback.dataset.error, 'false', 'data-error phải là false');
  assert(inboxFeedback.textContent.includes('88'), 'Thông báo thành công phải gắn đúng hồ sơ #88');
  assert(inboxFeedback.textContent.includes('phản hồi thư liên hệ'), 'Thông báo thành công phải nêu đúng thao tác');
  assert.strictEqual(env.statusEl.textContent, '', '#status toàn trang không bị ghi đè thành công cục bộ');
  console.log('[PASS] 6. Thành công từ form động tồn tại trong node gắn tại tài liệu sau inbox replace; form cũ ngắt kết nối an toàn.');

  // Test 7: Lỗi refresh sau POST success không gọi scroll/focus global và không đè local success
  console.log('\n--- TEST 7: LỖI REFRESH TRONG NỀN KHÔNG CUỘN VÀ KHÔNG ĐÈ KẾT QUẢ CỤC BỘ ---');
  env.statusEl._lastScrollOpts = undefined;
  inboxFeedback._lastScrollOpts = undefined;

  // Mô phỏng POST thành công nhưng sau đó load() bị lỗi mạng
  currentInboxItems = [{
    id: 92,
    kind: 'Withdrawal',
    state: 'Pending',
    articleId: 19,
    payload: JSON.stringify({ Subject: 'Xin rút bài', Reason: 'Trùng dữ liệu nghiên cứu' })
  }];

  let nextInboxFail = false;
  env.setWorkflowRequestHandler((path) => {
    if (path.includes('inbox/page')) {
      if (nextInboxFail) {
        return Promise.reject(new Error('Mất kết nối máy chủ khi làm mới hộp thư.'));
      }
      return Promise.resolve({ total: currentInboxItems.length, pageSize: 20, items: currentInboxItems });
    }
    if (path.includes('withdrawal/92/review')) {
      nextInboxFail = true; // Kích hoạt lỗi ở bước load() nền kế tiếp
      return Promise.resolve({ success: true, message: 'Đã duyệt yêu cầu rút bài.' });
    }
    return Promise.resolve({});
  });

  // Tải lại inbox để render Withdrawal #92
  env.getEl('refresh').dispatchEvent('click');
  await new Promise(resolve => setTimeout(resolve, 20));

  const withdrawalRow = inboxEl.children[0];
  const withdrawalForm = withdrawalRow.children.find(c => c.tagName === 'FORM');
  assert(withdrawalForm, 'Hồ sơ Withdrawal Pending phải sinh form');

  // Submit duyệt rút bài
  withdrawalForm.dispatchEvent({
    type: 'submit',
    target: withdrawalForm,
    submitter: { value: 'approve' },
    preventDefault() {}
  });
  await new Promise(resolve => setTimeout(resolve, 30));

  // Kiểm chứng:
  // 1. Phản hồi cục bộ #inbox-feedback phải giữ nguyên thành công của thao tác vừa thực hiện
  assert.strictEqual(inboxFeedback.dataset.error, 'false', '#inbox-feedback phải giữ kết quả thành công');
  assert(inboxFeedback.textContent.includes('92'), 'Phải gắn đúng hồ sơ #92');
  assert(inboxFeedback.textContent.includes('Bài #19'), 'Phải gắn đúng mã bài #19');

  // 2. #status toàn trang nhận thông báo lỗi tải nền
  assert.strictEqual(env.statusEl.dataset.error, 'true', '#status nhận đúng cờ lỗi');
  assert(env.statusEl.textContent.includes('Mất kết nối máy chủ'), '#status nhận đúng nội dung lỗi refresh nền');

  // 3. TUYỆT ĐỐI KHÔNG GỌI status.scrollIntoView khi có lỗi nền (giữ nguyên vị trí cuộn của người dùng)
  assert.strictEqual(env.statusEl._lastScrollOpts, undefined, 'status.scrollIntoView TUYỆT ĐỐI KHÔNG ĐƯỢC GỌI khi lỗi refresh nền');
  console.log('[PASS] 7. Lỗi refresh nền cập nhật #status mà không gọi scroll/focus; kết quả cục bộ không bị đè.');

  // Test 8: Lỗi trên form động đang mở vẫn giữ đúng phạm vi form đó
  console.log('\n--- TEST 8: LỖI CỦA FORM ĐỘNG ĐANG TỒN TẠI VẪN GẮN ĐÚNG FORM ---');
  currentInboxItems = [{
    id: 99,
    kind: 'Contact',
    state: 'Pending',
    payload: JSON.stringify({ Subject: 'Hỏi bản thảo', Email: 'author99@huit.edu.vn' })
  }];
  nextInboxFail = false;
  env.statusEl.textContent = '';
  env.statusEl.dataset.error = 'false';

  env.setWorkflowRequestHandler((path) => {
    if (path.includes('inbox/page')) {
      return Promise.resolve({ total: 1, pageSize: 20, items: currentInboxItems });
    }
    if (path.includes('contact/99/reply')) {
      return Promise.reject(new Error('Hồ sơ đã được một biên tập viên khác tiếp nhận.'));
    }
    return Promise.resolve({});
  });

  env.getEl('refresh').dispatchEvent('click');
  await new Promise(resolve => setTimeout(resolve, 20));

  const contactRow99 = inboxEl.children[0];
  const form99 = contactRow99.children.find(c => c.tagName === 'FORM');
  assert(form99, 'Phải có form Contact #99');

  form99.dispatchEvent({
    type: 'submit',
    target: form99,
    submitter: { value: 'reply' },
    preventDefault() {}
  });
  await new Promise(resolve => setTimeout(resolve, 30));

  const localFeedback99 = form99.querySelector('.form-feedback');
  assert(localFeedback99, 'Form động gặp lỗi phải hiển thị feedback cục bộ trên chính form');
  assert.strictEqual(localFeedback99.textContent, 'Hồ sơ đã được một biên tập viên khác tiếp nhận.', 'Lỗi gắn đúng form động');
  assert.strictEqual(localFeedback99.dataset.error, 'true', 'data-error là true trên form động');
  assert.strictEqual(env.statusEl.textContent, '', '#status đầu trang không nhận lỗi cục bộ của form');
  console.log('[PASS] 8. Lỗi trên form động đang tồn tại hiển thị đúng trên chính form, không rò rỉ ra ngoài.');

  console.log('\n=== TẤT CẢ 8/8 NHÓM KIỂM THỬ THÔNG BÁO PHẢN HỒI ĐÃ ĐẠT 100% ===');
}

runFeedbackTests().catch(err => {
  console.error('\n[FAIL] Kiểm thử thất bại:', err);
  process.exit(1);
});
