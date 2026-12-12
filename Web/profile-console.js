/* =========================================================================
   HUIT JOURNAL - PROFILE CONSOLE SCRIPT
   Quản lý Hồ sơ cá nhân & Lý lịch khoa học của người dùng.
   Tập trung thể hiện thông tin học thuật, liên hệ, tài khoản nhuận bút,
   và các liên kết điều hướng phân hệ Công việc phản biện / Bản thảo của tôi.
   ========================================================================= */

const FACULTY_NAMES = {
  1: 'Công nghệ thông tin & Trí tuệ nhân tạo',
  2: 'Cơ khí – Chế tạo máy – Tự động hóa',
  3: 'Khoa học Môi trường & Nông nghiệp',
  4: 'Kinh tế – Quản trị kinh doanh & Tài chính',
  5: 'Hóa học & Công nghệ thực phẩm'
};

document.addEventListener('DOMContentLoaded', async () => {
  await syncUserData();
  const currentUser = getCurrentUser();
  if (!currentUser) {
    window.location.replace('login.html?next=profile.html');
    return;
  }
  await finishProfileOrcidCallback();
  checkHashForPasswordModal();
});

/* =========================================================================
   1. ĐỒNG BỘ DỮ LIỆU TÀI KHOẢN & LÝ LỊCH KHOA HỌC
   ========================================================================= */
