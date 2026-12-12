document.addEventListener('DOMContentLoaded', async () => {
  const articleCode = id => id ? `JST-${String(Number(id)).padStart(4, '0')}` : '';

  const status = document.getElementById('status');
  function getInboxFeedbackEl() {
    let el = document.getElementById('inbox-feedback');
    if (!el) {
      const inbox = document.getElementById('inbox');
      if (inbox) {
        el = document.createElement('div');
        el.id = 'inbox-feedback';
        el.className = 'form-feedback';
        el.setAttribute('role', 'status');
        el.setAttribute('aria-live', 'polite');
        el.hidden = true;
        inbox.before(el);
      }
    }
    return el;
  }
  function report(message, error = false, context = null) {
    let form = null;
    let isInboxContainer = false;

    if (context === 'inbox-feedback' || (context && context.id === 'inbox-feedback')) {
      isInboxContainer = true;
    } else if (context) {
      if (typeof context === 'string') {
        const found = document.getElementById(context);
        if (found && found.id === 'inbox-feedback') {
          isInboxContainer = true;
        } else {
          form = found;
        }
      } else if (context.tagName === 'FORM') {
        form = context;
      } else if (typeof context.closest === 'function') {
        form = context.closest('form') || (context.tagName ? context : null);
      } else if (typeof context.querySelector === 'function') {
        form = context;
      }
    }

    if (isInboxContainer) {
      const inboxFeedback = getInboxFeedbackEl();
      if (inboxFeedback) {
        inboxFeedback.textContent = message;
        inboxFeedback.dataset.error = String(error);
        inboxFeedback.hidden = false;
        if (typeof inboxFeedback.scrollIntoView === 'function') {
          inboxFeedback.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
        }
      }
      return;
    }

    // Nếu là form bên trong #inbox và là phản hồi thành công:
    // Chuyển sang vùng phản hồi ổn định #inbox-feedback để không bị mất khi load() replaceChildren
    if (form && !error && form.closest && form.closest('#inbox')) {
      const inboxFeedback = getInboxFeedbackEl();
      if (inboxFeedback) {
        inboxFeedback.textContent = message;
        inboxFeedback.dataset.error = 'false';
        inboxFeedback.hidden = false;
        if (typeof inboxFeedback.scrollIntoView === 'function') {
          inboxFeedback.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
        }
        return;
      }
    }

    if (form && typeof form.querySelector === 'function') {
      let feedback = form.querySelector('.form-feedback');
      if (!feedback) {
        feedback = document.createElement('div');
        feedback.className = 'form-feedback';
        feedback.setAttribute('role', 'status');
        feedback.setAttribute('aria-live', 'polite');
        const actions = form.querySelector('.workflow-actions');
        if (actions) {
          actions.after(feedback);
        } else {
          form.append(feedback);
        }
      }
      feedback.textContent = message;
      feedback.dataset.error = String(error);
      feedback.hidden = false;
      if (typeof feedback.scrollIntoView === 'function') {
        feedback.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
      }
    } else {
      if (status) {
        status.textContent = message;
        status.dataset.error = String(error);
        // Không cuộn về đầu trang hoặc cướp focus đối với lỗi toàn trang / tải nền
      }
    }
  }
  const labels = { Contact: 'Liên hệ', Withdrawal: 'Yêu cầu rút', Proof: 'Bản in thử', ReviewerDecline: 'Từ chối phản biện', ReviewQueueExhausted: 'Hàng đợi cạn kiệt', InvitationExpiry: 'Lời mời quá hạn' };
  let inboxPage = 1, loadVersion = 0, canDecide = false;
  async function api(path, options = {}) {
    const headers = new Headers(options.headers || {});
    headers.set('Authorization', 'Bearer ' + (localStorage.getItem('journal_token') || ''));
    if (options.body && !(options.body instanceof FormData)) headers.set('Content-Type', 'application/json');
    const response = await fetchWithTimeout(API_BASE + '/' + path, { ...options, headers, timeout: 40000 });
    const result = await response.json().catch(() => null);
    if (!response.ok) throw new Error(result?.message || `Không thực hiện được yêu cầu (HTTP ${response.status}).`);
    return result;
  }
  async function load() {
    const version = ++loadVersion, inbox = document.getElementById('inbox');
    const pager = [document.getElementById('inbox-prev'), document.getElementById('inbox-next')];
    pager.forEach(b => b.disabled = true); inbox.setAttribute('aria-busy', 'true');
    try {
    const query = new URLSearchParams({ page: inboxPage, pageSize: 20, kind: document.getElementById('inbox-kind').value, state: document.getElementById('inbox-state').value });
    const result = await journalWorkflow.request('inbox/page?' + query);
    if (version !== loadVersion) return;
    const pages = Math.max(1, Math.ceil(result.total / result.pageSize));
    if (inboxPage > pages) { inboxPage = pages; return await load(); }
    function getInboxSortPriority(item) {
      if (item.kind === 'ReviewQueueExhausted' && item.state === 'Exhausted') return 0;
      if (item.state === 'Pending') return 1;
      if (item.kind === 'ReviewerDecline' && item.state !== 'Resolved') return 2;
      if (item.kind === 'ReviewQueueExhausted' && item.state === 'Resolved') return 4;
      return 3;
    }
    const rows = [...result.items].sort((a, b) => {
      const prioDiff = getInboxSortPriority(a) - getInboxSortPriority(b);
      if (prioDiff !== 0) return prioDiff;
      const timeA = new Date(a.updatedUtc || 0).getTime();
      const timeB = new Date(b.updatedUtc || 0).getTime();
      return timeB - timeA;
    });
    inbox.replaceChildren();
    document.getElementById('inbox-page').textContent = `Trang ${inboxPage}/${pages} · ${result.total} hồ sơ`;
    pager[0].disabled = inboxPage <= 1; pager[1].disabled = inboxPage >= pages;
    const countEl = document.getElementById('metric-inbox-count');
    if (countEl) countEl.innerText = `${result.total} hồ sơ`;
    for (const r of rows) {
      let data;
      const row = document.createElement('div'); row.className = 'workflow-record';
      try { data = JSON.parse(r.payload); if (!data || typeof data !== 'object') throw new Error(); }
      catch { row.textContent = `Hồ sơ ${r.id}: nội dung không đọc được. Vui lòng kiểm tra hồ sơ gốc.`; inbox.append(row); continue; }
      const targetRound = data.Round || data.round || 1;
      const rawAccepted = Number.isInteger(data.AcceptedReviewersCount) ? data.AcceptedReviewersCount : (Number.isInteger(data.acceptedReviewersCount) ? data.acceptedReviewersCount : null);
      const acceptedText = rawAccepted !== null ? `${rawAccepted}/2` : 'chưa xác định';
      const articleNum = r.articleId || data.ArticleId || data.articleId;

      const title = document.createElement('strong');
      const text = document.createElement('p');

      if (r.kind === 'ReviewerDecline') {
        const codeLabel = articleNum ? articleCode(articleNum) : (data.AssignmentId ? `Phân công #${data.AssignmentId}` : 'Hồ sơ');
        title.textContent = `Từ chối phản biện · ${codeLabel} · ${data.ReviewerName || data.ReviewerEmail || ''}`;
        text.textContent = `Vòng ${targetRound} — Lý do từ chối: ${data.Reason || 'Không kèm lý do chi tiết.'} Máy chủ tự động xử lý chuyên gia dự phòng hợp lệ tiếp theo (nếu có), trường hợp không còn sẽ tạo cảnh báo cạn kiệt hàng đợi.`;
      } else if (r.kind === 'ReviewQueueExhausted') {
        const isExhausted = r.state === 'Exhausted';
        if (isExhausted) {
          row.className = 'workflow-record workflow-record-exhausted';
          row.style.borderLeft = '4px solid var(--amber)';
          row.style.backgroundColor = 'var(--amber-bg)';
          title.textContent = `Hàng đợi phản biện cạn kiệt · ${articleCode(articleNum)} · Vòng ${targetRound} · Đã nhận lời: ${acceptedText}`;
          title.style.color = 'var(--amber)';
          text.textContent = `${data.Message || 'Không còn chuyên gia dự phòng trong hàng đợi.'} ${rawAccepted !== null ? 'Hiện có ' + rawAccepted + '/2 chuyên gia đã nhận lời đánh giá.' : 'Chưa xác định số chuyên gia đã nhận lời.'} Ban biên tập cần chỉ định chuyên gia thay thế để tiếp tục quy trình phản biện.`;
        } else {
          row.className = 'workflow-record workflow-record-resolved';
          row.style.borderLeft = '4px solid var(--ink-400)';
          row.style.backgroundColor = 'var(--wf-bg)';
          row.style.opacity = '0.9';
          title.textContent = `Hàng đợi phản biện đã xử lý · ${articleCode(articleNum)} · Vòng ${targetRound}`;
          title.style.color = 'var(--ink-500)';
          text.textContent = `Đã bổ sung đủ lời mời hoặc phân công cho vòng phản biện (đạt ít nhất 2 chuyên gia đang hoạt động hoặc chờ phản hồi). Cảnh báo cạn kiệt trước đó đã được giải quyết.`;
        }
      } else {
        title.textContent = `${labels[r.kind] || r.kind} · ${articleNum ? articleCode(articleNum) : data.Email || ''} · ${recordStateText(r.state)}`;
        text.textContent = [data.Subject, data.Message, data.Reason, data.Note, data.Reply].filter(Boolean).join(' — ');
      }
      row.append(title, text);
      if (articleNum) {
        const link = document.createElement('a');
        link.href = 'article-workflow.html?id=' + articleNum;
        link.textContent = 'Xem hồ sơ bài viết →';
        row.append(link);
      }
      if (r.kind === 'ReviewQueueExhausted' && r.state === 'Exhausted' && articleNum) {
        const actionWrap = document.createElement('div');
        actionWrap.className = 'workflow-actions';
        actionWrap.style.marginTop = '8px';

        const replaceBtn = document.createElement('button');
        replaceBtn.type = 'button';
        replaceBtn.className = 'btn-outline';
        replaceBtn.classList.add('workflow-shortcut');
        replaceBtn.textContent = 'Chỉ định chuyên gia thay thế';
        replaceBtn.onclick = () => {
          const directForm = document.getElementById('review-direct');
          if (directForm) {
            directForm.hidden = false;
            const card = directForm.closest('.workbench-card');
            if (card) card.hidden = false;
            const sec = directForm.closest('.workflow-section-block');
            if (sec) sec.hidden = false;
          }
          const articleInput = document.getElementById('direct-article');
          if (articleInput) {
            articleInput.value = articleNum;
            const roundInput = document.getElementById('direct-round');
            if (roundInput) roundInput.value = targetRound;
            const reasonInput = document.getElementById('direct-reason');
            if (reasonInput) {
              reasonInput.value = `Chỉ định chuyên gia thay thế cho ${articleCode(articleNum)} (Vòng ${targetRound}) do hàng đợi cạn kiệt.`;
            }
            articleInput.scrollIntoView({ behavior: 'smooth', block: 'center' });
            articleInput.focus();
            const loadBtn = document.getElementById('direct-load');
            if (loadBtn) {
              loadBtn.click();
            }
          }
        };
        actionWrap.append(replaceBtn);
        row.append(actionWrap);
      }
      if (r.state === 'Pending' && ['Contact', 'Withdrawal'].includes(r.kind)) {
        const form = document.createElement('form'), note = document.createElement('textarea'); note.minLength = 10; note.maxLength = 2000; note.required = true; note.rows = 3; note.setAttribute('aria-label', 'Nội dung phản hồi');
        const actions = document.createElement('div'); actions.className = 'workflow-actions';
        for (const choice of r.kind === 'Contact' ? ['reply'] : ['approve', 'reject']) { const button = document.createElement('button'); button.value = choice; button.textContent = choice === 'reply' ? 'Gửi phản hồi' : choice === 'approve' ? 'Duyệt rút bài' : 'Không duyệt'; actions.append(button); }
        form.append(note, actions);
        form.onsubmit = e => {
          e.preventDefault();
          const actionText = r.kind === 'Contact' ? 'phản hồi thư liên hệ' : (e.submitter.value === 'approve' ? 'duyệt yêu cầu rút bài' : 'không duyệt yêu cầu rút bài');
          const successMsg = `Đã lưu ${actionText} cho hồ sơ #${r.id}${r.articleId ? ' (' + articleCode(r.articleId) + ')' : ''}.`;
          send(
            form,
            r.kind === 'Contact' ? `contact/${r.id}/reply` : `withdrawal/${r.id}/review`,
            r.kind === 'Contact' ? { reason: note.value.trim() } : { approve: e.submitter.value === 'approve', note: note.value.trim() },
            successMsg
          );
        };
        row.append(form);
      }
      inbox.append(row);
    }
    if (!rows.length) {
      const emptyDiv = document.createElement('div');
      emptyDiv.style.cssText = 'background:var(--white);border:1px dashed var(--line);border-radius:4px;padding:32px 20px;text-align:center;color:var(--ink-500);';
      emptyDiv.innerHTML = `
        <svg width="36" height="36" viewBox="0 0 24 24" fill="none" stroke="var(--sky-400)" stroke-width="1.8" style="margin-bottom:8px;"><rect x="2" y="4" width="20" height="16" rx="2"></rect><path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7"></path></svg>
        <div style="font-size:14px;font-weight:600;color:var(--ink-700);">Không có hồ sơ phù hợp với bộ lọc</div>
        <div style="font-size:12px;margin-top:4px;">Khi độc giả gửi liên hệ, tác giả gửi yêu cầu rút bài hoặc phản hồi duyệt bản in thử, hồ sơ sẽ tự động xuất hiện tại đây.</div>
      `;
      inbox.append(emptyDiv);
    }
    } catch (e) { if (version === loadVersion) { document.getElementById('inbox-page').textContent = 'Chưa tải được hồ sơ. Bấm Làm mới để thử lại.'; report(e.message, true); } }
    finally { if (version === loadVersion) inbox.setAttribute('aria-busy', 'false'); }
  }
  async function send(form, route, body, customSuccessMsg = null) {
    const buttons = [...form.querySelectorAll('button')]; buttons.forEach(b => b.disabled = true);
    const isInboxForm = Boolean(form && form.closest && form.closest('#inbox'));
    try {
      await journalWorkflow.request(route, { method: 'POST', body: body instanceof FormData ? body : JSON.stringify(body) });
      const msg = customSuccessMsg || 'Đã lưu trên hệ thống.';
      if (isInboxForm) {
        report(msg, false, 'inbox-feedback');
      } else {
        report(msg, false, form);
      }
      await load();
    }
    catch(e) { report(e.message, true, form); } finally { buttons.forEach(b => b.disabled = false); }
  }
  document.getElementById('refresh').onclick = () => {
    const fb = document.getElementById('inbox-feedback');
    if (fb) { fb.hidden = true; fb.textContent = ''; }
    load(); loadMetrics();
  };
  const responseForm = document.getElementById('release-author-response');
  let responseRows = [], responseArticle = null, responseLoadVersion = 0;
  const responseOriginal = document.getElementById('response-original');
  function selectResponse() {
    const row = responseRows.find(r => r.responseFileId === Number(responseOriginal.value));
    document.getElementById('response-source').value = row?.sourceReviewRound || '';
    document.getElementById('response-target').value = row ? Math.max(row.sourceReviewRound + 1, row.revisionRound) : '';
    document.getElementById('response-read-original').disabled = !row;
    document.getElementById('response-summary').textContent = row ? `Lần sửa ${row.revisionRound}; nhận xét nguồn vòng ${row.sourceReviewRound}. ` +
      (row.releasedToRounds.length ? `Đã duyệt cho vòng ${row.releasedToRounds.join(', ')}. Duyệt lại sẽ thay bản cấp cho vòng đã chọn.` : 'Chưa duyệt cho chuyên gia.') : 'Chưa có phiếu phản hồi sau phản biện.';
  }
  document.getElementById('response-article').oninput = () => {
    responseLoadVersion++; responseArticle = null; responseRows = []; responseOriginal.replaceChildren(new Option('Nạp hồ sơ trước', ''));
    responseForm.querySelector('[type=submit]').disabled = true; selectResponse();
  };
  responseOriginal.onchange = selectResponse;
  document.getElementById('response-load').onclick = async e => {
    const id = Number(document.getElementById('response-article').value), version = ++responseLoadVersion;
    if (!Number.isInteger(id) || id < 1) return report('Nhập mã bài hợp lệ.', true, responseForm);
    e.target.disabled = true;
    try {
      const rows = await journalWorkflow.request(`article/${id}/author-responses`);
      if (version !== responseLoadVersion) return;
      responseArticle = id; responseRows = rows;
      responseOriginal.replaceChildren(...rows.map(r => new Option(`Lần sửa ${r.revisionRound}: ${r.name}`, r.responseFileId)));
      responseForm.querySelector('[type=submit]').disabled = !rows.length; selectResponse();
    } catch (error) { report(error.message, true, responseForm); } finally { e.target.disabled = false; }
  };
  document.getElementById('response-read-original').onclick = async e => {
    e.target.disabled = true;
    try {
      const row = responseRows.find(r => r.responseFileId === Number(responseOriginal.value));
      if (!row || responseArticle == null) return;
      const res = await fetchWithTimeout(`${API_BASE}/baibao/${responseArticle}/manuscript?fileId=${row.responseFileId}`, { headers: { Authorization: 'Bearer ' + localStorage.getItem('journal_token') } });
      if (!res.ok) throw new Error('Không tải được phiếu phản hồi gốc.');
      const url = URL.createObjectURL(await res.blob()), link = document.createElement('a'); link.href = url; link.download = row.name; link.click(); setTimeout(() => URL.revokeObjectURL(url), 30000);
    } catch (error) { report(error.message, true, responseForm); } finally { e.target.disabled = false; }
  };
  responseForm.onsubmit = async e => {
    e.preventDefault();
    if (responseArticle !== Number(document.getElementById('response-article').value)) return report('Nạp lại hồ sơ đúng mã bài.', true, responseForm);
    const file = document.getElementById('response-pdf').files[0];
    if (!file || !file.name.toLowerCase().endsWith('.pdf') || file.size > 30 * 1024 * 1024) return report('Chọn PDF không quá 30 MB.', true, responseForm);
    const data = new FormData();
    data.append('ResponseFileId', responseOriginal.value); data.append('SourceReviewRound', document.getElementById('response-source').value);
    data.append('TargetReviewRound', document.getElementById('response-target').value); data.append('ConfirmAnonymized', document.getElementById('response-anonymous').checked); data.append('AnonymousFile', file);
    const button = responseForm.querySelector('[type=submit]'); button.disabled = true;
    try {
      await journalWorkflow.request(`article/${responseArticle}/author-responses/release`, { method: 'POST', body: data });
      report('Đã duyệt PDF phản hồi ẩn danh cho đúng vòng.', false, responseForm); document.getElementById('response-load').click();
    } catch (error) { report(error.message, true, responseForm); } finally { button.disabled = false; }
  };
  document.getElementById('inbox-prev').onclick = () => { inboxPage--; load(); };
  document.getElementById('inbox-next').onclick = () => { inboxPage++; load(); };
  for (const id of ['inbox-kind', 'inbox-state']) document.getElementById(id).onchange = () => { inboxPage = 1; load(); };
  document.getElementById('screen-exception').onchange = e => {
    const reason = document.getElementById('exception-reason'); reason.disabled = !e.target.checked; reason.required = e.target.checked;
  };
  document.getElementById('screening').onsubmit = e => {
    e.preventDefault(); const data = new FormData(); data.append('SimilarityPercent', document.getElementById('similarity').value); if (document.getElementById('single-source').value !== '') data.append('HighestSingleSourcePercent', document.getElementById('single-source').value); data.append('ExceptionApproved', document.getElementById('screen-exception').checked); data.append('ExceptionReason', document.getElementById('exception-reason').value.trim()); data.append('Approve', document.getElementById('screen-result').value); data.append('Note', document.getElementById('screen-note').value.trim()); data.append('Report', document.getElementById('report').files[0]); send(e.target, `article/${Number(document.getElementById('article').value)}/screening`, data);
  };
  document.getElementById('send-proof').onclick = () => {
    const form = document.getElementById('screening');
    const id = Number(document.getElementById('article').value); if (!Number.isInteger(id) || id < 1) return report('Nhập mã bài hợp lệ.', true, form);
    send(form, `article/${id}/proof`, undefined);
  };
  document.getElementById('upload-document').onsubmit = async e => {
    e.preventDefault(); const form = e.target, button = form.querySelector('button'), file = document.getElementById('upload-file').files[0];
    const kind = document.getElementById('upload-kind').value, id = Number(document.getElementById('upload-article').value);
    if (kind === 'published-pdf' && !file.name.toLowerCase().endsWith('.pdf')) return report('PDF thành phẩm phải là file PDF.', true, form);
    if (file.size > 30 * 1024 * 1024) return report('File vượt quá 30 MB.', true, form);
    const data = new FormData(); data.append('file', file); button.disabled = true;
    try {
      const round = Number(document.getElementById('upload-round').value);
      const url = API_BASE + '/baibao/' + id + '/upload-' + kind + (kind === 'anonymous-manuscript' ? '?soVong=' + round : '');
      const response = await fetchWithTimeout(url, { method: 'POST', body: data, headers: { Authorization: 'Bearer ' + localStorage.getItem('journal_token') }, timeout: 120000 });
      const result = await response.json(); if (!response.ok) throw new Error(result.message || 'Không tải được tài liệu.');
      report(result.message || 'Đã tải tài liệu lên hệ thống.', false, form); document.getElementById('article').value = id; form.reset();
    } catch (error) { report(error.message, true, form); } finally { button.disabled = false; }
  };
  document.getElementById('replace-reviewer').onsubmit = e => {
    e.preventDefault(); send(e.target, 'assignments/' + Number(document.getElementById('replace-assignment').value) + '/replace', {
      reviewerId: Number(document.getElementById('replace-user').value), responseDue: document.getElementById('replace-response').value,
      completionDue: document.getElementById('replace-completion').value, reason: document.getElementById('replace-reason').value.trim()
    });
  };
  document.getElementById('publication').onsubmit = async e => {
    e.preventDefault(); const id = Number(document.getElementById('issue').value), time = document.getElementById('publish-at').value;
    if (e.submitter.value === 'schedule') { if (!time) return report('Chọn thời điểm phát hành.', true, e.target); return send(e.target, `issue/${id}/schedule`, { publishAt: time + ':00+07:00' }); }
    const buttons = [...e.target.querySelectorAll('button')]; buttons.forEach(b => b.disabled = true);
    try { const response = await fetchWithTimeout(`${API_BASE}/sotapchi/${id}/publish`, { method: 'POST', headers: { Authorization: `Bearer ${localStorage.getItem('journal_token')}` } }); const result = await response.json(); if (!response.ok) throw new Error(result.message); report(result.message, false, e.target); }
    catch(error) { report(error.message, true, e.target); } finally { buttons.forEach(b => b.disabled = false); }
  };
  document.getElementById('notice').onsubmit = e => { e.preventDefault(); send(e.target, `article/${Number(document.getElementById('notice-article').value)}/publication-notice`, { kind: document.getElementById('notice-kind').value, text: document.getElementById('notice-text').value.trim() }); };
  document.getElementById('doi-management').onsubmit = async e => {
    e.preventDefault();
    const id = Number(document.getElementById('doi-article').value), action = e.submitter.value;
    const output = document.getElementById('doi-result');
    const buttons = [...e.target.querySelectorAll('button')]; buttons.forEach(b => b.disabled = true);
    const states = { Unassigned: 'Chưa cấp', Pending: 'Chờ xác thực', Failed: 'Xác thực thất bại', Verified: 'Đã xác thực' };
    try {
      const url = `${API_BASE}/editorial-articles/${id}/doi` + (action === 'verify' ? '/verify' : '');
      const response = await fetchWithTimeout(url, { method: action === 'status' ? 'GET' : 'POST', headers: { Authorization: 'Bearer ' + localStorage.getItem('journal_token'), 'Content-Type': 'application/json' }, ...(action === 'save' ? { body: JSON.stringify({ maDOI: document.getElementById('doi-code').value.trim() }) } : action === 'verify' ? { body: '{}' } : {}), timeout: 40000 });
      const result = await response.json().catch(() => ({ message: 'Máy chủ chưa xử lý được DOI. Vui lòng thử lại.' }));
      if (!response.ok) throw new Error(result.message || 'Không xử lý được DOI.');
      if (action === 'status') document.getElementById('doi-code').value = result.maDOI || '';
      output.textContent = (states[result.state] || 'Chưa xác thực') + '. ' + (result.message || '');
    } catch (error) { output.textContent = error.message; }
    finally { buttons.forEach(b => b.disabled = false); }
  };
  async function loadMetrics() {
    const keys = { 'metric-total-count': 'tongBaiBao', 'metric-reviewing-count': 'dangPhanBien', 'metric-revising-count': 'canChinhSua', 'metric-published-count': 'daXuatBan' };
    try {
      const metrics = await api('desktop-editorial/metrics');
      for (const [id, key] of Object.entries(keys)) {
        if (!Number.isInteger(metrics?.[key]) || metrics[key] < 0) throw new Error('Số liệu tòa soạn chưa hợp lệ.');
        document.getElementById(id).textContent = String(metrics[key]).padStart(2, '0');
      }
    } catch (e) { for (const id of Object.keys(keys)) document.getElementById(id).textContent = '—'; report('Chưa tải được thống kê tòa soạn. ' + e.message, true); }
  }
  for (const prefix of ['queue', 'direct']) {
    const article = document.getElementById(prefix + '-article'), summary = document.getElementById(prefix + '-summary');
    const selectors = [...document.querySelectorAll(prefix === 'queue' ? '#review-queue select' : '#review-direct select')];
    let selectionVersion = 0;
    article.oninput = () => { selectionVersion++; summary.textContent = ''; for (const select of selectors) select.replaceChildren(new Option('Nạp danh sách chuyên gia trước', '')); };
    document.getElementById(prefix + '-load').onclick = async e => {
      const form = document.getElementById(prefix === 'queue' ? 'review-queue' : 'review-direct');
      const id = Number(article.value); if (!Number.isInteger(id) || id < 1) return report('Nhập mã bài hợp lệ.', true, form);
      const version = ++selectionVersion, button = e.currentTarget; button.disabled = true;
      for (const select of selectors) select.replaceChildren(new Option('Đang nạp danh sách…', ''));
      try {
        const [record, reviewers] = await Promise.all([api('desktop-editorial/articles/' + id), api('desktop-editorial/reviewers?maBaiBao=' + id)]);
        if (version !== selectionVersion) return;
        summary.textContent = `${articleCode(id)}: ${record.tieuDe} · ${record.trangThai}. ${reviewers.length} chuyên gia cùng chuyên ngành, không thuộc nhóm tác giả. API kiểm tra lại khi gửi.`;
        for (const select of selectors) {
          select.replaceChildren(new Option('Chọn chuyên gia', ''));
          for (const reviewer of reviewers) select.add(new Option(`${reviewer.hoTen} · ${reviewer.email}`, reviewer.maNguoiDung));
        }
      } catch (error) { if (version === selectionVersion) { summary.textContent = error.message; for (const select of selectors) select.replaceChildren(new Option('Chưa tải được danh sách', '')); } }
      finally { button.disabled = false; }
    };
    document.getElementById(prefix === 'queue' ? 'review-queue' : 'review-direct').onsubmit = async e => {
      e.preventDefault(); const form = e.target, selected = selectors.map(select => Number(select.value));
      if (selected.some(id => !Number.isInteger(id) || id < 1) || new Set(selected).size !== selected.length) return report('Chọn các chuyên gia khác nhau.', true, form);
      const response = document.getElementById(prefix + '-response').value, completion = document.getElementById(prefix + '-completion').value;
      const minimum = new Date(response + 'T00:00:00Z'); minimum.setUTCDate(minimum.getUTCDate() + 3);
      if (!response || !completion || new Date(completion + 'T00:00:00Z') < minimum) return report('Hạn hoàn thành phải sau hạn nhận lời ít nhất 3 ngày.', true, form);
      const payload = { maBaiBao: Number(article.value), soVong: Number(document.getElementById(prefix + '-round').value), hanPhanHoi: response, hanHoanThanh: completion };
      if (prefix === 'queue') payload.danhSachPhanBien = selected.map((maNguoiDung, index) => ({ maNguoiDung, thuTuUuTien: index + 1 }));
      else { payload.maNguoiDungReviewer = selected[0]; payload.lyDoChiDinh = document.getElementById('direct-reason').value.trim(); }
      const buttons = [...form.querySelectorAll('button')]; buttons.forEach(b => b.disabled = true);
      try {
        const result = await api('phanbien/' + (prefix === 'queue' ? 'assign-priority-queue' : 'assign-direct-reviewer'), { method: 'POST', body: JSON.stringify(payload) });
        report(result?.message || 'Đã lưu phân công chuyên gia phản biện trên hệ thống.', false, form); await Promise.all([load(), loadMetrics()]);
      } catch (error) { report(error.message, true, form); }
      finally { buttons.forEach(b => b.disabled = false); }
    };
  }
  try {
    const user = await apiGetProfile();
    const isEditorial = user && (typeof hasEditorialRole === 'function' ? hasEditorialRole(user) : (user.vaiTros && user.vaiTros.some(r => {
      const norm = String(r).trim().toLowerCase();
      return norm === 'ban biên tập' || norm === 'ban bien tap';
    })));
    if (!isEditorial) {
      document.getElementById('staff-work').hidden = true;
      document.getElementById('final-work').hidden = true;
      const target = typeof getDefaultConsolePath === 'function' ? getDefaultConsolePath(user) : 'profile.html';
      const destination = (target && target !== 'editorial-workflow.html') ? target : 'profile.html';
      report('Quản trị hệ thống và Tổng biên tập thao tác trên WinForms. Bàn làm việc Web dành riêng cho Ban biên tập.', true);
      window.location.replace(destination);
      return;
    }
    document.getElementById('staff-work').hidden = false;
    canDecide = false;
    document.getElementById('final-work').hidden = true;
    const titleEl = document.getElementById('editor-heading-title');
    if (titleEl && user.hoTen) {
      titleEl.innerText = user.hoTen;
    }
    const affilEl = document.getElementById('author-sub-affil');
    if (affilEl) affilEl.innerText = user.donVi || 'Trường Đại học Công Thương TP.HCM';
    const orcidEl = document.getElementById('author-sub-orcid');
    if (orcidEl) orcidEl.innerText = user.maORCID || '—';

    const initEl = document.getElementById('workbench-header-avatar-initial');
    const imgEl = document.getElementById('workbench-header-avatar-img');
    const firstLetter = (user.hoTen || user.email || 'C').trim().charAt(0).toUpperCase();
    if (initEl) initEl.textContent = firstLetter;
    if (user.anhDaiDien && imgEl && typeof getAvatarUrl === 'function') {
      imgEl.src = getAvatarUrl(user.anhDaiDien);
      imgEl.style.display = 'block';
      if (initEl) initEl.style.display = 'none';
    }

    await Promise.all([loadMetrics(), load()]);
  } catch(e) { report(e.message, true); }
});

// Workflow record states come from the API in English; show them in Vietnamese.
function recordStateText(state) {
  const text = { Pending: 'Chờ xử lý', Queued: 'Đang chờ gửi', Sent: 'Đã gửi', Succeeded: 'Đã gửi', Failed: 'Gửi lỗi',
    Completed: 'Đã xử lý', Resolved: 'Đã xử lý', Approved: 'Đã duyệt', Rejected: 'Không duyệt', Returned: 'Đã trả lại',
    Cancelled: 'Đã hủy', Active: 'Đang hiệu lực', Superseded: 'Đã thay thế', Exhausted: 'Hết dự phòng', Draft: 'Bản nháp' };
  return text[state] || state || '';
}
