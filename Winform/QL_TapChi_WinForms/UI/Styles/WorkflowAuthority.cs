namespace QL_TapChi_WinForms.UI.Styles;

// Resolve the responsible account from current source data; never use list order.
internal static class WorkflowAuthority
{
    internal static int Resolve(IEnumerable<int> eligibleIds, int assignedId)
    {
        var ids = eligibleIds.ToArray();
        if (ids.Any(id => id <= 0) || ids.Distinct().Count() != ids.Length) return 0;
        if (assignedId > 0) return ids.Contains(assignedId) ? assignedId : 0;
        return ids.Length == 1 ? ids[0] : 0;
    }
}