async function syncUserData() {
  let user = getCurrentUser();
  
  // Nạp dữ liệu mới nhất từ CSDL SQL Server qua API
  const token = localStorage.getItem('journal_token');
  if (token) {
    const liveProfile = await apiGetProfile();
    if (!liveProfile && !localStorage.getItem('journal_token')) {
      window.location.href = 'login.html';
      return;
    }
    if (liveProfile) {
      user = {
        isLoggedIn: true,
        ...liveProfile,
        chuyenNganhId: (liveProfile.chuyenMonIds && liveProfile.chuyenMonIds.length > 0) ? liveProfile.chuyenMonIds[0] : null,
        chucVu: (liveProfile.vaiTros && liveProfile.vaiTros.length > 0) ? liveProfile.vaiTros.join(', ') : '—'
      };
      setCurrentUser(user);
    }
  }

  if (!user) {
    window.location.href = 'login.html';
    return;
  }

  // 1.1 Khối Hero Header
  const headingName = document.getElementById('author-heading-name');
  if (headingName) headingName.innerText = user.hoTen || 'Người dùng HUIT';

  const subAffil = document.getElementById('author-sub-affil');
  if (subAffil) subAffil.innerText = user.donVi || 'Chưa cập nhật cơ quan công tác';

  const subOrcid = document.getElementById('author-sub-orcid');
  if (subOrcid) subOrcid.innerText = user.maORCID || user.orcid || '—';

  // Lĩnh vực chuyên môn
  const cId = user.chuyenNganhId || (user.chuyenMonIds ? user.chuyenMonIds[0] : null);
  const facultyTitle = FACULTY_NAMES[cId] || (user.chuyenMonNames && user.chuyenMonNames.length > 0 ? user.chuyenMonNames[0] : 'Chưa cập nhật chuyên ngành');

  // 1.2 Avatar đại diện
  const initial = user.hoTen ? user.hoTen.split(' ').pop().charAt(0).toUpperCase() : 'U';
  const headerImg = document.getElementById('workbench-header-avatar-img');
  const headerInit = document.getElementById('workbench-header-avatar-initial');
  const btnDeleteAvatar = document.getElementById('btn-delete-avatar');

  if (headerInit) headerInit.innerText = initial;

  if (user.anhDaiDien) {
    const fullAvatarUrl = getAvatarUrl(user.anhDaiDien);
    if (headerImg) {
      headerImg.src = fullAvatarUrl;
      headerImg.style.display = 'block';
    }
    if (headerInit) headerInit.style.display = 'none';
    if (btnDeleteAvatar) btnDeleteAvatar.style.display = 'inline-block';
  } else {
    if (headerImg) headerImg.style.display = 'none';
    if (headerInit) headerInit.style.display = 'flex';
    if (btnDeleteAvatar) btnDeleteAvatar.style.display = 'none';
  }

  // 1.3 Cột Trái - Khối 1: Lý lịch khoa học & Đơn vị công tác
  const specName = document.getElementById('spec-name');
  if (specName) specName.innerText = user.hoTen || '—';

  let degStr = '';
  if (user.hocHam && user.hocHam !== 'Không') degStr += user.hocHam + ' · ';
  degStr += (user.hocVi && user.hocVi !== 'Không' ? user.hocVi : 'Chưa cập nhật');
  const specDeg = document.getElementById('spec-degrees');
  if (specDeg) specDeg.innerText = degStr || 'Chưa cập nhật';

  const specGender = document.getElementById('spec-gender');
  if (specGender) specGender.innerText = user.gioiTinh || 'Nam';

  const specChuyenmon = document.getElementById('spec-chuyenmon');
  if (specChuyenmon) specChuyenmon.innerText = facultyTitle;

  const specAffil = document.getElementById('spec-affil');
  if (specAffil) specAffil.innerText = user.donVi || 'Chưa cập nhật';

  const specDiachi = document.getElementById('spec-diachi');
  if (specDiachi) specDiachi.innerText = user.diaChi || 'Chưa cập nhật địa chỉ liên hệ';

  // 1.4 Cột Trái - Khối 2: Thông tin liên hệ & Tài khoản nhuận bút
  const specEmail = document.getElementById('spec-email');
  if (specEmail) specEmail.innerText = user.email || '—';

  const specPhone = document.getElementById('spec-phone');
  if (specPhone) specPhone.innerText = user.soDienThoai || 'Chưa cập nhật';

  const specBankName = document.getElementById('spec-bank-name');
  if (specBankName) specBankName.innerText = user.nganHang || 'Chưa cập nhật ngân hàng';

  const specBankAccount = document.getElementById('spec-bank-account');
  if (specBankAccount) {
    if (user.soTaiKhoan) {
      const acc = String(user.soTaiKhoan).trim();
      const masked = acc.length > 4
        ? `${'•'.repeat(Math.min(8, acc.length - 4))}${acc.slice(-4)}`
        : acc;
      specBankAccount.innerText = masked;
    } else {
      specBankAccount.innerText = 'Chưa cập nhật';
    }
  }

  const specBankHolder = document.getElementById('spec-bank-holder');
  if (specBankHolder) specBankHolder.innerText = user.chuTaiKhoan || (user.hoTen ? user.hoTen.toUpperCase() : 'Chưa cập nhật');

  // 1.5 Cột Phải - Công việc phản biện Widget
  await renderReviewerConsoleCard(user);

  // 1.6 Cột Phải - Bản thảo của tôi Widget
  const authorCard = document.getElementById('side-author-card');
  if (authorCard) {
    // Luôn hiển thị lối vào Bản thảo của tôi để người dùng có thể gửi bài hoặc theo dõi bản thảo
    authorCard.style.display = 'block';
  }

  // 1.7 Cột Phải - Khối ORCID
  const hasOrcid = !!(user.maORCID || user.orcid);
  const specOrcid = document.getElementById('spec-orcid');
  if (specOrcid) specOrcid.innerText = user.maORCID || user.orcid || '—';

  const orcidStatus = document.getElementById('spec-orcid-status');
  const linkOrcidButton = document.getElementById('btn-orcid-link');
  const unlinkOrcidButton = document.getElementById('btn-orcid-unlink');
  const orcidRegisterNote = document.getElementById('orcid-register-note');
  if (orcidStatus) {
    orcidStatus.innerText = user.maORCIDDaXacThuc
      ? 'Đã xác minh và kết nối chính thức với ORCID'
      : (hasOrcid ? 'Mã cũ · chưa xác minh quyền sở hữu' : 'ORCID không bắt buộc · chưa liên kết');
  }
  if (linkOrcidButton) {
    linkOrcidButton.innerText = !hasOrcid
      ? 'Liên kết ORCID'
      : (user.maORCIDDaXacThuc ? 'Đổi ORCID' : 'Xác minh ORCID');
  }
  if (unlinkOrcidButton) unlinkOrcidButton.style.display = user.maORCIDDaXacThuc ? 'inline-block' : 'none';
  if (orcidRegisterNote) orcidRegisterNote.style.display = hasOrcid ? 'none' : 'block';

  // 1.8 Cột Phải - Tài khoản & Bảo mật
  const specUsername = document.getElementById('spec-username');
  if (specUsername) specUsername.innerText = user.tenDangNhap || user.email || '—';

  renderUserRoles(user);
}

