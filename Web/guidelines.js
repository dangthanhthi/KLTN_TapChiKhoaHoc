(() => {
  'use strict';
  const tabs = ['submission', 'review', 'format', 'templates'];
  function switchTab(name, updateHistory = true) {
    if (!tabs.includes(name)) name = 'submission';
    for (const tab of tabs) {
      const selected = tab === name, button = document.getElementById('btn-' + tab);
      document.getElementById('tab-' + tab).classList.toggle('active', selected);
      button.classList.toggle('active', selected);
      button.setAttribute('aria-selected', String(selected));
      button.tabIndex = selected ? 0 : -1;
    }
    if (updateHistory && location.hash !== '#' + name) history.pushState(null, '', '#' + name);
  }
  window.switchTab = switchTab;
  function applyHash() { switchTab(location.hash.slice(1), false); }
  document.querySelectorAll('.guidelines-nav-item').forEach((button, index) => {
    button.addEventListener('click', () => {
      switchTab(tabs[index]);
      const main = document.querySelector('.guidelines-content');
      if (main.getBoundingClientRect().top < 0) main.scrollIntoView({block:'start'});
    });
    button.addEventListener('keydown', event => {
      const shift = {ArrowDown:1, ArrowRight:1, ArrowUp:-1, ArrowLeft:-1}[event.key];
      if (shift === undefined && event.key !== 'Home' && event.key !== 'End') return;
      event.preventDefault();
      const next = event.key === 'Home' ? 0 : event.key === 'End' ? tabs.length - 1 : (index + shift + tabs.length) % tabs.length;
      switchTab(tabs[next]); document.getElementById('btn-' + tabs[next]).focus();
    });
  });
  window.addEventListener('hashchange', applyHash); window.addEventListener('popstate', applyHash); applyHash();

  const diagrams = {
    1:['So_Do_1_Quy_Trinh_Xuat_Ban_Tong_The','Sơ đồ 1: Quy trình xuất bản tổng thể'],
    2:['So_Do_2_Quy_Trinh_Phan_Bien_Chi_Tiet','Sơ đồ 2: Quy trình phản biện chi tiết'],
    3:['So_Do_3_Quy_Trinh_Moi_Chuyen_Gia_Thu_3','Sơ đồ 3: Quy trình mời chuyên gia thứ ba']
  };

  function switchDiagramTab(trigger, mode) {
    const btn = (typeof trigger === 'string') ? document.getElementById(trigger) : trigger;
    if (!btn) return;
    const wrapper = btn.closest('.diagram-tab-wrapper') || btn.closest('.guide-workflow-section') || btn.closest('details');
    if (!wrapper) return;

    let isImage = (mode === 'image' || mode === 'diagram');
    if (!mode) {
      const targetId = btn.getAttribute('aria-controls') || '';
      const btnId = btn.id || '';
      isImage = targetId.includes('image') || btnId.includes('image');
    }

    wrapper.querySelectorAll('.diagram-tab-btn').forEach(b => {
      const bIsImage = (b.id && b.id.includes('image')) ||
                       (b.getAttribute('aria-controls') && b.getAttribute('aria-controls').includes('image'));
      const active = isImage ? bIsImage : !bIsImage;
      b.classList.toggle('active', active);
      b.setAttribute('aria-selected', String(active));
    });

    wrapper.querySelectorAll('.diagram-tab-pane').forEach(p => {
      const pIsImage = (p.id && p.id.includes('image'));
      const show = isImage ? pIsImage : !pIsImage;
      p.classList.toggle('active', show);
      p.hidden = !show;
      p.style.display = show ? 'block' : 'none';
    });
  }
  window.switchDiagramTab = switchDiagramTab;

  document.querySelectorAll('.diagram-tab-btn').forEach(button => {
    button.addEventListener('click', (e) => {
      e.preventDefault();
      switchDiagramTab(button);
    });
  });

  const dialog = document.getElementById('diagram-lightbox'), img = document.getElementById('diagram-modal-img');
  const viewport = document.getElementById('diagram-viewport'), hint = document.getElementById('diagram-hint');
  let scale = 1, fittedWidth = 0;
  function renderZoom() {
    if (!fittedWidth) return;
    img.style.width = Math.round(fittedWidth * scale) + 'px';
    document.getElementById('diagram-scale').value = Math.round(scale * 100) + '%';
    document.getElementById('diagram-zoom-out').disabled = scale <= .5;
    document.getElementById('diagram-zoom-in').disabled = scale >= 4;
  }
  function fit() { fittedWidth = Math.min(img.naturalWidth || 920, viewport.clientWidth); scale = 1; renderZoom(); }
  img.addEventListener('load', fit);
  img.addEventListener('error', () => { hint.textContent = 'Chưa tải được ảnh. Bạn có thể mở sơ đồ riêng hoặc thử lại.'; hint.classList.add('diagram-modal-error'); });
  document.querySelectorAll('[data-diagram]').forEach(button => button.addEventListener('click', () => {
    const [file,title] = diagrams[button.dataset.diagram];
    document.getElementById('diagram-modal-title').textContent = title;
    document.getElementById('diagram-modal-svg').href = 'assets/images/' + file + '.svg';
    hint.textContent = 'Dùng nút + để đọc chi tiết. Cuộn trong khung để xem các phần của sơ đồ.';
    hint.classList.remove('diagram-modal-error'); scale = 1; fittedWidth = 0;
    dialog.showModal(); img.src = 'assets/images/' + file + '.svg';
    if (img.complete && img.naturalWidth) fit();
  }));
  document.getElementById('diagram-close').addEventListener('click', () => dialog.close());
  document.getElementById('diagram-zoom-in').addEventListener('click', () => { scale = Math.min(4, scale + .25); renderZoom(); });
  document.getElementById('diagram-zoom-out').addEventListener('click', () => { scale = Math.max(.5, scale - .25); renderZoom(); });
  document.getElementById('diagram-fit').addEventListener('click', fit);
  dialog.addEventListener('click', event => {
    const rect = dialog.getBoundingClientRect();
    if (event.target === dialog && (event.clientX < rect.left || event.clientX > rect.right || event.clientY < rect.top || event.clientY > rect.bottom)) dialog.close();
  });

  let currentInlineScale = 1.0;
  const inlineScales = {
    'pane-diag-image': 1.0,
    'pane-diag-review-image': 1.0,
    'pane-diag-disagree-image': 1.0,
    'default': 1.0
  };

  function getDiagramContext(trigger) {
    if (!trigger) {
      return {
        id: 'pane-diag-image',
        pane: document.getElementById('pane-diag-image'),
        badge: document.getElementById('inline-zoom-badge')
      };
    }
    const el = (typeof trigger === 'string') ? document.getElementById(trigger) : trigger;
    if (!el) {
      return {
        id: 'pane-diag-image',
        pane: document.getElementById('pane-diag-image'),
        badge: document.getElementById('inline-zoom-badge')
      };
    }
    const wrapper = el.closest('.diagram-tab-wrapper') || el.closest('.guide-workflow-section') || el.closest('figure') || el.closest('details');
    const pane = el.closest('.diagram-tab-pane') || (wrapper ? (wrapper.querySelector('.diagram-tab-pane.active') || wrapper.querySelector('.diagram-tab-pane')) : null);
    const badge = wrapper ? wrapper.querySelector('.inline-zoom-badge') : (el.parentElement ? el.parentElement.querySelector('.inline-zoom-badge') : null);
    const key = (pane && pane.id) ? pane.id : 'default';
    return { id: key, pane, badge };
  }

  function changeInlineScale(delta, trigger) {
    const ctx = getDiagramContext(trigger);
    let cur = inlineScales[ctx.id] || 1.0;
    cur = Math.max(0.8, Math.min(2.5, Math.round((cur + delta) * 10) / 10));
    inlineScales[ctx.id] = cur;
    if (ctx.id === 'pane-diag-image') {
      currentInlineScale = cur;
    }
    applyInlineScale(ctx, cur);
  }

  function resetInlineScale(trigger) {
    const ctx = getDiagramContext(trigger);
    inlineScales[ctx.id] = 1.0;
    if (ctx.id === 'pane-diag-image') {
      currentInlineScale = 1.0;
    }
    applyInlineScale(ctx, 1.0);
  }

  function applyInlineScale(ctx, scale) {
    if (ctx.pane) {
      const imgs = ctx.pane.querySelectorAll('.diagram-img-wrap img, .diagram-img-full');
      imgs.forEach(i => {
        i.style.setProperty('width', (scale * 100) + '%', 'important');
        i.style.setProperty('max-width', (scale * 1250) + 'px', 'important');
      });
    }
    if (ctx.badge) {
      ctx.badge.textContent = Math.round(scale * 100) + '%';
    }
  }

  window.changeInlineScale = changeInlineScale;
  window.resetInlineScale = resetInlineScale;
})();
