using System;
using System.Collections.Generic;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public static class AdminDashboardService
    {
        public static List<RoleDistributionItem> GetRoles()
        {
            var apiItems = JournalApiClient.Read<List<RoleDistributionItem>>("/api/desktop-admin/dashboard/role-distribution");
            if (apiItems != null) return apiItems;
            return new();
        }

        public static List<RecentHistoryItem> GetRecentHistory()
        {
            var apiItems = JournalApiClient.Read<List<RecentHistoryItem>>("/api/desktop-admin/dashboard/recent-history");
            if (apiItems != null) return apiItems;
            return new();
        }
    }
}