/* =========================================================================
   2. RENDER VAI TRÒ HỆ THỐNG (TUYỆT ĐỐI KHÔNG GHI ROLE "ĐỘC GIẢ")
   ========================================================================= */
function renderUserRoles(user) {
  const specVaitro = document.getElementById('spec-vaitro');

  // Lấy các vai trò thực tế từ CSDL, LOẠI BỎ hoàn toàn "Độc giả"
  const rawRoles = (user.vaiTros && Array.isArray(user.vaiTros)) ? user.vaiTros : ['Tác giả'];
  const filteredRoles = rawRoles.filter(r => r && r.trim().toLowerCase() !== 'độc giả');

  // Nếu không còn vai trò nào sau khi lọc (trường hợp tài khoản độc giả thuần túy), để trống hoặc hiển thị "Thành viên"
  const displayRoles = filteredRoles.length > 0 ? filteredRoles : ['Tác giả'];

  const html = displayRoles.map(role => {
    return `<span class="tag-role-pill">${escapeHtml(role)}</span>`;
  }).join('');

  if (specVaitro) specVaitro.innerHTML = html;
}

/* =========================================================================
   3. RENDER REVIEWER CONSOLE CARD (MÀU SẮC ĐỒNG BỘ TRANG WEB)
   ========================================================================= */
async function renderReviewerConsoleCard(user) {
  const card = document.getElementById('side-reviewer-card');
  const summaryEl = document.getElementById('side-reviewer-summary');
  if (!card) return;

  const isReviewer = user.vaiTros && (
    user.vaiTros.includes('Chuyên gia phản biện') || 
    user.vaiTros.includes('Phản biện viên')
  );

  if (!isReviewer) {
    card.style.display = 'none';
    return;
  }

  card.style.display = 'block';
  try {
    if (typeof apiGetMyAssignments === 'function') {
      const assignments = await apiGetMyAssignments();
      if (Array.isArray(assignments)) {
        const completed = assignments.filter(a => a.daDanhGia === true || (a.trangThai || a.trangThaiPhanCong) === 'Đã đánh giá');
        const active = assignments.filter(a => {
          const st = a.trangThai || a.trangThaiPhanCong;
          const isDone = a.daDanhGia === true || st === 'Đã đánh giá';
          const isInactive = isDone || ['Từ chối phản biện', 'Đã hủy', 'Đã huỷ'].includes(st);
          return !isInactive;
        });
        const pending = active.filter(a => (a.trangThai || a.trangThaiPhanCong) === 'Chờ phản hồi').length;

        if (active.length > 0) {
          let desc = `Bạn đang có <strong>${active.length} nhiệm vụ phản biện đang xử lý</strong>`;
          if (pending > 0) desc += ` (${pending} lời mời chờ phản hồi)`;
          if (completed.length > 0) desc += ` và ${completed.length} bài đã hoàn thành đánh giá`;
          desc += `. Xem công việc phản biện để đọc toàn văn bản thảo và nộp phiếu đánh giá BM-02.`;
          summaryEl.innerHTML = desc;
        } else if (completed.length > 0) {
          summaryEl.innerHTML = `Bạn đã hoàn tất đánh giá <strong>${completed.length} bản thảo</strong> và hiện không có nhiệm vụ mới cần xử lý. Xem công việc phản biện để xem lịch sử đánh giá.`;
        } else {
          summaryEl.innerText = 'Bạn đang tham gia thẩm định chuyên môn. Khi có bản thảo mới được Ban biên tập phân công, thông báo sẽ xuất hiện tại đây.';
        }
      } else {
        summaryEl.innerText = 'Bạn đang tham gia thẩm định chuyên môn. Khi có bản thảo mới được Ban biên tập phân công, thông báo sẽ xuất hiện tại đây.';
      }
    }
  } catch (err) {
    summaryEl.innerText = 'Bạn đang tham gia thẩm định độc lập cho các bản thảo khoa học được Ban biên tập phân công.';
  }
}

