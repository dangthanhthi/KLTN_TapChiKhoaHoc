/**
 * Scientific Journal System - Global Interaction & Modal Script
 * Handles:
 * - Login & Registration Modals
 * - BibTeX / RIS / APA Citation Generator & One-Click Copy
 * - Full-Text PDF Preview & Download Simulator
 * - About / Policy / Ethics / Contact Dialogs
 * - Newsletter Subscriptions
 * - Global Search
 */

document.addEventListener('DOMContentLoaded', () => {
  const logoutNotice = sessionStorage.getItem('journal_logout_notice');
  if (logoutNotice) {
    sessionStorage.removeItem('journal_logout_notice');
    showToast(logoutNotice, logoutNotice.includes('Chưa kết nối') ? 'warning' : 'success');
  }
  initUserSession();
  initModals();
  initAuthTriggers();
  initCitationTriggers();
  initDownloadTriggers();
  initInfoTriggers();
  initNewsletterTriggers();
  initSearchTriggers();
});

// =========================================================================
// TIỆN ÍCH AN TOÀN - CHỐNG XSS & HTML INJECTION (Anti-XSS Sanitizer)
// =========================================================================
function escapeHtml(str) {
  if (str === null || str === undefined) return '';
  return String(str)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#39;');
}
if (typeof window !== 'undefined') {
  window.escapeHtml = escapeHtml;
}

// =========================================================================
// API CLIENT - KẾT NỐI BACKEND ASP.NET CORE WEB API (.NET 9)
// =========================================================================
const CUSTOM_API_URL = (typeof localStorage !== 'undefined') ? localStorage.getItem('huit_api_url') : null;
const CONFIGURED_API_URL = window.HUIT_JOURNAL_API_URL || CUSTOM_API_URL;
const IS_LOCAL_WEB = ['localhost', '127.0.0.1'].includes(window.location.hostname);
const IS_LOCAL_STATIC_SERVER = IS_LOCAL_WEB && ['8088', '5500', '5501'].includes(window.location.port);
const API_BASE = CONFIGURED_API_URL
  ? CONFIGURED_API_URL.replace(/\/$/, '')
  : (IS_LOCAL_STATIC_SERVER ? 'http://localhost:5000/api' : '/api');

// The API returns absolute cover links (https://<api host>/api/sotapchi/covers/<id>). When the site
// reaches the API through its own /api proxy, load covers the same way so the proxy can cache them.
function sameOriginCovers(issues) {
  if (!API_BASE.startsWith('/')) return issues;
  const local = (url) => typeof url === 'string' ? url.replace(/^https?:\/\/[^/]+(?=\/api\/sotapchi\/covers\/)/i, '') : url;
  for (const issue of Array.isArray(issues) ? issues : [issues]) {
    if (issue && issue.anhBiaUrl) issue.anhBiaUrl = local(issue.anhBiaUrl);
  }
  return issues;
}

async function apiError(res, fallback) {
  const data = await res.json().catch(() => null);
  return { success: false, message: data?.message || `${fallback} (HTTP ${res.status}).` };
}

const API_UNAVAILABLE_MESSAGE = 'Không kết nối được máy chủ tòa soạn. Dữ liệu chưa được lưu; vui lòng thử lại.';

async function fetchWithTimeout(resource, options = {}) {
  const isUpload = typeof FormData !== 'undefined' && options.body instanceof FormData;
  const defaultTimeout = isUpload ? 120000 : 15000;
  const { timeout = defaultTimeout, ...restOptions } = options;
  const controller = new AbortController();
  const id = setTimeout(() => controller.abort(), timeout);
  try {
    const response = await fetch(resource, {
      ...restOptions,
      signal: controller.signal
    });
    clearTimeout(id);
    return response;
  } catch (error) {
    clearTimeout(id);
    throw error;
  }
}

async function apiLogin(usernameOrEmail, password) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ usernameOrEmail, password })
    });
    const json = await res.json().catch(() => null);
    if (res.ok && json && json.success) {
      return json;
    }
    return {
      success: false,
      message: json?.message || 'Tài khoản hoặc mật khẩu không chính xác.'
    };
  } catch (e) {
    return {
      success: false,
      message: IS_LOCAL_STATIC_SERVER
        ? 'Không thể kết nối Backend API tại http://localhost:5000. Vui lòng khởi động dịch vụ Backend.'
        : API_UNAVAILABLE_MESSAGE
    };
  }
}

function maskEmailAddress(email) {
  if (!email || !email.includes('@')) return email || '';
  const [user, domain] = email.split('@');
  if (user.length <= 2) {
    return user[0] + '***@' + domain;
  }
  return user[0] + '***' + user[user.length - 1] + '@' + domain;
}

async function apiRegister(data) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data)
    });
    const json = await res.json().catch(() => null);
    if ((res.status === 202 || res.ok) && json && json.success) {
      return json;
    }
    
    let errMsg = json?.message;
    const fieldErrors = json?.errors || {};

    if (!errMsg && fieldErrors && typeof fieldErrors === 'object' && Object.keys(fieldErrors).length > 0) {
      const errorStrings = [];
      for (const [field, errs] of Object.entries(fieldErrors)) {
        const msgs = Array.isArray(errs) ? errs : [errs];
        msgs.forEach(m => { if (m) errorStrings.push(m); });
      }
      if (errorStrings.length > 0) {
        errMsg = errorStrings.join('. ');
      }
    }

    if (!errMsg) {
      errMsg = json?.title || `Không thể đăng ký tài khoản (Mã lỗi HTTP ${res.status}). Vui lòng kiểm tra lại các trường được thông báo.`;
    }

    return {
      success: false,
      message: errMsg,
      errors: fieldErrors
    };
  } catch (e) {
    return {
      success: false,
      message: 'Không thể kết nối đến máy chủ Tòa soạn để ghi nhận đăng ký. Vui lòng kiểm tra lại kết nối mạng hoặc thử lại sau.'
    };
  }
}

async function startOrcidAuthorization(path) {
  const headers = { 'Content-Type': 'application/json' };
  const token = localStorage.getItem('journal_token');
  if (token) headers.Authorization = `Bearer ${token}`;
  const response = await fetchWithTimeout(`${API_BASE}/orcid/${path}/start`, {
    method: 'POST', headers, body: '{}', timeout: 20000
  });
  const result = await response.json().catch(() => ({}));
  if (!response.ok || !result.authorizationUrl || !result.state) throw new Error(result.message || 'Không thể bắt đầu liên kết ORCID.');
  return result;
}

async function apiStartOrcidRegistration() { return startOrcidAuthorization('registration'); }
async function apiStartOrcidLink() { return startOrcidAuthorization('link'); }

async function apiGetRegistrationOrcid(state) {
  const response = await fetchWithTimeout(`${API_BASE}/orcid/registration/${encodeURIComponent(state)}`, { cache: 'no-store' });
  const result = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(result.message || 'Không lấy được ORCID đã xác minh.');
  return result;
}

async function apiUnlinkOrcid() {
  const token = localStorage.getItem('journal_token');
  const response = await fetchWithTimeout(`${API_BASE}/orcid/link`, {
    method: 'DELETE', headers: { Authorization: `Bearer ${token}` }
  });
  const result = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(result.message || 'Không thể gỡ liên kết ORCID.');
  return result;
}

async function apiVerifyEmail(registrationId, verificationCode) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/verify-email`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        registrationId: String(registrationId).trim(),
        verificationCode: String(verificationCode).trim()
      })
    });
    const json = await res.json().catch(() => null);
    if (res.ok && json && json.success) {
      if (json.token) {
        localStorage.setItem('journal_token', json.token);
        if (json.user) {
          localStorage.setItem('journal_user', JSON.stringify(json.user));
        }
      }
      return json;
    }
    return {
      success: false,
      message: json?.message || 'Mã xác thực không chính xác hoặc đã hết hiệu lực.',
      remainingAttempts: json?.remainingAttempts
    };
  } catch (e) {
    return {
      success: false,
      message: 'Không thể kết nối đến máy chủ Tòa soạn để xác thực email. Vui lòng kiểm tra lại kết nối mạng hoặc thử lại sau.'
    };
  }
}

async function apiResendVerification(registrationId) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/resend-verification`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        registrationId: String(registrationId).trim()
      })
    });
    const json = await res.json().catch(() => null);
    if (res.ok && json && json.success) {
      return json;
    }
    return {
      success: false,
      message: json?.message || 'Chưa thể gửi lại mã xác nhận lúc này.',
      resendAfterSeconds: json?.resendAfterSeconds
    };
  } catch (e) {
    return {
      success: false,
      message: 'Không thể kết nối đến máy chủ Tòa soạn để gửi lại mã. Vui lòng thử lại sau.'
    };
  }
}

