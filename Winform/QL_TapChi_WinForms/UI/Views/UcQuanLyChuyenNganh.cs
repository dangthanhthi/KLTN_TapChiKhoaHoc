using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLyChuyenNganh : UserControl
    {
        private int _selectedId = 0;
        private bool _isCreatingNew = false;
        private bool _isLoadingCategories = false;
        private List<ChuyenNganh> _allCategories = new();
        private bool _userCustomizedSplitter = false;
        private readonly ToolTip _toolTip = new();
        private Label _badgeReadOnly = null!;
        private string _origTen = "";
        private string _origMoTa = "";

        public bool HasUnsavedChanges => _isCreatingNew
            ? (!string.IsNullOrWhiteSpace(txtTen.Text) || !string.IsNullOrWhiteSpace(txtMoTa.Text))
            : (_selectedId > 0 && (txtTen.Text.Trim() != _origTen.Trim() || txtMoTa.Text.Trim() != _origMoTa.Trim()));

        public bool IsEditAllowed => CanWriteCategory && SelectedCategory != null;
        public bool IsDeleteAllowed => CanWriteCategory && SelectedCategory is { SoBaiBao: 0 } && !HasUnsavedChanges;
        public bool IsAddAllowed => CanWriteCategory;

        public UcQuanLyChuyenNganh()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            _badgeReadOnly = lblBadgeReadOnly;
            SetupCustomEvents();
            ConfigureLayout();
            ConfigureReceivedCategory();
            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                AuthService.OnRoleModeChanged += ApplyPermissions;
            }
        }

        private void SetupCustomEvents()
        {
            pnlToolbar.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            pnlGridBox.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlGridBox.Width - 1, pnlGridBox.Height - 1);
            };

            pnlRightEditor.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlRightEditor.Width - 1, pnlRightEditor.Height - 1);
            };

            pnlNotice.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.Sky200);
                e.Graphics.DrawRectangle(p, 0, 0, pnlNotice.Width - 1, pnlNotice.Height - 1);
            };


            splitter.SplitterMoved += (s, e) =>
            {
                if (Control.MouseButtons == MouseButtons.Left) _userCustomizedSplitter = true;
                ArrangeReceivedCategory();
            };

            pnlBody.Resize += (s, e) => BalanceLayout();
            this.Resize += (s, e) => BalanceLayout();

            if (txtSearch != null)
            {
                txtSearch.TextChanged += (s, e) => RenderCategories(_selectedId);
            }

            if (btnResetFilter != null)
            {
                btnResetFilter.Click += (s, e) =>
                {
                    if (txtSearch != null && !string.IsNullOrEmpty(txtSearch.Text))
                    {
                        txtSearch.Text = string.Empty;
                        RenderCategories(_selectedId);
                    }
                };
            }

            btnAdd.Click += (s, e) => StartCreateNewCategory();
            btnRefresh.Click += (s, e) => LoadData();
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;

            btnCancel.Click += (s, e) =>
            {
                if (_isCreatingNew)
                {
                    ResetForm();
                }
                else if (_selectedId > 0 && SelectedCategory != null)
                {
                    txtTen.Text = _origTen;
                    txtMoTa.Text = _origMoTa;
                }
                else
                {
                    ResetForm();
                }
            };

            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;

            ApplyPermissions();
        }

        private void BalanceLayout()
        {
            bool canEdit = AuthService.IsActingAsEIC();
            pnlRightEditor.Visible = canEdit;
            splitter.Visible = canEdit;
            pnlGridContainer.Padding = canEdit ? new Padding(0, 0, Px(6), 0) : new Padding(0);

            if (canEdit && pnlBody.Width > 0)
            {
                int targetRightWidth = Math.Max(Px(340), Math.Min(Px(440), (int)(pnlBody.Width * 0.36)));
                if (!_userCustomizedSplitter && Math.Abs(pnlRightEditor.Width - targetRightWidth) > 10)
                {
                    pnlRightEditor.Width = targetRightWidth;
                }
            }
            ArrangeReceivedCategory();
        }

        public void ApplyPermissions() => ApplyReceivedCategoryPermissions();

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!RecreatingHandle) ReleaseCategorySubscriptions();
            base.OnHandleDestroyed(e);
        }

        private void ApplyLanguage() => ApplyReceivedCategoryLanguage();

        public void LoadData() => _ = LoadDataAsync();
        private void RenderCategories(int targetSelectedId = -1) => RenderReceivedCategories(targetSelectedId);
        private void DgvCategories_SelectionChanged(object? sender, EventArgs e) => ScheduleReceivedCategorySelection();
        private void StartCreateNewCategory() => StartReceivedCategory();
        private void ResetForm() => ResetReceivedCategory();

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!CanWriteCategory || (!_isCreatingNew && SelectedCategory == null)) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (!AuthService.IsActingAsEIC())
            {
                MessageBox.Show(
                    isEn ? "Adding and updating subject areas is restricted to the Editor-in-Chief." : "Quyền thêm và cập nhật danh mục chuyên ngành chỉ dành cho Tổng biên tập.",
                    isEn ? "Access Denied" : "Từ chối quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                _categoryNameValidation.Text=isEn?"Enter the subject area name.":"Nhập tên chuyên ngành.";
                _categoryNameValidation.Visible=true;ArrangeReceivedCategory();pnlEditorContent.ScrollControlIntoView(_categoryNameValidation);
                txtTen.Focus();
                return;
            }

            var cn = new ChuyenNganh
            {
                MaChuyenNganh = _isCreatingNew ? 0 : _selectedId,
                TenChuyenNganh = txtTen.Text.Trim(),
                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim()
            };

            bool ok = ChuyenNganhService.SaveChuyenNganh(cn, out string? err);
            if (!CategorySourceCurrent) return;
            if (ok)
            {
                string successMsg = _isCreatingNew
                    ? (isEn ? "Subject area added successfully!" : "Thêm chuyên ngành thành công!")
                    : (isEn ? "Subject area updated successfully!" : "Cập nhật chuyên ngành thành công!");
                MessageBox.Show(
                    successMsg,
                    isEn ? "Success" : "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                _isCreatingNew = false;
                _selectedId = cn.MaChuyenNganh;
                _origTen = cn.TenChuyenNganh; _origMoTa = cn.MoTa ?? "";
                txtTen.Text = _origTen; txtMoTa.Text = _origMoTa;
                LoadData();
            }
            else
            {
                MessageBox.Show(
                    isEn ? "Error saving subject area: " + err : "Lỗi khi lưu chuyên ngành: " + err,
                    isEn ? "Error" : "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!IsDeleteAllowed) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (!AuthService.IsActingAsEIC())
            {
                MessageBox.Show(
                    isEn ? "Deleting subject areas is restricted to the Editor-in-Chief." : "Quyền xóa danh mục chuyên ngành chỉ dành cho Tổng biên tập.",
                    isEn ? "Access Denied" : "Từ chối quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_selectedId == 0)
            {
                MessageBox.Show(
                    isEn ? "Please select a subject area to delete!" : "Vui lòng chọn chuyên ngành cần xóa!",
                    isEn ? "Notification" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string confirmMsg = isEn
                ? $"Are you sure you want to delete subject area '{SelectedCategory?.TenChuyenNganh}'?\nThis action cannot be undone if there are no data constraints."
                : $"Bạn có chắc chắn muốn xóa chuyên ngành '{SelectedCategory?.TenChuyenNganh}'?\nThao tác này không thể hoàn tác.";

            var res = MessageBox.Show(
                confirmMsg,
                isEn ? "Confirm Delete" : "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                bool ok = ChuyenNganhService.DeleteChuyenNganh(_selectedId, out string? err);
                if (ok)
                {
                    MessageBox.Show(
                        isEn ? "Subject area deleted successfully!" : "Xóa chuyên ngành thành công!",
                        isEn ? "Success" : "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ResetForm();
                    LoadData();
                }
                else
                {
                    MessageBox.Show(
                        err ?? (isEn ? "Cannot delete subject area." : "Không thể xóa chuyên ngành."),
                        isEn ? "Cannot Delete" : "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                }
            }
        }
    }
}