/* =========================================================================
   4. MODAL CẬP NHẬT HỒ SƠ & THÔNG TIN LÝ LỊCH KHOA HỌC
   ========================================================================= */
async function openProfileEditModal() {
  const user = getCurrentUser() || {};

  // Email tài khoản (Định danh cố định & bảo mật)
  const emailInput = document.getElementById('modal-input-email');
  if (emailInput) emailInput.value = user.email || '';

  // Xử lý họ đệm và tên: luôn đối chiếu với hoTen mới nhất
  let hoDem = user.hoDem || '';
  let ten = user.ten || '';
  if (user.hoTen) {
    const cleanName = user.hoTen.replace(/^((PGS|TSKH|GS|TS|ThS|CN)\.?\s*)+/gi, '').trim();
    const fullCurrent = (hoDem ? (hoDem + ' ' + ten) : ten).trim();
    if (!fullCurrent || fullCurrent !== cleanName) {
      const parts = cleanName.split(/\s+/);
      if (parts.length > 1) {
        ten = parts.pop();
        hoDem = parts.join(' ');
      } else {
        ten = cleanName;
        hoDem = '';
      }
    }
  }

  document.getElementById('modal-input-hodem').value = hoDem;
  document.getElementById('modal-input-ten').value = ten;
  document.getElementById('modal-input-gioitinh').value = user.gioiTinh || 'Nam';
  document.getElementById('modal-input-hocvi').value = user.hocVi || 'Không';
  document.getElementById('modal-input-hocham').value = user.hocHam || 'Không';

  const categorySelect = document.getElementById('modal-input-chuyenmon');
  categorySelect.innerHTML = '<option value="">Đang tải danh mục từ máy chủ...</option>';
  categorySelect.disabled = true;

  const categories = await apiGetCategories();
  categorySelect.replaceChildren(new Option('-- Chọn lĩnh vực chuyên môn chính --', ''));
  if (Array.isArray(categories)) {
    categories.filter(category => category?.maChuyenNganh && category?.tenChuyenNganh).forEach(category => {
      categorySelect.add(new Option(category.tenChuyenNganh, String(category.maChuyenNganh)));
    });
  }

  const selectedCategoryId = user.chuyenNganhId || user.chuyenMonIds?.[0] || '';
  categorySelect.value = String(selectedCategoryId);
  categorySelect.disabled = categorySelect.options.length <= 1;

  const affilInput = document.getElementById('modal-input-affil');
  if (affilInput) affilInput.value = user.donVi || '';

  const diachiInput = document.getElementById('modal-input-diachi');
  if (diachiInput) diachiInput.value = user.diaChi || '';

  const phoneInput = document.getElementById('modal-input-phone');
  if (phoneInput) phoneInput.value = user.soDienThoai || '';

  const orcidInput = document.getElementById('modal-input-orcid');
  if (orcidInput) orcidInput.value = user.maORCID || user.orcid || '';

  const stkInput = document.getElementById('modal-input-stk');
  if (stkInput) stkInput.value = user.soTaiKhoan || '';

  const ctkInput = document.getElementById('modal-input-ctk');
  if (ctkInput) ctkInput.value = user.chuTaiKhoan || '';

  const bankInput = document.getElementById('modal-input-bank');
  if (bankInput) bankInput.value = user.nganHang || '';

  // Avatar preview trong Modal (nếu có)
  const initial = user.hoTen ? user.hoTen.split(' ').pop().charAt(0).toUpperCase() : 'U';
  const modalImg = document.getElementById('modal-preview-avatar-img');
  const modalInit = document.getElementById('modal-preview-avatar-initial');
  if (modalInit) modalInit.innerText = initial;
  if (modalImg) {
    if (user.anhDaiDien) {
      modalImg.src = getAvatarUrl(user.anhDaiDien);
      modalImg.style.display = 'block';
      if (modalInit) modalInit.style.display = 'none';
    } else {
      modalImg.style.display = 'none';
      if (modalInit) modalInit.style.display = 'block';
    }
  }

  document.getElementById('modal-edit-profile').classList.add('open');
  setTimeout(_attachHocHamListeners, 0);
}