async function apiGetProfile() {
  const token = localStorage.getItem('journal_token');
  if (!token) return null;

  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/profile`, {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    if (localStorage.getItem('journal_token') !== token) return null;
    if (res.status === 401) {
      localStorage.removeItem('journal_token');
      localStorage.removeItem('journal_user');
      return null;
    }
    if (res.ok) {
      const profile = await res.json();
      return localStorage.getItem('journal_token') === token ? profile : null;
    }
  } catch (e) {
    return null;
  }
  return null;
}

async function apiUpdateProfile(data) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/profile`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(data)
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể cập nhật hồ sơ');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

function getAvatarUrl(path) {
  if (!path || typeof path !== 'string') return '';
  const trimmed = path.trim();
  if (/^(javascript:|vbscript:|data:text\/|data:image\/svg)/i.test(trimmed)) {
    return '';
  }
  if (/^https?:\/\/[^\s<>"']+$/i.test(trimmed)) {
    return encodeURI(trimmed);
  }
  if (/^data:image\/(png|jpeg|jpg|webp);base64,[A-Za-z0-9+/=]+$/i.test(trimmed)) {
    return trimmed;
  }
  if (/^\/?[a-zA-Z0-9_\-\/.]+\.(png|jpe?g|webp|gif)$/i.test(trimmed)) {
    const host = new URL(API_BASE, window.location.href).origin;
    return host + (trimmed.startsWith('/') ? trimmed : ('/' + trimmed));
  }
  return '';
}

async function apiUploadAvatar(file) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Chưa đăng nhập hệ thống.' };

  try {
    const formData = new FormData();
    formData.append('file', file);
    const res = await fetchWithTimeout(`${API_BASE}/auth/upload-avatar`, {
      method: 'POST',
      headers: { 'Authorization': `Bearer ${token}` },
      body: formData
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể cập nhật ảnh đại diện');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiDeleteAvatar() {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Chưa đăng nhập hệ thống.' };

  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/avatar`, {
      method: 'DELETE',
      headers: { 'Authorization': `Bearer ${token}` }
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể xóa ảnh đại diện');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiChangePassword(currentPassword, newPassword) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/auth/change-password`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({ currentPassword, newPassword })
    });
    const data = await res.json().catch(() => ({}));
    if (res.ok) return { success: data.success === true, message: data.message || 'Đổi mật khẩu thành công.' };
    return { success: false, message: data.message || `Không thể đổi mật khẩu (HTTP ${res.status}).` };
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiLookupUser(email) {
  if (!email) return null;
  const clean = email.trim().toLowerCase();
  const token = localStorage.getItem('journal_token');
  try {
    const headers = token ? { 'Authorization': `Bearer ${token}` } : {};
    const res = await fetchWithTimeout(`${API_BASE}/auth/lookup?email=${encodeURIComponent(clean)}`, { headers });
    if (res.ok) return await res.json();
  } catch (e) {}
  return null;
}

// -------------------------------------------------------------
// [REMOVED] API MODULE YÊU CẦU NÂNG CẤP VAI TRÒ (REVIEWER ROLE UPGRADE)
// Vai trò Phản biện viên: do Tổng biên tập phân công qua hệ thống WinForms
// -------------------------------------------------------------


// -------------------------------------------------------------
// API MODULE BÀI BÁO (SUBMISSIONS & ARTICLES)
// -------------------------------------------------------------
async function apiSubmitPaper(formData) {
  const token = localStorage.getItem('journal_token');
  if (!token) {
    return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống trước khi nộp bài.' };
  }
  try {
    const res = await fetchWithTimeout(`${API_BASE}/baibao/submit`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`
      },
      body: formData
    });
    if (res.ok) {
      return await res.json();
    }
    const errData = await res.json().catch(() => null);
    return {
      success: false,
      message: errData?.message || `Máy chủ từ chối tiếp nhận bản thảo (Mã lỗi HTTP ${res.status}). Vui lòng kiểm tra lại dữ liệu và file đính kèm.`
    };
  } catch (e) {
    return {
      success: false,
      message: 'Không thể kết nối đến máy chủ tòa soạn. Bản thảo CHƯA được nộp lên hệ thống. Vui lòng kiểm tra lại kết nối mạng hoặc thử lại sau.'
    };
  }
}

async function apiGetMySubmissionsPage(view = 'progress', page = 1, pageSize = 10) {
  const token = localStorage.getItem('journal_token');
  if (!token) throw new Error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');
  const query = new URLSearchParams({view, page, pageSize});
  let res = await fetchWithTimeout(`${API_BASE}/baibao/my-submissions/page?${query}`, {headers:{Authorization:`Bearer ${token}`}});
  if (res.status === 404) {
    const fallbackRes = await fetchWithTimeout(`${API_BASE}/baibao/my-submissions`, {headers:{Authorization:`Bearer ${token}`}});
    if (fallbackRes.ok) {
      const allItems = await fallbackRes.json();
      if (Array.isArray(allItems)) {
        const progressItems = allItems.filter(b => b.trangThai !== 'Đã xuất bản');
        const publishedItems = allItems.filter(b => b.trangThai === 'Đã xuất bản');
        const targetList = view === 'published' ? publishedItems : progressItems;
        const total = targetList.length;
        const safePage = Math.min(page, Math.max(1, Math.ceil(total / pageSize)));
        const start = (safePage - 1) * pageSize;
        const pagedItems = targetList.slice(start, start + pageSize);
        return {
          items: pagedItems,
          total: total,
          page: safePage,
          pageSize: pageSize,
          summary: {
            total: allItems.length,
            progress: progressItems.length,
            published: publishedItems.length,
            revising: allItems.filter(b => b.trangThai === 'Chờ chỉnh sửa' || b.trangThai === 'Chờ sửa hình thức').length,
            reviewing: allItems.filter(b => b.trangThai === 'Đang phản biện').length
          }
        };
      }
    }
  }
  if (localStorage.getItem('journal_token') !== token) throw new Error('Phiên làm việc đã thay đổi. Vui lòng đăng nhập lại.');
  if (!res.ok) throw new Error((await apiError(res, 'Không thể tải danh sách bản thảo')).message);
  const result = await res.json();
  if (!result || !Array.isArray(result.items) || !Number.isInteger(result.total) || result.total < 0 ||
      !Number.isInteger(result.page) || result.page < 1 || !Number.isInteger(result.pageSize) || result.pageSize < 1 || result.pageSize > 20 ||
      result.items.length > result.pageSize || !result.summary || ['total','progress','published','revising','reviewing'].some(k => !Number.isInteger(result.summary[k]) || result.summary[k] < 0))
    throw new Error('Dữ liệu phân trang không hợp lệ. Vui lòng kiểm tra phiên bản API.');
  return result;
}

async function apiGetMySubmissions() {
  const token = localStorage.getItem('journal_token');
  if (!token) throw new Error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');
  const res = await fetchWithTimeout(`${API_BASE}/baibao/my-submissions`, {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  if (!res.ok) throw new Error((await apiError(res, 'Không thể tải danh sách bản thảo')).message);
  const data = await res.json();
  if (!Array.isArray(data)) throw new Error('Danh sách bản thảo trả về không đúng định dạng.');
  return data;
}

async function apiGetSubmissionDetail(id) {
  const token = localStorage.getItem('journal_token');
  if (!token) throw new Error('Vui lòng đăng nhập lại vào hệ thống.');
  const res = await fetchWithTimeout(`${API_BASE}/baibao/${id}`, {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  if (!res.ok) throw new Error((await apiError(res, 'Không thể tải hồ sơ bản thảo')).message);
  return await res.json();
}

async function apiGetPublicArticle(id) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/baibao/public/${id}`);
    if (!res.ok) return null;
    return await res.json();
  } catch (e) {
    return null;
  }
}

async function apiGetLatestArticles(limit = 10) {
  try {
    const requestLatest = async requestedLimit => {
      const res = await fetchWithTimeout(`${API_BASE}/baibao/public/latest?limit=${requestedLimit}`);
      if (!res.ok) return [];
      const data = await res.json();
      return Array.isArray(data) ? data : [];
    };

    const articles = await requestLatest(limit);
    // Older deployed APIs may interpret limit=0 as Take(0), while newer APIs
    // use it to mean the complete published archive. Retry with a bounded
    // compatibility limit so the public archive keeps working during rollout.
    if (Number(limit) === 0 && articles.length === 0) {
      return await requestLatest(1000);
    }
    return articles;
  } catch (e) {
    return [];
  }
}

// -------------------------------------------------------------
// API MODULE SỐ TẠP CHÍ & LƯU TRỮ (ARCHIVES & ISSUES)
// -------------------------------------------------------------
async function apiGetPublishedIssues() {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/sotapchi`);
    if (!res.ok) return [];
    return sameOriginCovers(await res.json());
  } catch (e) {
    return [];
  }
}

async function apiGetIssueDetail(id) {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/sotapchi/${id}`);
    if (!res.ok) return null;
    return sameOriginCovers(await res.json());
  } catch (e) {
    return null;
  }
}

