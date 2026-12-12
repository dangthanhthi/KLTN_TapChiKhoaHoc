document.addEventListener('DOMContentLoaded', async () => {
  const id = Number(new URLSearchParams(location.search).get('id')), status = document.getElementById('status');
  let proof, displayedProof, pdfUrl, articleTitle, articleCode, articleInfo, busy = false;
  const names = { Submission: 'Nộp hồ sơ', Proof: 'Bản in thử', Withdrawal: 'Yêu cầu rút bài', PublicationNotice: 'Thông báo xuất bản' };
  const states = { Pending: 'Chờ xử lý', Submitted: 'Đã nộp', Approved: 'Đã duyệt', Rejected: 'Không duyệt', ChangesRequested: 'Yêu cầu chỉnh sửa', Superseded: 'Đã thay bằng bản mới' };
  function report(text, error = false) {
    status.textContent = text; status.dataset.error = String(error);
    // The message sits above the form; bring it into view (clear of the sticky menu) when the user is lower down.
    if (text) status.scrollIntoView({ block: 'center', behavior: 'smooth' });
  }
  function vietnamTime(value, unspecifiedOffset = 'Z') {
    if (!value) return 'Chưa cập nhật';
    const raw = String(value);
    const date = new Date(/(?:Z|[+-]\d{2}:\d{2})$/i.test(raw) ? raw : `${raw}${unspecifiedOffset}`);
    if (Number.isNaN(date.getTime())) return 'Chưa cập nhật';
    const p = Object.fromEntries(new Intl.DateTimeFormat('vi-VN', { timeZone: 'Asia/Ho_Chi_Minh', day: '2-digit', month: '2-digit', year: 'numeric',
      hour: '2-digit', minute: '2-digit', hour12: false }).formatToParts(date).map(x => [x.type, x.value]));
    return `${p.day}/${p.month}/${p.year} ${p.hour}:${p.minute}`;
  }
  async function load() {
    if (!Number.isInteger(id) || id < 1) throw new Error('Mã bản thảo không hợp lệ.');
    const data = await journalWorkflow.request(`article/${id}`);
    if (!articleTitle) {
      const response = await fetchWithTimeout(`${API_BASE}/baibao/${id}`, {
        headers: { Authorization: `Bearer ${localStorage.getItem('journal_token') || ''}` }
      });
      if (!response.ok) throw new Error(`Không tải được thông tin bản thảo (HTTP ${response.status}).`);
      const article = await response.json();
      articleInfo = article;
      articleTitle = article.tieuDe || article.TieuDe;
      articleCode = article.maDinhDanh || article.MaDinhDanh;
    }
    const code = formatJournalArticleCode(id, articleCode || data.maDinhDanh || data.MaDinhDanh || '');
    document.getElementById('summary').textContent = [code, articleTitle, data.trangThai, data.readOnly ? 'Chỉ xem hồ sơ này.' : ''].filter(Boolean).join(' · ');
    const info = articleInfo || {};
    document.getElementById('proof-article-code-display').textContent = `Mã bài: ${code}`;
    document.getElementById('proof-article-title-display').textContent = articleTitle || 'Bản thảo';
    const authors = [info.tacGiaChinh, ...(info.dongTacGias || []).map(author => author.hoTen)].filter(Boolean);
    document.getElementById('proof-author-line-display').textContent = [...new Set(authors)].join(', ');
    document.getElementById('proof-issue-val').textContent = info.tenSoTapChi || 'Chưa xếp số';
    document.getElementById('proof-pages-val').textContent = info.trangBatDau && info.trangKetThuc
      ? `${info.trangBatDau} – ${info.trangKetThuc}` : 'Chưa phân trang';
    document.getElementById('proof-doi-val').textContent = info.maDOI || 'Chưa cấp DOI';
    const records = data.records || [];
    const nextProof = records.find(r => r.kind === 'Proof' && r.state === 'Pending');
    const nextDisplayedProof = nextProof || records.find(r => r.kind === 'Proof');
    if (displayedProof?.id !== nextDisplayedProof?.id) {
      if (pdfUrl) URL.revokeObjectURL(pdfUrl);
      pdfUrl = undefined;
      const frame = document.getElementById('proof-pdf');
      frame.removeAttribute('src'); frame.hidden = true;
    }
    proof = nextProof;
    displayedProof = nextDisplayedProof;
    document.querySelector('main h1').textContent = displayedProof ? 'Xác nhận bản in thử' : 'Theo dõi bản thảo';
    document.getElementById('summary').style.display = displayedProof ? 'none' : 'block';
    document.getElementById('proof').hidden = !displayedProof;
    document.getElementById('proof-form').hidden = data.readOnly || !proof;
    const proofDetails = document.getElementById('proof-details');
    proofDetails.replaceChildren();
    document.getElementById('proof-deadline-val').textContent = displayedProof?.data?.Deadline ? vietnamTime(displayedProof.data.Deadline, '+07:00') : 'Theo thông báo tòa soạn';
    if (displayedProof) {
      for (const text of [
        `Trạng thái: ${states[displayedProof.state] || displayedProof.state}.`,
        displayedProof.data?.Instructions || ''
      ].filter(Boolean)) {
        const line = document.createElement('p'); line.textContent = text; proofDetails.append(line);
      }
    }
    const files = document.getElementById('files'); files.replaceChildren();
    for (const file of data.files || []) {
      const row = document.createElement('div'); row.className = 'workflow-record';
      const button = document.createElement('button'); button.type = 'button'; button.textContent = 'Tải file';
      button.onclick = async () => { button.disabled = true; try { await journalWorkflow.download(`files/${file.id}`, file.name); } catch(e) { report(e.message, true); } finally { button.disabled = false; } };
      const name = document.createElement('p'); name.textContent = `${file.name} · ${Math.ceil(file.size / 1024)} KB`; row.append(name, button); files.append(row);
    }
    if (!files.children.length) files.textContent = 'Chưa có tài liệu bổ sung. Xem bản thảo và các bản chỉnh sửa trong hồ sơ bài tại mục Bản thảo của tôi.';
    const history = document.getElementById('records'); history.replaceChildren();
    for (const r of records) {
      const row = document.createElement('div'); row.className = 'workflow-record';
      const title = document.createElement('strong'); title.textContent = `${names[r.kind] || r.kind} · ${states[r.state] || r.state}`;
      const note = document.createElement('p'); note.textContent = [vietnamTime(r.updatedUtc), r.data?.Reason, r.data?.Note, r.data?.Text].filter(Boolean).join(' — ');
      row.append(title, note); history.append(row);
    }
  }
  async function action(form, route, payload) {
    if (busy) return;
    busy = true;
    const controls = [...form.querySelectorAll('button, input, select, textarea')];
    const disabledBefore = controls.map(control => control.disabled);
    controls.forEach(control => control.disabled = true);
    form.setAttribute('aria-busy', 'true');
    let committed = false;
    try {
      await journalWorkflow.request(route, { method: 'POST', body: JSON.stringify(payload) }); committed = true;
      await load(); report('Đã lưu phản hồi trên hệ thống.');
    } catch(e) {
      // Another tab or an editor may have replaced/processed this proof. Refresh without retrying the write.
      let refreshed = false;
      try { await load(); refreshed = true; } catch {}
      if (!refreshed) {
        document.getElementById('proof').hidden = true;
      }
      report(committed
        ? (refreshed ? 'Đã lưu phản hồi trên hệ thống.' : 'Phản hồi đã được lưu, nhưng chưa tải lại được hồ sơ. Vui lòng tải lại trang.')
        : e.message, !committed || !refreshed);
    } finally {
      busy = false; controls.forEach((control, index) => control.disabled = disabledBefore[index]);
      form.removeAttribute('aria-busy');
    }
  }
  document.getElementById('proof-form').onsubmit = e => {
    e.preventDefault(); const choice = document.querySelector('input[name="proof_decision"]:checked')?.value, approve = choice === 'approve', note = document.getElementById('proof-note').value.trim();
    if (!choice) { report('Vui lòng chọn Đồng ý bản in thử hoặc Yêu cầu chỉnh sửa.', true); return; }
    if (!approve && !note) { report('Vui lòng nêu lỗi cần sửa.', true); return; }
    if (approve && !window.confirm('Xác nhận đồng ý bản in thử? Sau khi đồng ý, tòa soạn sẽ dùng bản này để hoàn tất chế bản và không nhận thêm yêu cầu sửa cho bản này.')) return;
    if (proof) action(e.target, `proof/${proof.id}/review`, { approve, note });
  };
  document.querySelectorAll('input[name="proof_decision"]').forEach(input => input.addEventListener('change', () => {
    const needsNote = document.getElementById('proof-decision-correct').checked;
    document.getElementById('proof-note').required = needsNote;
    document.getElementById('btn-submit-proof').textContent = needsNote ? 'Gửi yêu cầu chỉnh sửa' : 'Đồng ý bản in thử';
  }));
  document.getElementById('read-proof').onclick = async e => {
    if (!displayedProof) return;
    const proofId = displayedProof.id;
    e.target.disabled = true;
    try {
      const blob = await journalWorkflow.blob(`proof/${proofId}/pdf`);
      if (displayedProof?.id !== proofId) return;
      if (pdfUrl) URL.revokeObjectURL(pdfUrl);
      pdfUrl = URL.createObjectURL(blob); const frame = document.getElementById('proof-pdf'); frame.src = pdfUrl; frame.hidden = false;
    }
    catch(e) { report(e.message, true); } finally { document.getElementById('read-proof').disabled = false; }
  };
  window.addEventListener('pagehide', () => { if (pdfUrl) URL.revokeObjectURL(pdfUrl); });
  try { await load(); } catch(e) { report(e.message, true); }
});