function closeProfileEditModal() {
  const modal = document.getElementById('modal-edit-profile');
  if (modal) modal.classList.remove('open');
}

// Ràng buộc học vị & học hàm
const HOC_HAM_ELIGIBLE = ['Tiến sĩ', 'TSKH'];

function validateHocHamVsHocVi() {
  const hocViSel  = document.getElementById('modal-input-hocvi');
  const hocHamSel = document.getElementById('modal-input-hocham');
  const hint      = document.getElementById('modal-hocham-hint');
  if (!hocViSel || !hocHamSel) return true;

  const hv = hocViSel.value;
  const hh = hocHamSel.value;
  const eligible = HOC_HAM_ELIGIBLE.includes(hv);

  if (hint) hint.style.display = eligible ? 'none' : 'inline';

  Array.from(hocHamSel.options).forEach(opt => {
    if (opt.value !== 'Không') {
      opt.disabled = !eligible;
      opt.style.color = !eligible ? '#bbb' : '';
    }
  });

  if (hh !== 'Không' && !eligible) {
    hocHamSel.value = 'Không';
    if (typeof showToast === 'function') {
      showToast('Học hàm Phó giáo sư / Giáo sư yêu cầu Học vị tối thiểu là Tiến sĩ (theo QĐ Hội đồng Giáo sư Nhà nước).', 'error', 5000);
    }
    return false;
  }
  return true;
}

function _attachHocHamListeners() {
  const hv = document.getElementById('modal-input-hocvi');
  const hh = document.getElementById('modal-input-hocham');
  if (hv && !hv.dataset.hochamListenerAttached) {
    hv.addEventListener('change', validateHocHamVsHocVi);
    hh.addEventListener('change', validateHocHamVsHocVi);
    hv.dataset.hochamListenerAttached = '1';
  }
  validateHocHamVsHocVi();
}