async function apiGetCategories() {
  try {
    const res = await fetchWithTimeout(`${API_BASE}/chuyennganh`);
    if (!res.ok) return [];
    return await res.json();
  } catch (e) {
    return [];
  }
}

// -------------------------------------------------------------
// API MODULE PHẢN BIỆN (PEER REVIEW WORKFLOW)
// -------------------------------------------------------------
async function apiAssignReviewer(data) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/phanbien/assign`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(data)
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể phân công phản biện');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiGetMyAssignments() {
  const token = localStorage.getItem('journal_token');
  if (!token) throw new Error('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.');
  const res = await fetchWithTimeout(`${API_BASE}/phanbien/my-assignments`, {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  if (!res.ok) throw new Error((await apiError(res, 'Không thể tải nhiệm vụ phản biện')).message);
  const data = await res.json();
  if (!Array.isArray(data)) throw new Error('Danh sách nhiệm vụ trả về không đúng định dạng.');
  return data;
}

async function apiSubmitEvaluation(data) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/phanbien/evaluate`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(data)
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể nộp phiếu BM-02');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiMakeDecision(data) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/phanbien/decision`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(data)
    });
    if (res.ok) return await res.json();
    return apiError(res, 'Không thể lưu quyết định biên tập');
  } catch (e) {
    return { success: false, message: API_UNAVAILABLE_MESSAGE };
  }
}

async function apiResubmitPaper(baiBaoId, formData) {
  const token = localStorage.getItem('journal_token');
  if (!token) return { success: false, message: 'Vui lòng đăng nhập lại vào hệ thống trước khi nộp bản chỉnh sửa.' };
  try {
    const res = await fetchWithTimeout(`${API_BASE}/baibao/${baiBaoId}/resubmit`, {
      method: 'POST',
      headers: {
        'Authorization': `Bearer ${token}`
      },
      body: formData
    });
    if (res.ok) return await res.json();
    const errData = await res.json().catch(() => null);
    return {
      success: false,
      message: errData?.message || `Không thể nộp bản chỉnh sửa (Mã lỗi HTTP ${res.status}). Vui lòng thử lại.`
    };
  } catch (e) {
    return {
      success: false,
      message: 'Không thể kết nối đến máy chủ tòa soạn. Bản thảo chỉnh sửa chưa được lưu.'
    };
  }
}

// Quản lý trạng thái phiên đăng nhập người dùng (User Session Management)
async function initUserSession() {
  const token = localStorage.getItem('journal_token');
  if (token) {
    // Đồng bộ thông tin người dùng mới nhất từ database qua token
    const profile = await apiGetProfile();
    if (profile && localStorage.getItem('journal_token') === token) {
      const user = {
        isLoggedIn: true,
        ...profile,
        chucVu: (profile.vaiTros && profile.vaiTros.length > 0) ? profile.vaiTros.join(', ') : 'Tác giả'
      };
      localStorage.setItem('journal_user', JSON.stringify(user));
    }
  }
  renderAuthNavbar();
}

// Hàm tra cứu tài khoản hệ thống phục vụ Auto-match đồng tác giả (Real-time CSDL SQL Server)
async function findAccountByEmail(email) {
  if (!email) return null;
  const cleanEmail = email.trim().toLowerCase();

  try {
    if (typeof apiLookupUser === 'function') {
      const liveUser = await apiLookupUser(cleanEmail);
      if (liveUser) {
        return {
          id: liveUser.maNguoiDung,
          hoTen: liveUser.hoTen,
          email: liveUser.email,
          donVi: liveUser.donVi || 'Chưa cập nhật đơn vị',
          orcid: liveUser.maORCIDDaXacThuc === true ? (liveUser.maORCID || '') : '',
          orcidVerified: liveUser.maORCIDDaXacThuc === true,
          vaiTro: 'Thành viên hệ thống'
        };
      }
    }
  } catch (e) {
    // API offline
  }

  return null;
}

function getCurrentUser() {
  try {
    return JSON.parse(localStorage.getItem('journal_user'));
  } catch (e) {
    return null;
  }
}

function setCurrentUser(userObj) {
  if (userObj) {
    localStorage.setItem('journal_user', JSON.stringify(userObj));
  } else {
    localStorage.removeItem('journal_user');
  }
  renderAuthNavbar();
}

function normalizedRoleEntries(user) {
  const raw = user?.vaiTros ?? user?.roles ?? user?.role ?? [];
  const entries = Array.isArray(raw) ? raw : (raw == null || raw === '' ? [] : [raw]);
  return entries.map(value => {
    if (value && typeof value === 'object') {
      return { id: value.id ?? value.maVaiTro ?? value.roleId ?? value.maVaiTroId, name: value.tenVaiTro ?? value.name ?? value.roleName ?? '' };
    }
    return { id: value, name: String(value ?? '') };
  });
}

