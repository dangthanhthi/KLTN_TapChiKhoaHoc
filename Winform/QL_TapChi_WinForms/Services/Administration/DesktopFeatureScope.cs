namespace QL_TapChi_WinForms.Services;

// Desktop presentation/read scope only. Server workflow permissions and stored
// evidence remain authoritative, including holds on existing articles.
internal static class DesktopFeatureScope
{
    internal static bool ExtendedEditorialWorkflows => HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows;
    internal static bool IncludesCapability(string capability) => ExtendedEditorialWorkflows
        || capability is not ("withdrawalDossierVersion" or "concernIntakeVersion"
            or "concernResolutionVersion" or "publicationAmendmentVersion");
}