async function handleSaveProfile(e) {
  e.preventDefault();
  if (!validateHocHamVsHocVi()) return;

  const currentUser = getCurrentUser() || {};
  const hoDem = document.getElementById('modal-input-hodem').value.trim();
  const ten = document.getElementById('modal-input-ten').value.trim();
  const hoTenGoc = hoDem ? (hoDem + ' ' + ten) : ten;
  const gioiTinh = document.getElementById('modal-input-gioitinh').value;
  const hocVi = document.getElementById('modal-input-hocvi').value;
  const hocHam = document.getElementById('modal-input-hocham').value;
  const chuyenNganhId = parseInt(document.getElementById('modal-input-chuyenmon').value, 10);
  const donVi = document.getElementById('modal-input-affil').value.trim();
  const diaChi = document.getElementById('modal-input-diachi').value.trim();
  const soDienThoai = document.getElementById('modal-input-phone').value.trim();
  const maORCID = currentUser.maORCID || currentUser.orcid || null;
  const soTaiKhoan = document.getElementById('modal-input-stk').value.trim();
  const chuTaiKhoan = document.getElementById('modal-input-ctk').value.trim();
  const nganHang = document.getElementById('modal-input-bank').value.trim();

  if (!Number.isInteger(chuyenNganhId) || chuyenNganhId <= 0) {
    showToast('Vui lòng chọn lĩnh vực chuyên môn chính từ danh mục.', 'warning');
    document.getElementById('modal-input-chuyenmon').focus();
    return;
  }

  let danhXung = '';
  if (hocHam === 'Giáo sư') danhXung = 'GS.';
  else if (hocHam === 'Phó giáo sư') danhXung = 'PGS.';
  
  if (hocVi === 'Tiến sĩ' || hocVi === 'TSKH') danhXung += (danhXung ? 'TS.' : 'TS.');
  else if (hocVi === 'Thạc sĩ') danhXung += (danhXung ? 'ThS.' : 'ThS.');
  else if (hocVi === 'Cử nhân') danhXung += (danhXung ? 'CN.' : 'CN.');

  const hoTen = danhXung ? `${danhXung} ${hoTenGoc}` : hoTenGoc;

  const btn = e.target.querySelector('button[type="submit"]');
  const oldBtnText = btn.innerHTML;
  btn.disabled = true;
  btn.innerText = 'Đang lưu vào CSDL...';

  try {
    const res = await apiUpdateProfile({
      hoTen,
      hoDem,
      ten,
      hocVi,
      hocHam,
      gioiTinh,
      donVi,
      diaChi,
      soDienThoai,
      soTaiKhoan,
      chuTaiKhoan,
      nganHang,
      maORCID,
      chuyenMonIds: [chuyenNganhId]
    });

    if (res.success && res.profile) {
      const userObj = {
        isLoggedIn: true,
        ...res.profile,
        hoDem: res.profile.hoDem || hoDem,
        ten: res.profile.ten || ten,
        chuyenNganhId,
        chucVu: (res.profile.vaiTros && res.profile.vaiTros.length > 0) ? res.profile.vaiTros.join(', ') : 'Tác giả'
      };
      setCurrentUser(userObj);
      if (typeof window.renderAuthNavbar === 'function') {
        window.renderAuthNavbar();
      }
      syncUserData();
      closeProfileEditModal();
      showToast('Đã lưu thông tin hồ sơ & lý lịch khoa học thành công!', 'success');
    } else {
      showToast(res.message || 'Cập nhật thất bại.', 'error');
    }
  } catch (err) {
    console.error(err);
    showToast('Lỗi kết nối máy chủ khi cập nhật hồ sơ.', 'error');
  } finally {
    btn.disabled = false;
    btn.innerHTML = oldBtnText;
  }
}

/* =========================================================================
   5. QUẢN LÝ ẢNH ĐẠI DIỆN TÁC GIẢ (AVATAR)
   ========================================================================= */
function triggerAvatarUpload() {
  const input = document.getElementById('author-avatar-file-input');
  if (input) input.click();
}

async function handleAvatarFileSelected(event) {
  const file = event.target.files && event.target.files[0];
  if (!file) return;

  if (file.size > 5 * 1024 * 1024) {
    showToast('Dung lượng file ảnh vượt quá 5MB. Vui lòng chọn ảnh nhỏ hơn.', 'error');
    event.target.value = '';
    return;
  }

  const validTypes = ['image/jpeg', 'image/png', 'image/webp', 'image/gif'];
  const fileName = file.name.toLowerCase();
  const validExts = ['.jpg', '.jpeg', '.jfif', '.png', '.webp', '.gif'];
  const hasValidMime = validTypes.includes(file.type);
  const hasValidExt  = validExts.some(ext => fileName.endsWith(ext));
  if (!hasValidMime && !hasValidExt) {
    showToast('Định dạng file không được hỗ trợ. Vui lòng chọn ảnh JPG, JFIF, PNG, WEBP hoặc GIF.', 'error');
    event.target.value = '';
    return;
  }

  showToast('Đang tải ảnh đại diện lên máy chủ...', 'info', 2000);

  try {
    const res = await apiUploadAvatar(file);
    if (res && res.success && res.avatarUrl) {
      let user = getCurrentUser() || {};
      user.anhDaiDien = res.avatarUrl;
      if (res.profile) {
        user = { ...user, ...res.profile, anhDaiDien: res.avatarUrl };
      }
      setCurrentUser(user);
      syncUserData();
      showToast('Cập nhật ảnh đại diện thành công!', 'success');
    } else {
      showToast((res && res.message) ? res.message : 'Không thể cập nhật ảnh đại diện.', 'error');
    }
  } catch (err) {
    console.error(err);
    showToast('Lỗi kết nối khi tải ảnh lên máy chủ.', 'error');
  } finally {
    event.target.value = '';
  }
}