function roleNameKey(value) {
  return String(value ?? '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLocaleLowerCase('vi').trim();
}

function hasAuthorRole(user) {
  return normalizedRoleEntries(user).some(role => ['3', 'tac gia', 'author'].includes(roleNameKey(role.id)) || ['tac gia', 'author'].includes(roleNameKey(role.name)));
}

function hasReviewerRole(user) {
  const reviewerNames = ['chuyen gia phan bien', 'phan bien vien', 'nguoi phan bien', 'phan bien', 'reviewer'];
  return normalizedRoleEntries(user).some(role => ['4', 'reviewer'].includes(roleNameKey(role.id)) || reviewerNames.includes(roleNameKey(role.name)));
}

function hasEditorialRole(user) {
  return normalizedRoleEntries(user).some(role => ['2', 'ban bien tap'].includes(roleNameKey(role.id)) || ['ban bien tap'].includes(roleNameKey(role.name)));
}

function getDefaultConsolePath(user) {
  if (hasAuthorRole(user)) return 'author.html';
  if (hasReviewerRole(user)) return 'reviewer.html';
  return 'profile.html';
}

let currentNotificationScope = 'TatCa';
let notifPollTimer = null;
let notificationLoadGeneration = 0;

async function pollNotificationUnreadCount() {
  const token = localStorage.getItem('journal_token');
  if (!token) return;
  try {
    const res = await fetchWithTimeout(`${API_BASE}/notification/unread-count`, {
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });
    if (!res.ok) return;
    const data = await res.json();
    if (localStorage.getItem('journal_token') !== token) return;
    updateNotificationBadges(data);
  } catch (err) {
    // Silent fallback
  }
}

function updateNotificationBadges(data) {
  const badge = document.getElementById('global-notification-badge');
  if (badge) {
    if (data.totalUnread > 0) {
      badge.textContent = data.totalUnread > 99 ? '99+' : data.totalUnread;
      badge.style.display = 'inline-flex';
    } else {
      badge.style.display = 'none';
    }
  }
  const countAll = document.getElementById('notif-tab-count-all');
  if (countAll) countAll.textContent = data.totalUnread ?? 0;
  const countAuthor = document.getElementById('notif-tab-count-author');
  if (countAuthor) countAuthor.textContent = data.authorUnread ?? 0;
  const countReviewer = document.getElementById('notif-tab-count-reviewer');
  if (countReviewer) countReviewer.textContent = data.reviewerUnread ?? 0;
}

function toggleNotificationDropdown(event) {
  if (event) event.stopPropagation();
  const dropdown = document.getElementById('global-notification-dropdown');
  const userDropdown = document.getElementById('global-user-dropdown');
  if (userDropdown && userDropdown.classList.contains('show')) {
    userDropdown.classList.remove('show');
    document.getElementById('user-menu-trigger')?.setAttribute('aria-expanded', 'false');
  }
  if (!dropdown) return;
  const isOpening = !dropdown.classList.contains('show');
  dropdown.classList.toggle('show');
  document.getElementById('global-notification-bell-btn')?.setAttribute('aria-expanded', String(isOpening));
  if (isOpening) {
    loadNotifications(currentNotificationScope);
  }
}

function switchNotificationTab(scope) {
  currentNotificationScope = scope;
  const tabBtns = document.querySelectorAll('.notification-tab-btn');
  tabBtns.forEach(btn => {
    if (btn.getAttribute('data-scope') === scope) {
      btn.classList.add('active');
    } else {
      btn.classList.remove('active');
    }
  });
  loadNotifications(scope);
}

function getEventTagInfo(eventType) {
  switch (eventType) {
    case 'NhacHanLoiMoi':
      return { label: 'Nhắc hạn 48h', cls: 'tag-invitation-due' };
    case 'NhacHanDanhGia':
      return { label: 'Nhắc hạn BM-02', cls: 'tag-invitation-due' };
    case 'LoiMoiPhanBien':
      return { label: 'Lời mời phản biện', cls: 'tag-invitation' };
    case 'NhanXetPhanBien':
      return { label: 'Yêu cầu chỉnh sửa', cls: 'tag-review' };
    case 'XuatBan':
      return { label: 'Xuất bản', cls: 'tag-publish' };
    case 'DuyetDang':
      return { label: 'Duyệt đăng', cls: 'tag-publish' };
    case 'TuChoi':
      return { label: 'Từ chối', cls: 'tag-reject' };
    default:
      return { label: 'Thông báo', cls: 'tag-general' };
  }
}

async function loadNotifications(scope = 'TatCa') {
  const generation = ++notificationLoadGeneration;
  const token = localStorage.getItem('journal_token');
  const listEl = document.getElementById('global-notification-list');
  if (!listEl) return;
  const isCurrent = () => generation === notificationLoadGeneration
    && localStorage.getItem('journal_token') === token
    && document.getElementById('global-notification-list') === listEl;
  if (!token) {
    listEl.innerHTML = '<div class="notification-empty">Vui lòng đăng nhập để xem thông báo.</div>';
    return;
  }
  try {
    const res = await fetchWithTimeout(`${API_BASE}/notification?scope=${encodeURIComponent(scope)}&limit=30`, {
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });
    if (!isCurrent()) return;
    if (!res.ok) {
      listEl.innerHTML = '<div class="notification-empty">Không thể tải thông báo. Vui lòng thử lại.</div>';
      return;
    }
    const notifs = await res.json();
    if (!isCurrent()) return;
    if (!Array.isArray(notifs) || notifs.length === 0) {
      listEl.innerHTML = '<div class="notification-empty">Hiện không có thông báo nào.</div>';
      return;
    }
    let html = '';
    notifs.forEach(n => {
      const tag = getEventTagInfo(n.loaiSuKien);
      const unreadCls = !n.daDoc ? 'unread' : '';
      const dotCls = !n.daDoc ? '' : 'read';
      const rawTitle = n.tieuDe || '';
      const cleanTitle = escapeHtml(rawTitle.replace(/^\[[^\]]+\]\s*/, ''));
      const safeDesc = escapeHtml(n.noiDung || '');
      const safeTime = escapeHtml(n.thoiGianTuongDoi || '');
      const safeLink = escapeHtml(getNotificationDestination(n.lienKetDieuHuong));
      const notificationId = Number.isSafeInteger(n.maThongBao) && n.maThongBao > 0 ? n.maThongBao : '';
      html += `
        <a href="${safeLink}" data-notification-id="${notificationId}" class="notification-item ${unreadCls}">
          <div class="notification-dot ${dotCls}"></div>
          <div class="notification-item-content">
            <div class="notification-item-header">
              <span class="notification-tag ${tag.cls}">${tag.label}</span>
            </div>
            <div class="notification-item-title">${cleanTitle}</div>
            <div class="notification-item-desc">${safeDesc}</div>
            <div class="notification-item-time">${safeTime}</div>
          </div>
        </a>
      `;
    });
    listEl.innerHTML = html;
    listEl.querySelectorAll('.notification-item').forEach(link => {
      link.addEventListener('click', event => handleNotificationClick(event, Number(link.dataset.notificationId), link.getAttribute('href')));
    });
  } catch (err) {
    if (isCurrent()) listEl.innerHTML = '<div class="notification-empty">Lỗi kết nối máy chủ khi lấy thông báo.</div>';
  }
}

function getNotificationDestination(value) {
  if (!value || value === '#') return '#';
  try {
    const url = new URL(value, window.location.href);
    if (url.origin !== window.location.origin || !['http:', 'https:'].includes(url.protocol) || url.username || url.password) return '#';
    return url.pathname + url.search + url.hash;
  } catch { return '#'; }
}

async function handleNotificationClick(event, notificationId, targetUrl) {
  event.preventDefault();
  const token = localStorage.getItem('journal_token');
  if (!token) return;
  if (token && notificationId) {
    try {
      await fetchWithTimeout(`${API_BASE}/notification/${notificationId}/read`, {
        method: 'PUT',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });
      if (localStorage.getItem('journal_token') !== token) return;
      pollNotificationUnreadCount();
    } catch (e) {}
  }
  if (localStorage.getItem('journal_token') !== token) return;
  const dropdown = document.getElementById('global-notification-dropdown');
  if (dropdown) dropdown.classList.remove('show');
  const destination = getNotificationDestination(targetUrl);
  if (destination !== '#') {
    window.location.href = destination;
  } else {
    showToast('Nhiệm vụ này thuộc thẩm quyền Ban biên tập / Tổng biên tập trên ứng dụng WinForms Desktop.', 'info');
  }
}

async function markAllNotificationsAsRead(event) {
  if (event) event.stopPropagation();
  const token = localStorage.getItem('journal_token');
  if (!token) return;
  try {
    const res = await fetchWithTimeout(`${API_BASE}/notification/mark-all-read?scope=${encodeURIComponent(currentNotificationScope)}`, {
      method: 'PUT',
      headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
      }
    });
    if (localStorage.getItem('journal_token') !== token) return;
    if (res.ok) {
      showToast('Đã đánh dấu đã đọc các thông báo.');
      loadNotifications(currentNotificationScope);
      pollNotificationUnreadCount();
    }
  } catch (err) {
    if (localStorage.getItem('journal_token') === token) showToast('Lỗi khi đánh dấu đã đọc thông báo.');
  }
}

window.toggleNotificationDropdown = toggleNotificationDropdown;
window.switchNotificationTab = switchNotificationTab;
window.handleNotificationClick = handleNotificationClick;
window.markAllNotificationsAsRead = markAllNotificationsAsRead;
window.pollNotificationUnreadCount = pollNotificationUnreadCount;

