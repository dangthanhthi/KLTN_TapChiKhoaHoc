/* Reviewer workspace: strict online adapter, safe DOM rendering. */
(() => {
  'use strict';
  const C = window.ReviewerCore;
  const $ = id => document.getElementById(id);
  const state = { user:null, token:null, mode:null, items:[], selected:null, page:1, view:'active', busy:false, selectionVersion:0, drafts:new Map(), draftVersion:0, respondingId:null, respondingAssignment:null };
  const PAGE_SIZE = 8;
  let toastTimer;
  let draftTimer;
  let refreshQueued = false;
  let searchTimer;
  const listQuery = () => new URLSearchParams({page:state.page,pageSize:PAGE_SIZE,view:state.view,search:$('search').value,status:$('status-filter').value,sort:$('sort').value}).toString();
  let draftSaveQueue = Promise.resolve();
  function read(store,key,fallback=null) { try { return JSON.parse(store.getItem(key)) ?? fallback; } catch { return fallback; } }
  function token() { try { return localStorage.getItem('journal_token'); } catch { return null; } }
  function el(tag,text,cls) { const n=document.createElement(tag); if(text != null)n.textContent=String(text); if(cls)n.className=cls; return n; }
  function button(text,fn,cls) { const b=el('button',text,cls); b.type='button'; b.addEventListener('click',fn); return b; }
  function toast(message) { $('notice').textContent=message; $('notice').hidden=false; clearTimeout(toastTimer); toastTimer=setTimeout(()=>$('notice').hidden=true,6500); }
  function date(value) { const t=C.parseDate(value); return Number.isFinite(t)?new Intl.DateTimeFormat('vi-VN',{day:'2-digit',month:'2-digit',year:'numeric',timeZone:'Asia/Ho_Chi_Minh'}).format(t):'Chưa xác định'; }
  function scope() { return `${state.mode}:${state.user.maNguoiDung ?? state.user.id ?? state.user.email}`; }
  function formatArticleCode(a) {
    if (!a) return '';
    const num = a.maBaiBao ?? a.id;
    return formatJournalArticleCode(num, a.maDinhDanh || '');
  }
  function key(kind,a) { return `huit-reviewer:${scope()}:${kind}${a?`:${a.maPhanCong}:${a.soVong}`:''}`; }
  function assertSession() { if (!state.user || token() !== state.token) { const e=new Error('Phiên làm việc đã thay đổi. Vui lòng đăng nhập lại.'); e.status=401; throw e; } }
  function base() {
    const custom=localStorage.getItem('huit_api_url');
    const isLocalStatic=['localhost','127.0.0.1'].includes(location.hostname) && ['8088','5500','5501'].includes(location.port);
    const raw=custom || (isLocalStatic?'http://localhost:5000/api':'/api');
    const u=new URL(raw,location.href);
    if(!['http:','https:'].includes(u.protocol)) throw new Error('Địa chỉ dịch vụ không hợp lệ.');
    if(location.protocol==='https:' && u.protocol==='http:') throw new Error('Dịch vụ chưa có kết nối HTTPS phù hợp. Vui lòng liên hệ tòa soạn.');
    return u.href.replace(/\/$/,'');
  }
  async function request(path,{method='GET',body,blob=false}={}) {
    assertSession();
    const controller=new AbortController(); const timer=setTimeout(()=>controller.abort(),15000);
    try {
      const res=await fetch(`${base()}${path}`,{method,headers:{Authorization:`Bearer ${state.token}`,...(body?{'Content-Type':'application/json'}:{})},body:body?JSON.stringify(body):undefined,signal:controller.signal,cache:'no-store',redirect:'error'});
      assertSession();
      if(!res.ok) {
        const data=await res.json().catch(()=>null);
        const serverMsg = data?.message;
        const fallbackMsg = res.status===401?'Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.':
          res.status===403?'Bạn không có quyền thực hiện thao tác này.':
          res.status===404||res.status===405?'Chức năng này chưa được tòa soạn cung cấp hoặc hồ sơ không còn khả dụng.':
          `Không thể xử lý yêu cầu (${res.status}).`;
        const e=new Error(serverMsg || fallbackMsg);
        e.status=res.status; e.data=data; throw e;
      }
      if(blob) {
        const type=(res.headers.get('content-type')||'').split(';')[0];
        if(!['application/pdf','application/vnd.openxmlformats-officedocument.wordprocessingml.document','application/msword','application/octet-stream'].includes(type)) throw new Error('Phản hồi không phải file bản thảo hợp lệ.');
        return {blob:await res.blob(),type};
      }
      if(res.status===204 || res.status===205)return null;
      return await res.json();
    } catch(e) {
      if(e.name==='AbortError') throw new Error('Kết nối quá thời gian chờ. Dữ liệu chưa được xác nhận; hãy làm mới trước khi gửi lại.');
      if(e instanceof TypeError) throw new Error('Không kết nối được tòa soạn. Hãy thử lại; dữ liệu không được chuyển sang chế độ mô phỏng.');
      throw e;
    } finally { clearTimeout(timer); }
  }
  function deny(message,login=false) {
    state.selectionVersion++; state.items=[]; state.selected=null;
    $('workspace').hidden=true; $('access-state').hidden=false;
    if($('evaluation-dialog').open)$('evaluation-dialog').close();
    $('access-state').replaceChildren(el('h2',login?'Cần đăng nhập':'Chưa thể mở Công việc phản biện'),el('p',message));
    const link=el('a',login?'Đăng nhập để tiếp tục':'Về hồ sơ cá nhân'); link.href=login?'login.html?next=reviewer.html':'profile.html';
    $('access-state').append(link,button('Thử lại',()=>location.reload()));
  }
  function fail(e) { if(e.status===401) deny(e.message,true); else toast(e.message); }
  async function boot() {
    state.token=token();
    if(!state.token) { deny('Sử dụng tài khoản có vai trò phản biện để truy cập.',true); return; }
    state.mode='online';
    state.user=read(localStorage,'journal_user',{});
    try {
      state.user=await request('/auth/profile');
      if(!C.hasRole(state.user)) { deny('Tài khoản của bạn chưa có vai trò người phản biện. Liên hệ Ban biên tập để được phân quyền.'); return; }
      if(!(state.user.maNguoiDung ?? state.user.id ?? state.user.email)) throw new Error('Thiếu định danh tài khoản. Vui lòng đăng nhập lại.');
      $('access-state').hidden=true; $('workspace').hidden=false;
      await refresh();
    } catch(e) { deny(e.message,e.status===401); }
  }
  async function refresh() {
    if(state.busy){refreshQueued=true;return;} state.busy=true; $('refresh').disabled=true; $('assignment-list').setAttribute('aria-busy','true');
    $('list-status').textContent='Đang tải công việc…';
    try {
      assertSession();
      const query=listQuery();
      let result=null;
      try {
        result=await request('/phanbien/my-assignments/page?'+query);
      } catch(err) {
        if([404,405].includes(err.status)) {
          const allItems=await request('/phanbien/my-assignments');
          if(Array.isArray(allItems)) {
            state._allItems=allItems;
            try {
              const drafts=await request('/phanbien/my-evaluation-drafts');
              state.drafts=new Map((Array.isArray(drafts)?drafts:[]).map(d=>[d.maPhanCong,{savedAt:d.ngayCapNhatUtc}]));
            } catch(e) { if(![404,405].includes(e.status))throw e; state.drafts=new Map(); }
            const draftIds=allItems.filter(a=>(state.drafts.has(a.maPhanCong)||!!read(sessionStorage,key('draft',a)))&&!C.inactive(a)).map(a=>a.maPhanCong);
            const filtered=C.filter(allItems,{view:state.view,search:$('search').value,status:$('status-filter').value,sort:$('sort').value,draftIds:draftIds});
            const pages=Math.max(1,Math.ceil(filtered.length/PAGE_SIZE));
            const safePage=Math.min(state.page,pages);
            const pagedItems=filtered.slice((safePage-1)*PAGE_SIZE,safePage*PAGE_SIZE);
            result={
              items:pagedItems,
              total:filtered.length,
              page:safePage,
              pageSize:PAGE_SIZE,
              summary:{
                active:allItems.filter(a=>!C.inactive(a)).length,
                due:allItems.filter(a=>C.deadline(a)==='due').length,
                overdue:allItems.filter(a=>C.deadline(a)==='overdue').length,
                done:allItems.filter(C.completed).length
              }
            };
          } else { throw err; }
        } else { throw err; }
      }
      if(query!==listQuery()){refreshQueued=true;return;}
      const items=result?.items;
      if(!Array.isArray(items) || items.some(a=>!Number.isInteger(a.maPhanCong)||a.maPhanCong<1)) throw new Error('Danh sách phân công không đúng định dạng. Vui lòng liên hệ tòa soạn.');
      if(!Number.isInteger(result.total)||result.total<0||!Number.isInteger(result.page)||result.page<1||items.length>PAGE_SIZE||!result.summary||
        ['active','due','overdue','done'].some(k=>!Number.isInteger(result.summary[k])||result.summary[k]<0))throw new Error('Thông tin phân trang không hợp lệ.');
      state.page=result.page;state.total=result.total;state.summary=result.summary;
      state.items=items;
      if(!state._allItems) {
        try {
          const drafts=await request('/phanbien/my-evaluation-drafts');
          state.drafts=new Map((Array.isArray(drafts)?drafts:[]).map(d=>[d.maPhanCong,{savedAt:d.ngayCapNhatUtc}]));
        } catch(e) { if(![404,405].includes(e.status))throw e; state.drafts=new Map(); }
      }
      // A filter typed while drafts were loading must not display a stale page.
      if(query!==listQuery()){refreshQueued=true;return;}
      render();
      const params = new URLSearchParams(window.location.search);
      const urlAssignmentId = parseInt(params.get('assignmentId') || params.get('id'), 10);
      if (urlAssignmentId && !state.deepLinkHandled) {
        state.deepLinkHandled=true;
        let urlItem = items.find(a => a.maPhanCong === urlAssignmentId);
        if(!urlItem) {
          try {
            urlItem=await request('/phanbien/assignments/'+urlAssignmentId);
          } catch(e) {
            if([404,405].includes(e.status) && state._allItems) {
              urlItem = state._allItems.find(a => a.maPhanCong === urlAssignmentId);
            }
            if(!urlItem) {
              clearDetail();
              const msg = e.message || (e.status === 403
                ? 'Bạn không có quyền truy cập hồ sơ phân công này (thuộc tài khoản chuyên gia khác).'
                : 'Lời mời không còn khả dụng hoặc không thuộc tài khoản này.');
              toast(msg);
              showDeepLinkNotice(msg);
            }
          }
        }
        if (urlItem) {
          await select(urlItem, false);
          return;
        }
      }
      if(state.selected) {
        let found=items.find(a=>a.maPhanCong===state.selected.maPhanCong);
        if(!found) {
          try {
            found=await request('/phanbien/assignments/'+state.selected.maPhanCong);
          } catch(e) {
            if([404,405].includes(e.status) && state._allItems) {
              found = state._allItems.find(a => a.maPhanCong === state.selected.maPhanCong);
            }
          }
        }
        if(found)await select(found,false);else clearDetail();
      }
    } catch(e) {
      state.items=[];state.total=0;state.summary=null; render(); clearDetail(); $('list-status').textContent=e.message; $('list-status').classList.add('error'); fail(e);
    } finally { state.busy=false; $('refresh').disabled=false; $('assignment-list').setAttribute('aria-busy','false'); if(refreshQueued){refreshQueued=false;refresh();} }
  }
  function draft(a) {
    if (state.drafts.has(a.maPhanCong)) return true;
    const local = read(sessionStorage, key('draft', a));
    return C.hasDraftContent(local);
  }
  function render() {
    $('count-active').textContent=state.summary?.active??'—';
    $('count-due').textContent=state.summary?.due??'—';
    $('count-overdue').textContent=state.summary?.overdue??'—';
    $('count-done').textContent=state.summary?.done??'—';
    const filtered=state.items;
    const pages=Math.max(1,Math.ceil((state.total||0)/PAGE_SIZE)); state.page=Math.min(state.page,pages);
    $('list-status').classList.remove('error'); $('list-status').textContent=`${state.total||0} công việc`;
    $('page-number').textContent=`${state.page} / ${pages}`; $('prev-page').disabled=state.page===1; $('next-page').disabled=state.page===pages;
    const list=$('assignment-list'); list.replaceChildren();
    if(!filtered.length) { const empty=el('div',null,'empty-state'); empty.append(el('h3',state.items.length?'Không có kết quả phù hợp':'Chưa có công việc'),el('p',state.items.length?'Thử đổi bộ lọc hoặc từ khóa.':'Các bài được tòa soạn phân công sẽ xuất hiện tại đây.')); list.append(empty); }
    for(const a of filtered) {
      const article=el('article',null,'assignment'+(a.maPhanCong===state.selected?.maPhanCong?' is-selected':''));
      const top=el('div',null,'assignment-top'); top.append(el('span',`${formatArticleCode(a)} · VÒNG ${a.soVong}`),el('span',C.completed(a)?'Đã đánh giá':a.trangThai,C.completed(a)?'done':''));
      const h=el('h3'); const open=button(a.tieuDeBaiBao,()=>select(a,true)); open.setAttribute('aria-label',`Xem chi tiết bài báo: ${a.tieuDeBaiBao}`); h.append(open);
      const deadlineText=C.completed(a)?`Kiến nghị: ${a.kienNghi || 'Chưa có thông tin'}`:`${a.trangThai==='Chờ phản hồi'?'Hạn phản hồi':'Hạn hoàn thành'}: ${date(a.trangThai==='Chờ phản hồi'?(a.hanPhanHoi||a.hanHoanThanh):a.hanHoanThanh)}`;
      article.append(top,h,el('p',a.chuyenNganh,'meta'),el('p',deadlineText+(C.deadline(a)==='overdue'?' · Quá hạn':''),'deadline '+(C.deadline(a)==='overdue'?'overdue':'')));
      if(draft(a)&&!C.inactive(a))article.append(el('span','Có bản nháp đã lưu','draft-tag'));
      list.append(article);
    }
  }
  function clearDetail() { state.selectionVersion++; state.selected=null; $('detail').replaceChildren(el('p','HỒ SƠ PHẢN BIỆN','eyebrow'),el('h2','Chọn một công việc'),el('p','Mở một bài trong danh sách để xem thông tin.','muted')); }
  function showDeepLinkNotice(msg) {
    state.selectionVersion++; state.selected=null;
    const panel = $('detail');
    if (!panel) return;
    panel.replaceChildren(
      el('p', 'THÔNG BÁO LIÊN KẾT HỒ SƠ', 'eyebrow'),
      el('h2', 'Không thể mở phân công được chỉ định'),
      el('div', msg, 'deadline-callout overdue'),
      el('p', 'Vui lòng chọn một công việc hợp lệ trong danh sách phân công của bạn bên cạnh.', 'muted')
    );
  }
  function row(dl,label,value) { const r=el('div'); r.append(el('dt',label),el('dd',value??'Chưa có')); dl.append(r); }
  function formatFileSize(bytes) {
    if(!bytes || bytes <= 0) return '';
    if(bytes < 1024) return bytes + ' B';
    if(bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB';
    return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
  }
  let activeBlobUrl = null;
  let isSplitView = false;
  function restoreEvaluationForm() {
    const form = $('evaluation-form');
    const evalDialog = $('evaluation-dialog');
    if (form && evalDialog && form.parentElement !== evalDialog) {
      evalDialog.append(form);
    }
    const slot = $('manuscript-split-form-slot');
    if (slot) {
      slot.replaceChildren();
      slot.hidden = true;
    }
    $('manuscript-dialog')?.classList.remove('is-split');
    isSplitView = false;
  }
  function closeManuscriptReader() {
    restoreEvaluationForm();
    $('manuscript-dialog')?.close();
    const frame = $('manuscript-frame');
    if(frame) frame.src = 'about:blank';
    if(activeBlobUrl) {
      URL.revokeObjectURL(activeBlobUrl);
      activeBlobUrl = null;
    }
  }
  async function loadDraftIntoForm(a) {
    $('evaluation-title').textContent = a.tieuDeBaiBao;
    $('draft-status').textContent = 'Đang tải bản nháp từ hệ thống…';
    $('confirm-review').checked = false;
    setEvaluationLoading(true);
    updateTotal();
    await draftSaveQueue.catch(() => {});
    let saved = null;
    try {
      saved = await request(`/phanbien/assignments/${a.maPhanCong}/evaluation-draft`);
    } catch(e) {
      if (![404, 405].includes(e.status)) {
        $('draft-status').textContent = `Không tải được bản nháp từ hệ thống: ${e.message}`;
        setEvaluationLoading(false);
        return;
      }
    }
    if (state.selected?.maPhanCong !== a.maPhanCong) return;
    let localOnly = false;
    if (!saved || !C.hasDraftContent(saved)) {
      saved = read(sessionStorage, key('draft', a));
      localOnly = !!saved && C.hasDraftContent(saved);
      if (!localOnly) saved = null;
    }
    if (saved && C.hasDraftContent(saved)) {
      const decoded = C.unpackReview(saved.nhanXetChoTacGia || '');
      for (const [k, v] of Object.entries({...saved, ...decoded})) {
        const input = $('evaluation-form').elements.namedItem(k);
        if (!input || v == null) continue;
        if (C.scoreKeys.includes(k)) {
          const num = Number(v);
          if (isNaN(num) || num < 0 || num > 10) input.value = '0';
          else input.value = String(Math.round(num * 10) / 10);
        } else {
          input.value = v;
        }
      }
    } else {
      if (state.drafts.has(a.maPhanCong)) {
        state.drafts.delete(a.maPhanCong);
        render();
      }
      try { sessionStorage.removeItem(key('draft', a)); } catch {}
    }
    $('draft-status').textContent = (saved && C.hasDraftContent(saved))
      ? (localOnly ? 'Đã tải bản nháp chỉ lưu trong tab này. Phiếu chưa được gửi.' : 'Đã tải bản nháp đã lưu trên hệ thống. Phiếu chưa được gửi.')
      : 'Bản nháp chưa được gửi.';
    setEvaluationLoading(false);
    updateTotal();
  }
  async function setSplitView(enable, a) {
    isSplitView = enable;
    const dialog = $('manuscript-dialog');
    const slot = $('manuscript-split-form-slot');
    const toggleBtn = $('modal-toggle-split');
    if (enable && C.canEvaluate(a)) {
      dialog.classList.add('is-split');
      slot.hidden = false;
      const form = $('evaluation-form');
      slot.append(form);
      if (toggleBtn) {
        toggleBtn.textContent = 'Toàn màn hình';
        toggleBtn.classList.add('primary');
        toggleBtn.classList.remove('quiet');
      }
      await loadDraftIntoForm(a);
    } else {
      restoreEvaluationForm();
      if (toggleBtn) {
        toggleBtn.textContent = 'Đánh giá song song';
        toggleBtn.classList.remove('primary');
        toggleBtn.classList.add('quiet');
      }
    }
  }
  async function openManuscriptReader(a, startInSplit = false) {
    const dialog = $('manuscript-dialog');
    if(!dialog) return;
    state.selected = a;
    $('manuscript-dialog-title-text').textContent = a.tieuDeBaiBao;
    $('manuscript-dialog-eyebrow').textContent = `BẢN THẢO ẨN DANH · VÒNG ${a.soVong} · ${formatArticleCode(a)}`;
    $('manuscript-loading').hidden = false;
    $('manuscript-frame').hidden = true;
    $('manuscript-fallback').hidden = true;

    $('modal-download-manuscript').onclick = (e) => downloadManuscript(a, e.currentTarget);
    const toggleBtn = $('modal-toggle-split');
    if (C.canEvaluate(a)) {
      toggleBtn.hidden = false;
      toggleBtn.onclick = () => setSplitView(!isSplitView, a);
    } else {
      toggleBtn.hidden = true;
    }

    dialog.showModal();

    if (startInSplit && C.canEvaluate(a)) {
      await setSplitView(true, a);
    } else {
      await setSplitView(false, a);
    }

    try {
      const result = await request(`/phanbien/assignments/${a.maPhanCong}/manuscript?inline=true`, { blob: true });
      if(activeBlobUrl) {
        URL.revokeObjectURL(activeBlobUrl);
        activeBlobUrl = null;
      }
      activeBlobUrl = URL.createObjectURL(result.blob);
      const frame = $('manuscript-frame');
      frame.src = activeBlobUrl;
      $('manuscript-loading').hidden = true;
      frame.hidden = false;

      const fallbackLink = $('manuscript-fallback-link');
      fallbackLink.href = activeBlobUrl;
      const ext = result.type === 'application/pdf' ? 'pdf' : result.type.includes('word') ? 'docx' : 'bin';
      fallbackLink.download = `Ban-thao-an-danh-${a.maPhanCong}-vong-${a.soVong}.${ext}`;
    } catch(e) {
      $('manuscript-loading').hidden = true;
      $('manuscript-fallback').hidden = false;
      toast('Không thể tải bản thảo trực tuyến: ' + e.message);
    }
  }
  async function select(a,focus) {
    const version=++state.selectionVersion; state.selected=a; render();
    const panel=$('detail'); panel.replaceChildren(el('p',`${formatArticleCode(a)} · VÒNG ${a.soVong}`,'eyebrow'));
    const title=el('h2',a.tieuDeBaiBao); title.id='detail-title'; panel.append(title);
    const dl=el('dl'); row(dl,'Chuyên ngành',a.chuyenNganh); row(dl,'Vòng phản biện',a.soVong); row(dl,'Trạng thái',a.trangThai); row(dl,'Ngày phân công',date(a.ngayPhanCong));
    if(a.trangThai==='Chờ phản hồi')row(dl,'Hạn phản hồi',date(a.hanPhanHoi));
    row(dl,'Hạn hoàn thành',date(a.hanHoanThanh)); panel.append(dl);
    const deadlineState=C.deadline(a);
    if(deadlineState==='overdue' || deadlineState==='due') {
      const deadlineLabel=a.trangThai==='Chờ phản hồi'?'phản hồi lời mời':'hoàn thành đánh giá';
      const deadlineDate=date(a.trangThai==='Chờ phản hồi'?(a.hanPhanHoi||a.hanHoanThanh):a.hanHoanThanh);
      panel.append(el('p',deadlineState==='overdue'
        ? `Đã quá hạn ${deadlineLabel} (${deadlineDate}). Vui lòng liên hệ Ban biên tập nếu cần điều chỉnh hạn.`
        : `Sắp đến hạn ${deadlineLabel} (${deadlineDate}).`,
      `deadline-callout ${deadlineState}`));
    }

    // Scholarly Content: Abstract & Keywords
    if(a.tomTat || a.tomTatTiengAnh || a.tuKhoa) {
      const summarySec = el('section', null, 'paper-summary-section');
      summarySec.append(el('h3', 'Tóm tắt bài báo (Abstract)'));
      if(a.tomTat) summarySec.append(el('p', plainAbstractText(a.tomTat), 'paper-abstract-text vi'));
      if(a.tomTatTiengAnh) summarySec.append(el('p', plainAbstractText(a.tomTatTiengAnh), 'paper-abstract-text en'));
      if(a.tuKhoa) {
        const kwWrap = el('div', null, 'paper-keywords-wrap');
        kwWrap.append(el('span', 'Từ khóa: ', 'keywords-label'));
        const tags = a.tuKhoa.split(/[,;]+/).map(s => s.trim()).filter(Boolean);
        const tagContainer = el('div', null, 'keywords-badges');
        tags.forEach(t => tagContainer.append(el('span', t, 'keyword-badge')));
        kwWrap.append(tagContainer);
        summarySec.append(kwWrap);
      }
      panel.append(summarySec);
    }

    if(a.trangThai === 'Chờ phản hồi') {
      const guide = el('div', null, 'invitation-guidance');
      guide.innerHTML = '<strong>Lời mời phản biện từ Ban biên tập:</strong> Bạn được trân trọng kính mời tham gia phản biện kín cho công trình nghiên cứu này. Vui lòng đọc kỹ tóm tắt đề tài, kiểm tra xung đột lợi ích và phản hồi nhận lời hoặc từ chối để tòa soạn kịp thời sắp xếp tiến độ xuất bản.';
      panel.append(guide);
    }
    if(a.trangThai === 'Từ chối phản biện') {
      const declineBox = el('div', null, 'decline-callout');
      declineBox.append(el('div', 'Bạn đã từ chối lời mời phản biện bản thảo này', 'decline-callout-heading'));
      if(a.lyDoTuChoi) {
        declineBox.append(el('p', `Lý do đã gửi Ban biên tập: ${a.lyDoTuChoi}`, 'decline-callout-reason'));
      } else {
        declineBox.append(el('p', 'Hồ sơ đã được lưu trữ trong danh mục phản hồi của tòa soạn.', 'decline-callout-reason'));
      }
      panel.append(declineBox);
    }

    // Manuscript Document Card
    if(C.canDownload(a)) {
      const docSec = el('section', null, 'manuscript-file-section');
      docSec.append(el('h3', 'Tài liệu bản thảo ẩn danh'));
      const fileCard = el('div', null, 'manuscript-file-card');
      const fileMain = el('div', null, 'manuscript-file-main');
      const icon = el('div', null, 'manuscript-file-icon');
      icon.innerHTML = '<svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line></svg>';
      const fileInfo = el('div', null, 'manuscript-file-info');
      const fileName = el('strong', a.tenFileAnDanh || `Ban-thao-an-danh-${a.maPhanCong}-vong-${a.soVong}.pdf`, 'manuscript-filename');
      const sizeStr = a.kichThuocFile ? formatFileSize(a.kichThuocFile) : 'Định dạng PDF';
      const fileMeta = el('span', `Bản thảo ẩn danh (Double-Blind) · ${sizeStr}`, 'manuscript-file-sub muted');
      fileInfo.append(fileName, fileMeta);
      fileMain.append(icon, fileInfo);

      const fileBtns = el('div', null, 'manuscript-card-actions');
      const readBtn = button('Đọc trực tuyến', () => openManuscriptReader(a, false), 'primary read-online-button');
      readBtn.setAttribute('title', 'Đọc bản thảo trực tiếp');
      const dlBtn = button('Tải bản thảo ẩn danh', e => downloadManuscript(a, e.currentTarget), 'download-file-btn');
      dlBtn.setAttribute('title', 'Tải bản thảo về máy tính');
      fileBtns.append(readBtn, dlBtn);

      fileCard.append(fileMain, fileBtns);
      docSec.append(fileCard);
      panel.append(docSec);
      if (a.soVong > 1) {
        docSec.append(button('Tải phản hồi tác giả đã được duyệt', async e => {
          const b = e.currentTarget; b.disabled = true;
          try {
            const files = await request(`/workflows/assignments/${a.maPhanCong}/author-responses`);
            if (!files.length) throw new Error('Tòa soạn chưa duyệt phản hồi ẩn danh cho vòng này.');
            const result = await request(`/workflows/assignments/${a.maPhanCong}/author-responses/${files[0].id}`, { blob: true });
            download(result.blob, files[0].name);
          } catch (error) { fail(error); } finally { b.disabled = false; }
        }));
      }
    }

    const actions=el('div',null,'detail-actions');
    if(a.trangThai==='Chờ phản hồi') {
      actions.append(button('Nhận phản biện',e=>respond(a,true,e.target),'primary'));
      actions.append(button('Từ chối lời mời',()=>openDeclineDialog(a)));
    }
    if(C.canEvaluate(a)) {
      const dedicatedBtn = button(draft(a)?'Tiếp tục đánh giá':'Viết đánh giá', () => {
        location.href = `reviewer-evaluation.html?id=${a.maPhanCong}`;
      }, 'primary');
      dedicatedBtn.setAttribute('title', 'Mở không gian đọc bản thảo và viết phiếu BM-02');
      actions.append(dedicatedBtn);
    }
    if(!C.inactive(a)&&Number.isFinite(C.due(a)))actions.append(button('Lưu hạn vào lịch',()=>calendar(a)));
    panel.append(actions);

    if(C.completed(a)) {
      const history=el('section'); history.append(el('h3','Đánh giá đã gửi'),el('p',`Điểm tổng kết: ${a.diemTongKet ?? '—'}/10`),el('p',`Kiến nghị: ${a.kienNghi || 'Chưa có thông tin'}`)); panel.append(history);
      let review=read(sessionStorage,key('receipt',a));
      if(!review) {
        const loading=el('p','Đang tải nội dung phiếu…','muted'); history.append(loading);
        try { const detail=await request(`/phanbien/assignments/${a.maPhanCong}/evaluation`); if(detail.maPhanCong!==a.maPhanCong)throw new Error('Phiếu đánh giá không khớp phân công.'); review=detail; }
        catch(e) { if(version===state.selectionVersion) { loading.textContent=[404,405].includes(e.status)?'Hiện chỉ có điểm và kiến nghị. Nội dung phiếu cũ chưa được tòa soạn cung cấp.':e.message; if(e.status===401||e.status===403)fail(e); } }
        if(version!==state.selectionVersion)return; if(review)loading.remove();
      }
      if(review) {
        if(C.scoreKeys.some(k=>review[k]!=null)) { const scores=el('dl'); ['Tính mới','Phương pháp','Kết quả','Trình bày'].forEach((label,i)=>row(scores,label,review[C.scoreKeys[i]]??'—')); history.append(scores); }
        history.append(el('h3','Nhận xét gửi tác giả'),el('p',review.nhanXetChoTacGia||'Chưa có nội dung.','review-text'),el('h3','Nhận xét riêng cho Ban biên tập'),el('p',review.nhanXetBaoMat||'Không có.','review-text'));
      }
      history.append(button('Xuất bản ghi đánh giá',()=>exportReview(a,review)));
    }
    let previous=[];
    try {
      let historyItems = [];
      try {
        const historyPage=await request('/phanbien/my-assignments/page?'+new URLSearchParams({view:'history',status:'all',sort:'newest',page:1,pageSize:50,articleId:a.maBaiBao}));
        historyItems = historyPage.items || [];
      } catch(err) {
        if([404,405].includes(err.status)) {
          const all = state._allItems || await request('/phanbien/my-assignments').catch(()=>[]);
          historyItems = (all || []).filter(x => x.maBaiBao === a.maBaiBao);
        } else {
          throw err;
        }
      }
      if(version!==state.selectionVersion)return;
      previous=(historyItems||[]).filter(x=>x.maPhanCong!==a.maPhanCong).sort((x,y)=>y.soVong-x.soVong);
    } catch(e) { if(version!==state.selectionVersion)return; if(e.status===401||e.status===403)fail(e);else panel.append(el('p','Chưa tải được các vòng đánh giá trước. Bấm Làm mới để thử lại.','muted')); }
    if(previous.length) { const rounds=el('section'); rounds.append(el('h3','Đánh giá khác của bạn trên bài này')); previous.forEach(p=>rounds.append(button(`Vòng ${p.soVong} · ${p.kienNghi||'Xem đánh giá'}`,()=>select(p,true)))); panel.append(rounds); }

    if(focus) { panel.focus({preventScroll:true}); if(innerWidth<=1000)panel.scrollIntoView({behavior:'auto',block:'start'}); }
  }
  function download(content,name,type) { const url=URL.createObjectURL(content instanceof Blob?content:new Blob([content],{type})); const a=el('a'); a.href=url; a.download=name; document.body.append(a); a.click(); a.remove(); setTimeout(()=>URL.revokeObjectURL(url),30000); }
  async function downloadManuscript(a,b) {
    b.disabled=true;
    try { const result=await request(`/phanbien/assignments/${a.maPhanCong}/manuscript`,{blob:true}); const ext=result.type==='application/pdf'?'pdf':result.type==='application/msword'?'doc':result.type.includes('wordprocessingml')?'docx':'bin'; download(result.blob,`Ban-thao-an-danh-${a.maPhanCong}-vong-${a.soVong}.${ext}`); } catch(e) { fail(e); } finally { b.disabled=false; }
  }
  function setRespondingUiState(isResponding, maPhanCong, triggerButton) {
    if (triggerButton) triggerButton.disabled = isResponding;
    const confirmAccept = $('confirm-accept');
    const cancelAccept = $('cancel-accept');
    const closeAccept = $('close-accept');
    if (confirmAccept) confirmAccept.disabled = isResponding;
    if (cancelAccept) cancelAccept.disabled = isResponding;
    if (closeAccept) closeAccept.disabled = isResponding;

    const confirmDecline = $('confirm-decline');
    const cancelDecline = $('cancel-decline');
    const closeDecline = $('close-decline');
    if (confirmDecline) confirmDecline.disabled = isResponding;
    if (cancelDecline) cancelDecline.disabled = isResponding;
    if (closeDecline) closeDecline.disabled = isResponding;
    for (const id of ['decline-quick-reason', 'decline-reason-text']) {
      const field = $(id);
      if (field) field.disabled = isResponding;
    }
    for (const id of ['decline-form', 'accept-form']) {
      const form = $(id);
      if (form) form.setAttribute('aria-busy', String(isResponding));
    }

    const detailPanel = $('detail');
    if (detailPanel) {
      detailPanel.querySelectorAll('.detail-actions button').forEach(btn => {
        btn.disabled = isResponding;
      });
    }
  }

  function openAcceptDialog(a) {
    if (state.respondingId) return;
    const dialog = $('accept-dialog');
    if (!dialog) return;
    state.respondingAssignment = a;
    $('accept-paper-title').textContent = `[${formatArticleCode(a)} - Vòng ${a.soVong}] ${a.tieuDeBaiBao}`;
    let acceptErr = $('accept-form-error');
    if (!acceptErr) {
      acceptErr = el('p', '', 'error');
      acceptErr.id = 'accept-form-error';
      acceptErr.setAttribute('role', 'alert');
      const actions = $('accept-form')?.querySelector('.dialog-actions');
      if (actions) actions.before(acceptErr);
    }
    acceptErr.hidden = true;
    acceptErr.textContent = '';
    dialog.showModal();
  }

  function openDeclineDialog(a) {
    if (state.respondingId) return;
    const dialog = $('decline-dialog');
    if (!dialog) return;
    state.respondingAssignment = a;
    $('decline-paper-title').textContent = `[${formatArticleCode(a)} - Vòng ${a.soVong}] ${a.tieuDeBaiBao}`;
    $('decline-quick-reason').value = '';
    $('decline-reason-text').value = '';
    $('decline-char-count').textContent = '0 / 2.000 ký tự';
    $('decline-form-error').hidden = true;
    $('decline-form-error').textContent = '';
    dialog.showModal();
  }

  async function respond(a,accept,b,reason) {
    if (state.respondingId) {
      toast('Đang xử lý phản hồi trước đó. Vui lòng đợi trong giây lát…');
      return;
    }
    state.respondingId = a.maPhanCong;
    setRespondingUiState(true, a.maPhanCong, b);
    try {
      const body={accept};
      if(!accept && reason) body.reason = reason;
      const result=await request(`/phanbien/assignments/${a.maPhanCong}/respond`,{method:'POST',body});
      if(result?.success!==true && !result?.message)throw new Error(result?.message||'Tòa soạn chưa xác nhận phản hồi.');

      let authoritative = null;
      try {
        authoritative = await request(`/phanbien/assignments/${a.maPhanCong}`);
      } catch(_) {}

      await refresh();

      if(authoritative) {
        state.selected = authoritative;
        await select(authoritative, false);
      } else if(state.selected && state.selected.maPhanCong===a.maPhanCong) {
        const updated = state.items.find(x => x.maPhanCong === a.maPhanCong);
        if(updated) {
          if(!accept && reason) updated.lyDoTuChoi = reason;
          await select(updated, false);
        }
      }
      toast(result?.message||(accept ? 'Đã nhận lời phản biện bản thảo thành công.' : 'Đã gửi phản hồi từ chối lời mời phản biện.'));
      return result;
    } catch(e) {
      try {
        const refreshed = await request(`/phanbien/assignments/${a.maPhanCong}`);
        if(refreshed) {
          state.selected = refreshed;
          await select(refreshed, false);
        }
      } catch(_) {}
      await refresh().catch(()=>{});

      fail(e);
      throw e;
    }
    finally {
      state.respondingId = null;
      setRespondingUiState(false, a.maPhanCong, b);
    }
  }
  function calendar(a) {
    const stamp=t=>new Date(t).toISOString().replace(/[-:]/g,'').replace(/\.\d{3}Z$/,'Z');
    const text=['BEGIN:VCALENDAR','VERSION:2.0','PRODID:-//HUIT Journal//Reviewer//VI','BEGIN:VEVENT',`UID:review-${a.maPhanCong}-${a.soVong}@huitjournal.local`,`DTSTAMP:${stamp(Date.now())}`,`DTSTART:${stamp(C.due(a))}`,`SUMMARY:Han phan bien ${formatArticleCode(a)} - vong ${a.soVong}`,'DESCRIPTION:Xem cong viec phan bien de biet them chi tiet.','END:VEVENT','END:VCALENDAR',''].join('\r\n');
    download(text,`Han-phan-bien-${a.maPhanCong}.ics`,'text/calendar;charset=utf-8');
  }
  function exportReview(a,review) {
    const content=['BẢN GHI ĐÁNH GIÁ CÁ NHÂN',a.tieuDeBaiBao,`Mã bài báo: ${formatArticleCode(a)} · Phân công: #${a.maPhanCong} · Vòng: ${a.soVong}`,`Điểm: ${a.diemTongKet??'—'}/10`,`Kiến nghị: ${a.kienNghi||'—'}`,'Nhận xét gửi tác giả:',review?.nhanXetChoTacGia||'Chưa có nội dung phiếu từ tòa soạn.','', 'Bản xuất không bao gồm nhận xét bảo mật.'].join('\n');
    download('\uFEFF'+content,`Danh-gia-${a.maPhanCong}.txt`,'text/plain;charset=utf-8');
  }
  function formData() { const data=Object.fromEntries(new FormData($('evaluation-form'))); data.nhanXetChoTacGia=C.packReview(data); data.maPhanCong=state.selected.maPhanCong; return data; }
  function updateTotal() {}
  function hasDraftContent(data) { return C.hasDraftContent(data); }
  function setEvaluationLoading(loading) {
    $('evaluation-form').querySelectorAll('input,textarea,select,button').forEach(control=>{
      if(control.id!=='close-evaluation')control.disabled=loading;
    });
    $('evaluation-dialog').setAttribute('aria-busy',String(loading));
  }
  function saveDraft(silent=false) {
    clearTimeout(draftTimer);
    try {
      assertSession(); const a=state.selected; const version=++state.draftVersion; const data=formData();
      const normalized={};
      C.scoreKeys.forEach(k=>normalized[k]=null);
      normalized.nhanXetChoTacGia=data.nhanXetChoTacGia?.trim()||null;
      normalized.nhanXetBaoMat=data.nhanXetBaoMat?.trim()||null;
      normalized.kienNghi=data.kienNghi||null;
      if(!hasDraftContent(data)) {
        sessionStorage.removeItem(key('draft',a));
        $('draft-status').textContent='Đang xóa bản nháp trên hệ thống…';
        draftSaveQueue=draftSaveQueue.catch(()=>{}).then(()=>request(`/phanbien/assignments/${a.maPhanCong}/evaluation-draft`,{method:'DELETE'}))
          .then(()=>{state.drafts.delete(a.maPhanCong); $('draft-status').textContent='Bản nháp đã được xóa khỏi hệ thống.'; render();})
          .catch(e=>{$('draft-status').textContent=`Chưa xóa được bản nháp trên hệ thống: ${e.message}`;});
        return draftSaveQueue;
      }
      sessionStorage.setItem(key('draft',a),JSON.stringify({...normalized,savedAt:new Date().toISOString()}));
      $('draft-status').textContent='Đang đồng bộ bản nháp…';
      draftSaveQueue=draftSaveQueue.catch(()=>{}).then(()=>request(`/phanbien/assignments/${a.maPhanCong}/evaluation-draft`,{method:'PUT',body:normalized}))
        .then(result=>{
          if(version!==state.draftVersion)return;
          state.drafts.set(a.maPhanCong,{savedAt:result.savedAtUtc});
          sessionStorage.removeItem(key('draft',a));
          $('draft-status').textContent=`Đã đồng bộ lên hệ thống · ${new Date(result.savedAtUtc).toLocaleTimeString('vi-VN')}`;
          if(!silent)toast('Bản nháp BM-02 đã được lưu trên hệ thống. Phiếu chưa được gửi.'); render();
        }).catch(e=>{
          if(version===state.draftVersion)$('draft-status').textContent=`Chưa đồng bộ được bản nháp. Nội dung tạm được giữ trong tab này. ${e.message}`;
        });
      return draftSaveQueue;
    } catch(e) { $('draft-status').textContent=`Không lưu được bản nháp: ${e.message}`; return Promise.reject(e); }
  }
  window.openEvaluation = (a) => openEvaluation(a || state.selected);
  async function openEvaluation(a) {
    if(!C.canEvaluate(a))return;
    restoreEvaluationForm();
    state.selected=a; $('evaluation-form').reset(); $('form-error').textContent='';
    $('confirm-review').checked=false;
    $('evaluation-dialog').showModal();
    await loadDraftIntoForm(a);
  }
  async function submit(event) {
    event.preventDefault(); if($('submit-review').disabled)return;
    const raw=formData(); const error=C.validate(raw); if(error) { $('form-error').textContent=error; return; }
    const a=state.selected; const data={...raw}; C.scoreKeys.forEach(k=>data[k]=null); data.diemTongKet=null; data.nhanXetChoTacGia=data.nhanXetChoTacGia.trim();
    $('submit-review').disabled=true; $('close-evaluation').disabled=true; $('submit-review').textContent='Đang gửi…'; $('form-error').textContent='';
    try {
      assertSession(); if(!C.canEvaluate(a))throw new Error('Cần nhận lời mời trước khi đánh giá. Vui lòng làm mới.');
      const result=await request('/phanbien/evaluate',{method:'POST',body:data});
      if(result.success!==true)throw new Error(result.message||'Tòa soạn chưa xác nhận phiếu đánh giá.');
      try { sessionStorage.setItem(key('receipt',a),JSON.stringify(data)); } catch {}
      state.items=state.items.map(x=>x.maPhanCong===a.maPhanCong?{...x,daDanhGia:true,trangThai:'Đã đánh giá',diemTongKet:data.diemTongKet,kienNghi:data.kienNghi}:x);
      try { sessionStorage.removeItem(key('draft',a)); state.drafts.delete(a.maPhanCong); } catch {}
      if(isSplitView) closeManuscriptReader();
      else $('evaluation-dialog').close();
      restoreEvaluationForm();
      state.view='history'; setView(); state.selected=state.items.find(x=>x.maPhanCong===a.maPhanCong); await refresh();
      toast('Tòa soạn đã xác nhận phiếu đánh giá.');
    } catch(e) { $('form-error').textContent=e.message; if(e.status===401||e.status===403)fail(e); }
    finally { $('submit-review').disabled=false; $('close-evaluation').disabled=false; $('submit-review').textContent='Gửi phiếu đánh giá'; }
  }
  function setView() { document.querySelectorAll('[data-view]').forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.view===state.view))); $('status-filter').value='all'; state.page=1; }
  function clearSessionDrafts() { try { for(let i=sessionStorage.length-1;i>=0;i--) { const k=sessionStorage.key(i); if(k.startsWith('huit-reviewer:'))sessionStorage.removeItem(k); } } catch {} }
  window.addEventListener('storage',e=>{ if(e.key==='journal_token' || e.key===null) { clearSessionDrafts(); deny('Phiên làm việc đã thay đổi ở tab khác. Vui lòng đăng nhập lại.',true); } });
  $('refresh').addEventListener('click',refresh);
  document.querySelectorAll('[data-view]').forEach(b=>b.addEventListener('click',()=>{state.view=b.dataset.view;setView();refresh();}));
  ['search','status-filter','sort'].forEach(id=>$(id).addEventListener(id==='search'?'input':'change',()=>{state.page=1;clearTimeout(searchTimer);if(id==='search')searchTimer=setTimeout(refresh,200);else refresh();}));
  $('prev-page').addEventListener('click',()=>{if(!state.busy){state.page--;refresh();}}); $('next-page').addEventListener('click',()=>{if(!state.busy){state.page++;refresh();}});
  $('evaluation-form').addEventListener('input',()=>{updateTotal(); clearTimeout(draftTimer); draftTimer=setTimeout(()=>saveDraft(true),900);});
  $('evaluation-form').addEventListener('submit',submit); $('save-draft').addEventListener('click',()=>saveDraft(false).catch(()=>{}));
  $('close-evaluation').addEventListener('click',()=>{
    saveDraft(true);
    if(isSplitView) setSplitView(false, state.selected);
    else $('evaluation-dialog').close();
    select(state.selected,false);
  });
  $('evaluation-dialog').addEventListener('cancel',e=>{if($('submit-review').disabled)e.preventDefault();else {saveDraft(true);select(state.selected,false);}});
  $('close-manuscript')?.addEventListener('click', closeManuscriptReader);
  $('manuscript-dialog')?.addEventListener('cancel', closeManuscriptReader);

  if($('decline-quick-reason')) {
    $('decline-quick-reason').addEventListener('change', e => {
      const val = e.target.value;
      const ta = $('decline-reason-text');
      if (val && ta) {
        if (!ta.value.trim()) ta.value = val;
        else if (!ta.value.includes(val)) ta.value = `${val}. ${ta.value}`;
      }
      if ($('decline-char-count') && ta) $('decline-char-count').textContent = `${ta.value.length.toLocaleString('vi-VN')} / 2.000 ký tự`;
    });
  }
  if($('decline-reason-text')) {
    $('decline-reason-text').addEventListener('input', e => {
      if ($('decline-char-count')) $('decline-char-count').textContent = `${e.target.value.length.toLocaleString('vi-VN')} / 2.000 ký tự`;
    });
  }
  $('close-decline')?.addEventListener('click', () => {
    if (!state.respondingId) $('decline-dialog')?.close();
  });
  $('cancel-decline')?.addEventListener('click', () => {
    if (!state.respondingId) $('decline-dialog')?.close();
  });
  $('decline-dialog')?.addEventListener('cancel', e => {
    if (state.respondingId) e.preventDefault();
  });
  $('decline-form')?.addEventListener('submit', async e => {
    e.preventDefault();
    if (state.respondingId) return;
    const a = state.respondingAssignment || state.selected;
    if (!a) return;
    const quick = $('decline-quick-reason')?.value.trim() || '';
    const custom = $('decline-reason-text')?.value.trim() || '';
    const fullReason = [quick, custom].filter(Boolean).join(' — ') || quick || custom || null;
    const btn = $('confirm-decline');
    const errEl = $('decline-form-error');
    if (errEl) { errEl.hidden = true; errEl.textContent = ''; }
    try {
      await respond(a, false, btn, fullReason);
      $('decline-dialog')?.close();
    } catch(err) {
      if (errEl) {
        errEl.textContent = err.message || 'Không thể gửi phản hồi từ chối.';
        errEl.hidden = false;
      }
    }
  });

  $('close-accept')?.addEventListener('click', () => {
    if (!state.respondingId) $('accept-dialog')?.close();
  });
  $('cancel-accept')?.addEventListener('click', () => {
    if (!state.respondingId) $('accept-dialog')?.close();
  });
  $('accept-dialog')?.addEventListener('cancel', e => {
    if (state.respondingId) e.preventDefault();
  });
  $('accept-form')?.addEventListener('submit', async e => {
    e.preventDefault();
    if (state.respondingId) return;
    const a = state.respondingAssignment || state.selected;
    if (!a) return;
    const btn = $('confirm-accept');
    let errEl = $('accept-form-error');
    if (errEl) { errEl.hidden = true; errEl.textContent = ''; }
    try {
      await respond(a, true, btn);
      $('accept-dialog')?.close();
    } catch(err) {
      if (!errEl) {
        errEl = el('p', '', 'error');
        errEl.id = 'accept-form-error';
        errEl.setAttribute('role', 'alert');
        const actions = $('accept-form')?.querySelector('.dialog-actions');
        if (actions) actions.before(errEl);
      }
      errEl.textContent = err.message || 'Không thể xác nhận nhận phản biện.';
      errEl.hidden = false;
    }
  });
  function setupScoreInputs() {
    C.scoreKeys.forEach(k => {
      const input = $('evaluation-form').elements.namedItem(k);
      if (!input) return;

      input.dataset.rawVal = input.value || '';

      input.addEventListener('select', () => {
        input.dataset.allSelected = 'true';
      });
      input.addEventListener('click', () => {
        input.dataset.allSelected = 'false';
      });

      input.addEventListener('keydown', e => {
        if (e.ctrlKey || e.altKey || e.metaKey) return;
        const allowed = ['Backspace', 'Delete', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Tab', 'Home', 'End', 'Escape'];
        if (allowed.includes(e.key)) {
          input.dataset.allSelected = 'false';
          if (e.key === 'Backspace' && input.dataset.rawVal) {
            input.dataset.rawVal = input.dataset.rawVal.slice(0, -1);
          }
          return;
        }
        if (e.key === 'Enter') { e.preventDefault(); input.blur(); return; }
        if (['e', 'E', '+', '-'].includes(e.key)) { e.preventDefault(); return; }

        if (input.dataset.allSelected === 'true') {
          input.dataset.allSelected = 'false';
          if (/^[0-9]$/.test(e.key)) {
            e.preventDefault();
            input.value = e.key;
            input.dataset.rawVal = e.key;
            input.dispatchEvent(new Event('input', { bubbles: true }));
            return;
          }
          if (e.key === '.' || e.key === ',') {
            e.preventDefault();
            input.value = '0.';
            input.dataset.rawVal = '0.';
            input.dispatchEvent(new Event('input', { bubbles: true }));
            return;
          }
        }

        if (e.key === ',') {
          e.preventDefault();
          let cur = input.value || '';
          if (cur === '' && input.validity.badInput && input.dataset.rawVal) {
            cur = input.dataset.rawVal;
          }
          if (cur === '') {
            input.value = '0.';
            input.dataset.rawVal = '0.';
            input.dispatchEvent(new Event('input', { bubbles: true }));
            return;
          }
          if (!cur.includes('.')) {
            input.dataset.rawVal = cur + '.';
            document.execCommand('insertText', false, '.');
          }
          return;
        }

        let char = e.key;
        if (!/^[0-9.]$/.test(char)) { e.preventDefault(); return; }

        let cur = input.value || '';
        if (cur === '' && input.validity.badInput && input.dataset.rawVal) {
          cur = input.dataset.rawVal;
        }

        if (cur === '0' && /^[1-9]$/.test(char)) {
          e.preventDefault(); input.value = char; input.dataset.rawVal = char; input.dispatchEvent(new Event('input', { bubbles: true })); return;
        }
        if (cur === '' && char === '.') {
          e.preventDefault(); input.value = '0.'; input.dataset.rawVal = '0.'; input.dispatchEvent(new Event('input', { bubbles: true })); return;
        }
        if (char === '.' && cur.includes('.')) { e.preventDefault(); return; }
        if (/\.[0-9]$/.test(cur)) { e.preventDefault(); return; }
        if (cur === '10') {
          if (char === '.') { input.dataset.rawVal = '10.'; return; }
          e.preventDefault(); return;
        }
        if (cur === '10.') {
          if (char === '0') { input.dataset.rawVal = '10.0'; return; }
          e.preventDefault(); return;
        }
        if (cur === '10.0') { e.preventDefault(); return; }
        if (/^[1-9]$/.test(cur) && char !== '.') {
          if (cur === '1' && char === '0') { input.dataset.rawVal = '10'; return; }
          e.preventDefault(); return;
        }

        input.dataset.rawVal = cur + char;
      });

      input.addEventListener('paste', e => {
        const text = (e.clipboardData || window.clipboardData)?.getData('text') || '';
        const clean = text.trim().replace(',', '.');
        const num = Number(clean);
        if (!/^(?:10(?:\.0)?|[0-9](?:\.[0-9])?)$/.test(clean) || isNaN(num) || num < 0 || num > 10) {
          e.preventDefault();
        } else {
          input.dataset.rawVal = clean;
        }
      });

      input.addEventListener('blur', () => {
        input.dataset.allSelected = 'false';
        let raw = input.value.trim().replace(',', '.');
        if (raw === '' && input.validity.badInput && input.dataset.rawVal) {
          raw = input.dataset.rawVal;
        }
        if (raw.endsWith('.')) raw = raw.slice(0, -1);
        if (raw === '' || isNaN(Number(raw))) {
          input.value = '0';
        } else {
          let num = Number(raw);
          if (num < 0 || num > 10) input.value = '0';
          else input.value = String(Math.round(num * 10) / 10);
        }
        input.dataset.rawVal = input.value;
        input.dispatchEvent(new Event('input', { bubbles: true }));
        updateTotal();
      });

      input.addEventListener('input', () => {
        if (input.value !== '') input.dataset.rawVal = input.value;
      });
    });
  }

  setupScoreInputs();
  boot();
})();