async function handleDeleteAvatar() {
  if (!confirm('Bạn có chắc chắn muốn xóa ảnh đại diện và quay về ảnh mặc định?')) {
    return;
  }

  try {
    const res = await apiDeleteAvatar();
    if (res && res.success) {
      let user = getCurrentUser() || {};
      user.anhDaiDien = null;
      if (res.profile) {
        user = { ...user, ...res.profile, anhDaiDien: null };
      }
      setCurrentUser(user);
      syncUserData();
      showToast('Đã xóa ảnh đại diện thành công!', 'info');
    } else {
      showToast((res && res.message) ? res.message : 'Không thể xóa ảnh đại diện.', 'error');
    }
  } catch (err) {
    console.error(err);
    showToast('Lỗi kết nối khi xóa ảnh.', 'error');
  }
}

/* =========================================================================
   6. LIÊN KẾT & XÁC THỰC MÃ ORCID
   ========================================================================= */
async function startProfileOrcidLink() {
  try {
    const result = await apiStartOrcidLink();
    sessionStorage.setItem('huit_orcid_profile_state', result.state);
    window.location.assign(result.authorizationUrl);
  } catch (error) {
    showToast(error.message || 'Không thể kết nối ORCID.', 'error');
  }
}

async function finishProfileOrcidCallback() {
  const params = new URLSearchParams((location.hash || '').slice(1));
  const state = params.get('orcid-state');
  const error = params.get('orcid-error');
  if (!state && !error) return;
  history.replaceState(null, '', location.pathname + location.search);
  if (error) {
    sessionStorage.removeItem('huit_orcid_profile_state');
    showToast('Liên kết ORCID chưa hoàn tất. Bạn có thể thử lại sau.', 'warning');
    return;
  }
  const expected = sessionStorage.getItem('huit_orcid_profile_state');
  sessionStorage.removeItem('huit_orcid_profile_state');
  if (!expected || state !== expected) {
    showToast('Phiên liên kết ORCID không khớp. Hãy bắt đầu lại từ hồ sơ của bạn.', 'error');
    return;
  }
  await syncUserData();
  showToast('ORCID đã được xác minh và liên kết với tài khoản.', 'success');
}

async function unlinkProfileOrcid() {
  if (!confirm('Gỡ ORCID khỏi tài khoản? Lịch sử tác giả của các bài đã nộp sẽ được giữ nguyên.')) return;
  try {
    await apiUnlinkOrcid();
    await syncUserData();
    showToast('Đã gỡ ORCID khỏi tài khoản.', 'success');
  } catch (error) {
    showToast(error.message || 'Không thể gỡ ORCID.', 'error');
  }
}

/* =========================================================================
   7. TIỆN ÍCH ĐỔI MẬT KHẨU & HÀM BẢO MẬT
   ========================================================================= */
window.addEventListener('hashchange', checkHashForPasswordModal);
function checkHashForPasswordModal() {
  const h = (window.location.hash || '').toLowerCase();
  if (h === '#tab-password' || h === '#change-password' || h === '#password') {
    window.location.href = 'change-password.html';
  }
}

function escapeHtml(str) {
  if (!str) return '';
  return String(str)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#39;');
}