function renderAuthNavbar() {
  if (typeof document === 'undefined' || typeof document.querySelectorAll !== 'function') return;
  const user = getCurrentUser();
  const authContainers = document.querySelectorAll('.auth-links');
  
  authContainers.forEach(container => {
    const identity = user && user.isLoggedIn ? String(user.maNguoiDung ?? user.id ?? user.email ?? '') : '';
    const sameAccount = !!identity && container.dataset.authIdentity === identity;
    const accountOpen = sameAccount && container.querySelector('#global-user-dropdown')?.classList.contains('show');
    const notificationsOpen = sameAccount && container.querySelector('#global-notification-dropdown')?.classList.contains('show');
    const focusedLink = sameAccount && container.contains(document.activeElement) ? document.activeElement?.getAttribute('href') : null;
    container.dataset.authIdentity = identity;
    if (!sameAccount) currentNotificationScope = 'TatCa';
    if (user && user.isLoggedIn) {
      const safeHoTen = escapeHtml(user.hoTen || '');
      const safeChucVu = escapeHtml(user.chucVu || 'Tác giả');
      const safeEmail = escapeHtml(user.email || '');
      const avatarSrc = getAvatarUrl(user.anhDaiDien);
      const initial = escapeHtml(user.hoTen ? user.hoTen.split(' ').pop().charAt(0).toUpperCase() : 'U');
      const avatarHtml = avatarSrc
        ? `<img src="${escapeHtml(avatarSrc)}" alt="Avatar" style="width:100%;height:100%;object-fit:cover;border-radius:50%;">`
        : initial;
      container.innerHTML = `
        <div class="header-user-nav">
          <!-- CHUÔNG THÔNG BÁO -->
          <div class="notification-bell-container" id="global-notification-bell-container">
            <button type="button" class="notification-bell-btn" id="global-notification-bell-btn" onclick="toggleNotificationDropdown(event)" aria-label="Thông báo" aria-expanded="false" aria-controls="global-notification-dropdown" title="Thông báo hệ thống">
              <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9"></path>
                <path d="M13.73 21a2 2 0 0 1-3.46 0"></path>
              </svg>
              <span class="notification-badge" id="global-notification-badge" style="display:none;">0</span>
            </button>

            <!-- DROPDOWN THÔNG BÁO -->
            <div class="notification-dropdown-menu" id="global-notification-dropdown" onclick="event.stopPropagation()">
              <div class="notification-dropdown-header">
                <span class="notification-dropdown-title">Thông báo</span>
                <button type="button" class="notification-mark-all-btn" onclick="markAllNotificationsAsRead(event)">Đánh dấu tất cả đã đọc</button>
              </div>
              <div class="notification-tabs">
                <button type="button" class="notification-tab-btn active" data-scope="TatCa" onclick="switchNotificationTab('TatCa')">
                  Tất cả <span class="notification-tab-count" id="notif-tab-count-all">0</span>
                </button>
                <button type="button" class="notification-tab-btn" data-scope="TacGia" onclick="switchNotificationTab('TacGia')">
                  Tác giả <span class="notification-tab-count" id="notif-tab-count-author">0</span>
                </button>
                <button type="button" class="notification-tab-btn" data-scope="PhanBien" onclick="switchNotificationTab('PhanBien')">
                  Phản biện <span class="notification-tab-count" id="notif-tab-count-reviewer">0</span>
                </button>
              </div>
              <div class="notification-list" id="global-notification-list">
                <div class="notification-empty">Đang tải thông báo...</div>
              </div>
              <div class="notification-dropdown-footer">Nhấn vào thông báo để chuyển đến nơi xử lý</div>
            </div>
          </div>

          <!-- USER BADGE -->
          <div class="user-account">
          <button type="button" class="user-logged-badge" id="user-menu-trigger" aria-label="Menu tài khoản" aria-expanded="false" aria-controls="global-user-dropdown" onclick="toggleUserDropdown(event)">
            <span class="user-avatar-circle" style="${avatarSrc ? 'background:transparent;padding:0;overflow:hidden;border:1.5px solid #fff;' : ''}">${avatarHtml}</span>
            <span class="user-badge-info">
              <span class="user-badge-name">${safeHoTen}</span>
              <span class="user-badge-role">${safeChucVu}</span>
            </span>
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><polyline points="6 9 12 15 18 9"></polyline></svg>
          </button>

            <!-- Dropdown Menu -->
            <div class="user-dropdown-menu" id="global-user-dropdown">
              <div class="dropdown-header">
                <div class="dropdown-avatar">
                  ${avatarSrc ? `<img src="${escapeHtml(avatarSrc)}" style="width:100%;height:100%;object-fit:cover;">` : initial}
                </div>
                <div class="dropdown-identity">
                  <div class="dropdown-header-name">${safeHoTen}</div>
                  <div class="dropdown-header-email" title="${safeEmail}">${safeEmail}</div>
                </div>
              </div>
              <a href="profile.html" class="dropdown-item">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path><circle cx="12" cy="7" r="4"></circle></svg>
                Hồ sơ cá nhân
              </a>
              <a href="author.html" class="dropdown-item">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"></path><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"></path></svg>
                Bản thảo của tôi
              </a>
              ${hasReviewerRole(user) ? `
              <a href="reviewer.html" class="dropdown-item">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2"></path><rect x="8" y="2" width="8" height="4" rx="1" ry="1"></rect><path d="m9 14 2 2 4-4"></path></svg>
                Công việc phản biện
              </a>` : ''}
              <a href="change-password.html" class="dropdown-item">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect><path d="M7 11V7a5 5 0 0 1 10 0v4"></path></svg>
                Đổi mật khẩu
              </a>
              <div class="dropdown-divider"></div>
              <a href="javascript:void(0)" onclick="handleUserLogout()" class="dropdown-item logout">
                <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"></path><polyline points="16 17 21 12 16 7"></polyline><line x1="21" y1="12" x2="9" y2="12"></line></svg>
                Đăng xuất
              </a>
            </div>
          </div>
        </div>
      `;
      const activePage = location.pathname.split('/').pop() || 'index.html';
      container.querySelectorAll('.user-dropdown-menu a[href]').forEach(link => {
        const target = link.getAttribute('href');
        if (target === activePage || (activePage === 'submit-paper.html' && target === 'author.html')) {
          link.classList.add('current');
          link.setAttribute('aria-current', 'page');
        }
      });
      if (accountOpen) {
        container.querySelector('#global-user-dropdown')?.classList.add('show');
        container.querySelector('#user-menu-trigger')?.setAttribute('aria-expanded', 'true');
        if (focusedLink) [...container.querySelectorAll('.user-dropdown-menu a[href]')].find(link => link.getAttribute('href') === focusedLink)?.focus();
      }
      if (notificationsOpen) {
        container.querySelector('#global-notification-dropdown')?.classList.add('show');
        container.querySelector('#global-notification-bell-btn')?.setAttribute('aria-expanded', 'true');
        switchNotificationTab(currentNotificationScope);
      }
      // Khoi dong poll thong bao
      pollNotificationUnreadCount();
      if (!notifPollTimer) {
        notifPollTimer = setInterval(pollNotificationUnreadCount, 30000);
      }
    } else {
      // Chưa đăng nhập: Render 2 nút Trắng Đăng nhập / Đăng ký
      container.innerHTML = `
        <a href="login.html" class="login-btn">Đăng nhập</a>
        <a href="register.html" class="register-btn">Đăng ký</a>
      `;
      if (notifPollTimer) {
        clearInterval(notifPollTimer);
        notifPollTimer = null;
      }
    }
  });
}
window.renderAuthNavbar = renderAuthNavbar;
if (document.readyState !== 'loading') {
  renderAuthNavbar();
}

function toggleUserDropdown(event) {
  event.stopPropagation();
  const dropdown = document.getElementById('global-notification-dropdown');
  if (dropdown && dropdown.classList.contains('show')) {
    dropdown.classList.remove('show');
    document.getElementById('global-notification-bell-btn')?.setAttribute('aria-expanded', 'false');
  }
  const menu = document.getElementById('global-user-dropdown');
  if (menu) {
    menu.classList.toggle('show');
    document.getElementById('user-menu-trigger')?.setAttribute('aria-expanded', String(menu.classList.contains('show')));
  }
}

// Đóng dropdown khi nhấn ra ngoài
document.addEventListener('click', () => {
  const menu = document.getElementById('global-user-dropdown');
  if (menu && menu.classList.contains('show')) {
    menu.classList.remove('show');
    document.getElementById('user-menu-trigger')?.setAttribute('aria-expanded', 'false');
  }
  const notifMenu = document.getElementById('global-notification-dropdown');
  if (notifMenu && notifMenu.classList.contains('show')) {
    notifMenu.classList.remove('show');
    document.getElementById('global-notification-bell-btn')?.setAttribute('aria-expanded', 'false');
  }
});

document.addEventListener('keydown', event => {
  if (event.key !== 'Escape') return;
  const notificationMenu = document.getElementById('global-notification-dropdown');
  if (notificationMenu?.classList.contains('show')) {
    notificationMenu.classList.remove('show');
    const trigger = document.getElementById('global-notification-bell-btn');
    trigger?.setAttribute('aria-expanded', 'false'); trigger?.focus();
  }
  const menu = document.getElementById('global-user-dropdown');
  if (menu?.classList.contains('show')) {
    menu.classList.remove('show');
    const trigger = document.getElementById('user-menu-trigger');
    trigger?.setAttribute('aria-expanded', 'false');
    trigger?.focus();
  }
});

let userLogoutPromise = null;
function handleUserLogout() {
  if (userLogoutPromise) return userLogoutPromise;
  const token = localStorage.getItem('journal_token');
  document.querySelectorAll('.logout').forEach(link => link.setAttribute('aria-disabled', 'true'));
  showToast('Đang đăng xuất…', 'info');
  userLogoutPromise = (async () => {
    let serverRevoked = false, tokenRejected = false;
    try {
      if (token) {
        const res = await fetchWithTimeout(`${API_BASE}/auth/logout`, {
          method: 'POST', headers: { Authorization: `Bearer ${token}` }, timeout: 8000
        });
        serverRevoked = res.ok;
        tokenRejected = res.status === 401;
      }
    } catch (_) { /* Local logout must still work when the API is unavailable. */ }
    // Do not erase a different session established in another tab during the request.
    if (localStorage.getItem('journal_token') !== token) return { serverRevoked, sessionChanged: true };
    localStorage.removeItem('journal_token');
    localStorage.removeItem('journal_user');
    sessionStorage.clear();
    renderAuthNavbar();
    const message = !token ? 'Đã đăng xuất trên trình duyệt này.' : tokenRejected
      ? 'Phiên hiện tại đã hết hiệu lực. Đã đăng xuất trên trình duyệt này.' : serverRevoked
      ? 'Đã đăng xuất. Các phiên đăng nhập của tài khoản đã được thu hồi.'
      : 'Đã đăng xuất trên trình duyệt này. Chưa kết nối được máy chủ để thu hồi các phiên khác.';
    showToast(message, serverRevoked ? 'success' : 'warning');
    const page = window.location.pathname.toLowerCase().split('/').pop();
    const privatePages = new Set(['profile.html', 'author.html', 'submit-paper.html', 'reviewer.html',
      'reviewer-evaluation.html', 'editorial-workflow.html', 'article-workflow.html', 'change-password.html']);
    if (privatePages.has(page)) {
      sessionStorage.setItem('journal_logout_notice', message);
      window.location.href = 'index.html';
    }
    return { serverRevoked };
  })().finally(() => {
    userLogoutPromise = null;
    document.querySelectorAll('.logout').forEach(link => link.removeAttribute('aria-disabled'));
  });
  return userLogoutPromise;
}

// =============================================================================
// QUẢN LÝ VÀ ĐIỀU KHIỂN MODAL ĐỔI MẬT KHẨU TOÀN CỤC (GLOBAL PASSWORD MODAL)
// Hỗ trợ mở modal đổi mật khẩu từ bất kỳ trang nào trong toàn bộ hệ thống
// =============================================================================

function openPasswordModal() {
  window.location.href = 'change-password.html';
}

// Toast Helper
let journalToastTimer = null;
let toastScrollListener = null;

function showToast(message, typeOrIcon = 'success', duration = 4000) {
  let toast = document.getElementById('journal-global-toast');
  if (!toast) {
    toast = document.createElement('div');
    toast.id = 'journal-global-toast';
    document.body.appendChild(toast);
  }

  const ICONS = {
    success: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path><polyline points="22 4 12 14.01 9 11.01"></polyline></svg>`,
    error: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="8" x2="12" y2="12"></line><line x1="12" y1="16" x2="12.01" y2="16"></line></svg>`,
    warning: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"></path><line x1="12" y1="9" x2="12" y2="13"></line><line x1="12" y1="17" x2="12.01" y2="17"></line></svg>`,
    info: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="16" x2="12" y2="12"></line><line x1="12" y1="8" x2="12.01" y2="8"></line></svg>`
  };

  let typeClass = 'toast-success';
  let iconHtml = ICONS.success;

  if (typeof typeOrIcon === 'string') {
    if (typeOrIcon.startsWith('<svg')) {
      iconHtml = typeOrIcon;
    } else if (typeOrIcon === 'error' || typeOrIcon === 'danger') {
      typeClass = 'toast-error';
      iconHtml = ICONS.error;
    } else if (typeOrIcon === 'warning') {
      typeClass = 'toast-warning';
      iconHtml = ICONS.warning;
    } else if (typeOrIcon === 'info') {
      typeClass = 'toast-info';
      iconHtml = ICONS.info;
    } else if (typeOrIcon === 'success') {
      typeClass = 'toast-success';
      iconHtml = ICONS.success;
    }
  }

  // Đồng bộ vị trí hiển thị ngay dưới sticky navigation
  function syncToastPosition() {
    const navHost = document.querySelector('.huit-nav-shell') || document.querySelector('header.masthead') || document.getElementById('huit-header');
    if (navHost) {
      const bottom = Math.ceil(navHost.getBoundingClientRect().bottom);
      if (bottom > 0) {
        document.documentElement.style.setProperty('--huit-nav-bottom', `${bottom}px`);
      }
    }
  }
  syncToastPosition();

  if (toastScrollListener) {
    window.removeEventListener('scroll', toastScrollListener);
  }
  toastScrollListener = syncToastPosition;
  window.addEventListener('scroll', toastScrollListener, { passive: true });

  toast.className = `journal-toast ${typeClass}`;
  const lines = (message || '').toString().split('\n').map(l => l.trim()).filter(Boolean);
  let formattedMsg = '';
  if (lines.length > 1) {
    formattedMsg = `<div class="toast-title">${lines[0]}</div><div class="toast-desc">${lines.slice(1).join('<br>')}</div>`;
  } else if (lines.length === 1) {
    formattedMsg = `<div class="toast-title">${lines[0]}</div>`;
  }

  toast.innerHTML = `
    ${iconHtml}
    <div class="toast-msg">${formattedMsg}</div>
    <button type="button" class="toast-close-btn" onclick="this.parentElement.classList.remove('active')" title="Đóng">&times;</button>
  `;

  // Reflow để khởi chạy lại animation
  toast.classList.remove('active');
  void toast.offsetWidth;
  toast.classList.add('active');

  if (journalToastTimer) clearTimeout(journalToastTimer);
  if (duration > 0) {
    journalToastTimer = setTimeout(() => {
      toast.classList.remove('active');
      if (toastScrollListener) {
        window.removeEventListener('scroll', toastScrollListener);
        toastScrollListener = null;
      }
    }, duration);
  }
}

window.showToast = showToast;
window.showSuccessToast = (msg, d) => showToast(msg, 'success', d);
window.showErrorToast = (msg, d) => showToast(msg, 'error', d);
window.showWarningToast = (msg, d) => showToast(msg, 'warning', d);
window.showInfoToast = (msg, d) => showToast(msg, 'info', d);

// Modal Core Controller
function openModal(modalId) {
  const modal = document.getElementById(modalId);
  if (modal) {
    modal.classList.add('open');
    document.body.style.overflow = 'hidden';
  }
}

function closeModal(modalId) {
  const modal = document.getElementById(modalId);
  if (modal) {
    modal.classList.remove('open');
    document.body.style.overflow = '';
  }
}

// Global Modal Infrastructure
function initModals() {
  // Inject reusable modals if not present
  if (!document.getElementById('modal-auth')) {
    const authModalHtml = `
    <div id="modal-auth" class="modal-overlay">
      <div class="modal-card">
        <div class="modal-header">
          <h3 id="auth-modal-title">Cổng thông tin tài khoản</h3>
          <button type="button" class="modal-close-btn" onclick="closeModal('modal-auth')">&times;</button>
        </div>
        <div class="modal-body">
          <div class="auth-tabs">
            <button type="button" class="auth-tab-btn active" id="tab-login-btn" onclick="switchAuthTab('login')">Đăng nhập</button>
            <button type="button" class="auth-tab-btn" id="tab-register-btn" onclick="switchAuthTab('register')">Đăng ký mới</button>
          </div>
          
          <!-- FORM ĐĂNG NHẬP -->
          <form id="auth-login-form" onsubmit="handleLoginSubmit(event)">
            <div class="auth-form-group">
              <label>Email hoặc Tên đăng nhập</label>
              <input type="text" name="usernameOrEmail" required autocomplete="username" placeholder="Email hoặc tên đăng nhập">
            </div>
            <div class="auth-form-group">
              <label>Mật khẩu</label>
              <input type="password" name="password" required autocomplete="current-password" placeholder="Nhập mật khẩu">
            </div>
            <button type="submit" class="auth-submit-btn">Đăng nhập</button>
          </form>

          <!-- FORM ĐĂNG KÝ -->
          <div id="auth-register-form" style="display:none;">
            <p>Đăng ký tài khoản qua biểu mẫu đăng ký chính thức.</p>
            <a class="auth-submit-btn" href="register.html">Mở trang đăng ký</a>
          </div>
        </div>
      </div>
    </div>`;
    document.body.insertAdjacentHTML('beforeend', authModalHtml);
  }

  // Modal Trích Dẫn (Citation Modal)
  if (!document.getElementById('modal-citation')) {
    const citeModalHtml = `
    <div id="modal-citation" class="modal-overlay">
      <div class="modal-card">
        <div class="modal-header">
          <h3>Xuất thông tin trích dẫn bài báo</h3>
          <button type="button" class="modal-close-btn" onclick="closeModal('modal-citation')">&times;</button>
        </div>
        <div class="modal-body">
          <div class="citation-format-tabs">
            <button type="button" class="cite-tab-btn active" onclick="switchCiteFormat('apa')">Chuẩn APA 7th</button>
            <button type="button" class="cite-tab-btn" onclick="switchCiteFormat('bibtex')">BibTeX</button>
            <button type="button" class="cite-tab-btn" onclick="switchCiteFormat('ris')">RIS (EndNote)</button>
          </div>
          <div id="citation-content-display" class="citation-text-box"></div>
        </div>
        <div class="modal-footer">
          <button type="button" class="cite-tab-btn" onclick="copyCitation()">Sao chép vào bộ nhớ</button>
          <button type="button" class="cite-tab-btn active" onclick="downloadCitationFile()">Tải file trích dẫn</button>
        </div>
      </div>
    </div>`;
    document.body.insertAdjacentHTML('beforeend', citeModalHtml);
  }

  // Modal Thông Tin Chung (About / Ethics / Contact Modal)
  if (!document.getElementById('modal-info')) {
    const infoModalHtml = `
    <div id="modal-info" class="modal-overlay">
      <div class="modal-card" style="max-width:600px;">
        <div class="modal-header">
          <h3 id="info-modal-title">Thông tin tòa soạn</h3>
          <button type="button" class="modal-close-btn" onclick="closeModal('modal-info')">&times;</button>
        </div>
        <div class="modal-body policy-content" id="info-modal-body">
        </div>
        <div class="modal-footer">
          <button type="button" class="auth-submit-btn" style="margin:0;width:auto;padding:8px 18px;" onclick="closeModal('modal-info')">Đã hiểu</button>
        </div>
      </div>
    </div>`;
    document.body.insertAdjacentHTML('beforeend', infoModalHtml);
  }

  // Close when clicking outside modal card
  document.querySelectorAll('.modal-overlay').forEach(modal => {
    modal.addEventListener('click', (e) => {
      if (e.target === modal) {
        closeModal(modal.id);
      }
    });
  });
}

// Auth Handlers
function switchAuthTab(tab) {
  const loginBtn = document.getElementById('tab-login-btn');
  const regBtn = document.getElementById('tab-register-btn');
  const loginForm = document.getElementById('auth-login-form');
  const regForm = document.getElementById('auth-register-form');
  const title = document.getElementById('auth-modal-title');

  if (tab === 'login') {
    loginBtn.classList.add('active');
    regBtn.classList.remove('active');
    loginForm.style.display = 'block';
    regForm.style.display = 'none';
    title.innerText = 'Đăng nhập hệ thống tòa soạn';
  } else {
    loginBtn.classList.remove('active');
    regBtn.classList.add('active');
    loginForm.style.display = 'none';
    regForm.style.display = 'block';
    title.innerText = 'Đăng ký tài khoản tác giả / bạn đọc';
  }
}

async function handleLoginSubmit(e) {
  e.preventDefault();
  const form = e.currentTarget;
  const usernameOrEmail = form.elements.usernameOrEmail?.value.trim();
  const password = form.elements.password?.value;
  const submitButton = form.querySelector('button[type="submit"]');
  if (!usernameOrEmail || !password) return;

  if (submitButton) {
    submitButton.disabled = true;
    submitButton.textContent = 'Đang xác thực...';
  }
  try {
    const result = await apiLogin(usernameOrEmail, password);
    if (!result?.success || !result.token || !result.user) {
      showToast(result?.message || 'Không thể xác thực tài khoản.', 'error');
      return;
    }
    localStorage.setItem('journal_token', result.token);
    const user = {
      isLoggedIn: true,
      ...result.user,
      chucVu: Array.isArray(result.user.vaiTros) && result.user.vaiTros.length
        ? result.user.vaiTros.join(', ')
        : 'Tác giả'
    };
    setCurrentUser(user);
    closeModal('modal-auth');
    showToast(`Đăng nhập thành công. Xin chào ${result.user.hoTen || result.user.email || ''}.`, 'success');
    setTimeout(() => { window.location.href = getDefaultConsolePath(user); }, 600);
  } finally {
    if (submitButton) {
      submitButton.disabled = false;
      submitButton.textContent = 'Đăng nhập';
    }
  }
}

function initAuthTriggers() {
  document.querySelectorAll('a[href="#login"]').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      switchAuthTab('login');
      openModal('modal-auth');
    });
  });

  document.querySelectorAll('a[href="#register"]').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      switchAuthTab('register');
      openModal('modal-auth');
    });
  });
}

// Citation Logic
function getPublicDoi(value, verified) {
  if (verified !== true) return '';
  const doi = String(value || '').trim().replace(/^https?:\/\/(?:dx\.)?doi\.org\//i, '');
  return /^10\.\d{4,9}\/[^\s<>"'{}]+$/.test(doi) ? doi : '';
}
const citations = {
  apa: '',
  bibtex: '',
  ris: ''
};

function generateArticleCitations(art) {
  if (!art) return;
  const authorNames = (art.tacGias && art.tacGias.length > 0)
    ? art.tacGias.map(t => t.hoTen).join(', ')
    : (art.tacGiaChinh || '');
  const year = art.nam || (art.ngayPhatHanh ? new Date(art.ngayPhatHanh).getFullYear() : 'n.d.');
  const vol = art.tap ? String(art.tap) : '';
  const no = art.so ? String(art.so) : '';
  const pages = art.trangBatDau && art.trangKetThuc ? `${art.trangBatDau}–${art.trangKetThuc}` : '';
  const doi = getPublicDoi(art.maDOI, art.doiVerified);
  const doiStr = doi ? ` https://doi.org/${doi}` : '';
  const journalName = art.tenSoTapChi && art.tenSoTapChi.includes('Yersin')
    ? 'Tạp chí Khoa học Yersin'
    : 'Tạp chí Khoa học Đại học Công Thương';
  const volumeIssue = `${vol ? `, ${vol}` : ''}${no ? `(${no})` : ''}`;
  const pagePart = pages ? `, ${pages}` : '';
  const authorBib = authorNames.replace(/,/g, ' and');
  const citationAuthors = authorNames || 'Chưa có thông tin tác giả';

  citations.apa = `${citationAuthors} (${year}). ${art.tieuDe}. ${journalName}${volumeIssue}${pagePart}.${doiStr}`;
  citations.bibtex = `@article{article_${art.maBaiBao || 'unknown'}${art.nam ? `_${art.nam}` : ''},
  title={${art.tieuDe}},
  ${authorNames ? `author={${authorBib}},` : ''}
  journal={${journalName}},
  ${vol ? `volume={${vol}},` : ''}
  ${no ? `number={${no}},` : ''}
  ${pages ? `pages={${pages.replace('–', '--')}},` : ''}
  ${art.nam ? `year={${art.nam}},` : ''}
  ${doi ? `doi={${doi}}` : ''}
}`;
  citations.ris = `TY  - JOUR
TI  - ${art.tieuDe}
${(art.tacGias && art.tacGias.length > 0 ? art.tacGias : (art.tacGiaChinh ? [{hoTen: art.tacGiaChinh}] : [])).map(t => `AU  - ${t.hoTen}`).join('\n')}
JO  - ${journalName}
${vol ? `VL  - ${vol}\n` : ''}${no ? `IS  - ${no}\n` : ''}${art.trangBatDau ? `SP  - ${art.trangBatDau}\n` : ''}${art.trangKetThuc ? `EP  - ${art.trangKetThuc}\n` : ''}${art.nam ? `PY  - ${art.nam}\n` : ''}${doi ? `DO  - ${doi}\n` : ''}
ER  - `;
}

let currentCiteFormat = 'apa';

function switchCiteFormat(format) {
  currentCiteFormat = format;
  document.querySelectorAll('.cite-tab-btn').forEach(b => b.classList.remove('active'));
  if (event && event.target) {
    event.target.classList.add('active');
  }
  const display = document.getElementById('citation-content-display');
  if (display) {
    display.textContent = citations[format] || 'Đang cập nhật trích dẫn...';
  }
}

function copyCitation() {
  const text = citations[currentCiteFormat];
  if (!text) {
    showToast('Chưa có thông tin trích dẫn.');
    return;
  }
  navigator.clipboard.writeText(text).then(() => {
    showToast('Đã sao chép trích dẫn vào bộ nhớ tạm (Clipboard)!');
  }).catch(() => {
    showToast('Đã chọn toàn bộ trích dẫn, vui lòng nhấn Ctrl+C để sao chép.');
  });
}

function downloadCitationFile() {
  const ext = currentCiteFormat === 'bibtex' ? 'bib' : (currentCiteFormat === 'ris' ? 'ris' : 'txt');
  const text = citations[currentCiteFormat] || '';
  const blob = new Blob([text], { type: 'text/plain;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = `citation.${ext}`;
  document.body.appendChild(a);
  a.click();
  document.body.removeChild(a);
  URL.revokeObjectURL(url);
  showToast(`Đã tải xuống file trích dẫn (.${ext})!`);
}

function initCitationTriggers() {
  document.querySelectorAll('.btn-cite, a[href="#cite"]').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      const display = document.getElementById('citation-content-display');
      if (display) {
        display.textContent = citations.apa || 'Đang nạp trích dẫn từ bài báo khoa học...';
      }
      openModal('modal-citation');
    });
  });
}

// Download PDF: Chỉ chặn nếu liên kết chưa có PDF thành phẩm (href="#download-pdf" hoặc "#")
function initDownloadTriggers() {
  document.querySelectorAll('.btn-download-pdf, a[href="#download-pdf"]').forEach(btn => {
    const href = btn.getAttribute('href');
    if (!href || href === '#' || href === '#download-pdf' || href.startsWith('javascript:')) {
      btn.addEventListener('click', (e) => {
        const currentHref = btn.getAttribute('href');
        if (!currentHref || currentHref === '#' || currentHref === '#download-pdf' || currentHref.startsWith('javascript:')) {
          e.preventDefault();
          showToast('Bài báo này hiện đang trong quá trình chế bản, chưa phát hành file PDF chính thức.');
        }
      });
    }
  });
}

// Info & Policy Dialogs
const infoContents = {
  about: {
    title: 'Về Tạp chí Khoa học Đại học Công Thương',
    html: `
      <h4>Tôn chỉ & Mục đích</h4>
      <p>Tạp chí Khoa học Đại học Công Thương (Huit Journal of Science) là ấn phẩm học thuật chính thức trực thuộc Trường Đại học Công Thương TP. Hồ Chí Minh, hoạt động theo Giấy phép số 53/GP-BTTTT do Bộ Thông tin và Truyền thông cấp. Chỉ số chuẩn quốc tế: <strong>p-ISSN 3030-4113</strong> (bản in) và <strong>e-ISSN 3030-413X</strong> (bản điện tử Open Access). Tạp chí là diễn đàn công bố các kết quả nghiên cứu khoa học nguyên gốc và các giải pháp công nghệ tiên tiến.</p>
      <h4>Ban lãnh đạo Tòa soạn</h4>
      <p><strong>Tổng biên tập:</strong> TS. Bùi Hồng Đăng (Chủ tịch Hội đồng trường)</p>
      <p><strong>Chủ tịch Hội đồng biên tập:</strong> PGS. TS. Nguyễn Xuân Hoàn (Hiệu trưởng nhà trường)</p>
      <p><strong>Văn phòng Tòa soạn:</strong> Phòng C101, Tòa nhà C, 140 Lê Trọng Tấn, Phường Tây Thạnh, TP.HCM</p>
      <h4>Chỉ số xuất bản & Định danh</h4>
      <p>Tạp chí được lập chỉ mục tại Google Scholar, Vietnam Citation Index (VCI) và được cấp mã định danh số DOI bởi CrossRef.</p>
    `
  },
  ethics: {
    title: 'Quy định Đạo đức Xuất bản & Liêm chính Học thuật',
    html: `
      <h4>Cam kết không trùng lặp (Anti-Plagiarism)</h4>
      <p>Tòa soạn sử dụng công cụ kiểm tra trùng lặp và ghi nhận báo cáo trong hồ sơ sơ duyệt. Ngưỡng kiểm tra hiện áp dụng trong hệ thống là tổng tỷ lệ không quá 20% và từng nguồn không quá 5%; hồ sơ vượt ngưỡng cần được xem xét và ghi nhận lý do nếu phê duyệt ngoại lệ.</p>
      <h4>Quy trình phản biện kín 2 chiều (Double-Blind Peer Review)</h4>
      <p>Bản thảo sau sơ duyệt được chuẩn bị bản ẩn danh để gửi chuyên gia độc lập cùng chuyên ngành. Quy trình phản biện bắt đầu khi có ít nhất hai chuyên gia cùng vòng nhận lời; thời hạn thực hiện được ghi trong từng phân công.</p>
      <h4>Xung đột lợi ích & Bản quyền</h4>
      <p>Tác giả phải công khai mọi xung đột lợi ích tiềm ẩn (tài trợ tài chính, quan hệ thương mại). Các bài báo sau xuất bản được phân phối theo giấy phép Quốc tế Creative Commons Ghi nhận công của tác giả - Phi thương mại 4.0 (CC BY-NC 4.0).</p>
    `
  },
  contact: {
    title: 'Thông tin liên hệ Tòa soạn HUIT Journal',
    html: `
      <h4>Văn phòng Tòa soạn Tạp chí Khoa học Đại học Công Thương</h4>
      <p><strong>Địa chỉ:</strong> 140 Lê Trọng Tấn, Phường Tây Thạnh, Thành phố Hồ Chí Minh</p>
      <p><strong>Văn phòng:</strong> Phòng C101, Tòa nhà C, Trường ĐH Công Thương TP.HCM</p>
      <p><strong>Điện thoại:</strong> 028.38163318 - ext.112</p>
      <p><strong>Email tiếp nhận bản thảo:</strong> journal@huit.edu.vn</p>
      <p><strong>Cổng thông tin trực tuyến:</strong> https://huitjournal.vn | https://journal.huit.edu.vn</p>
      <p><strong>Tổng biên tập:</strong> TS. Bùi Hồng Đăng</p>
    `
  },
  guidelines: {
    title: 'Thể lệ & Quy trình nộp bài',
    html: `
      <h4>Quy cách bản thảo</h4>
      <p>Chuẩn bị bản thảo theo mẫu BM-01, kiểm tra phông chữ, lề trang, bảng và hình trước khi gửi. Biểu mẫu nộp bài tiếp nhận Word hoặc PDF và hiển thị giới hạn dung lượng cho từng loại file.</p>
      <h4>Cấu trúc bài báo chuẩn IMRAD</h4>
      <p><strong>01. Tiêu đề & Tóm tắt:</strong> Đầy đủ cả tiếng Việt và tiếng Anh (150 – 250 từ) kèm 4 – 6 từ khóa.</p>
      <p><strong>02. Mở đầu (Introduction):</strong> Đặt vấn đề và tổng quan tài liệu nghiên cứu.</p>
      <p><strong>03. Phương pháp (Methods):</strong> Mô tả chi tiết phương pháp tiếp cận, thuật toán hoặc thiết kế thực nghiệm.</p>
      <p><strong>04. Kết quả & Thảo luận (Results & Discussion):</strong> Số liệu, bảng biểu minh họa rõ ràng.</p>
      <p><strong>05. Kết luận (Conclusion):</strong> Tóm lược đóng góp và hướng phát triển.</p>
      <p><strong>06. Tài liệu tham khảo:</strong> Thống nhất theo mẫu và yêu cầu chuyên ngành; đối chiếu nguồn trích dẫn với danh mục tài liệu.</p>
    `
  }
};

function openInfoModal(type) {
  const content = infoContents[type] || infoContents.about;
  document.getElementById('info-modal-title').innerText = content.title;
  document.getElementById('info-modal-body').innerHTML = content.html;
  openModal('modal-info');
}

function initInfoTriggers() {
  // Cho phép tất cả các thẻ <a> điều hướng tự nhiên đến trang riêng (.html),
  // không chặn sự kiện (e.preventDefault) để tránh tình trạng bật popup modal gây ức chế người dùng.
  document.querySelectorAll('button[data-info-modal]').forEach(btn => {
    btn.addEventListener('click', (e) => {
      e.preventDefault();
      const type = btn.getAttribute('data-info-modal');
      openInfoModal(type);
    });
  });
}

// Newsletter
function initNewsletterTriggers() {
  document.querySelectorAll('.newsletter-box button').forEach(btn => {
    btn.addEventListener('click', () => {
      const input = btn.parentElement.querySelector('input');
      if (input && input.value.trim() && input.checkValidity()) {
        showToast('Chức năng nhận bản tin chưa kết nối với máy chủ; email chưa được đăng ký.', 'warning', 6000);
      } else {
        showToast('Vui lòng nhập địa chỉ email hợp lệ trước khi bấm đăng ký.', 'warning');
      }
    });
  });
}

// Search & Archives Filter
function initSearchTriggers() {
  const archivesInput = document.getElementById('archivesSearchInput');
  if (archivesInput) {
    archivesInput.addEventListener('keydown', (e) => {
      if (e.key === 'Enter') {
        handleArchivesSearch();
      }
    });

    // Tự động kiểm tra tham số URL query nếu có (ví dụ archives.html?q=AI)
    const urlParams = new URLSearchParams(window.location.search);
    const queryParam = urlParams.get('q');
    if (queryParam) {
      archivesInput.value = queryParam;
      handleArchivesSearch();
    }
  }
}

// Xử lý tìm kiếm trong trang Kho lưu trữ
function handleArchivesSearch() {
  const input = document.getElementById('archivesSearchInput');
  if (!input) return;
  const keyword = input.value.trim().toLowerCase();
  const issueCards = document.querySelectorAll('.issue-card-large');
  
  if (!keyword) {
    // Hiển thị lại toàn bộ ấn phẩm
    issueCards.forEach(card => card.style.display = 'grid');
    showToast('Đang hiển thị toàn bộ ấn phẩm trong kho lưu trữ.');
    return;
  }

  let matchCount = 0;
  issueCards.forEach(card => {
    const text = card.textContent.toLowerCase();
    if (text.includes(keyword)) {
      card.style.display = 'grid';
      matchCount++;
    } else {
      card.style.display = 'none';
    }
  });

  if (matchCount > 0) {
    showToast(`Tìm thấy ${matchCount} số ấn phẩm / chuyên đề phù hợp với "${input.value.trim()}".`);
  } else {
    showToast(`Không tìm thấy kết quả phù hợp với từ khóa "${input.value.trim()}".`);
  }
}
