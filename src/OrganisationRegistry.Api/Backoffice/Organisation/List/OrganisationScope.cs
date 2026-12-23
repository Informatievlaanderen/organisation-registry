namespace OrganisationRegistry.Api.Backoffice.Organisation.List;

using System.Linq;
using OrganisationRegistry.Infrastructure.Authorization;

public static class OrganisationScope
{
    /// <summary>
    /// Whether an "authorized only" organisation list is limited to the user's own organisations.
    /// Only users with explicit organisation restrictions (e.g. DecentraalBeheerder) are limited;
    /// AlgemeenBeheerder/Developer (unrestricted CanManageOrganisation) never are, and users without
    /// restrictions see everything and rely on the per-item CanSelect.
    /// </summary>
    public static bool LimitsAuthorizedOnlyLists(IUser user)
        => !user.HasPermission(Permission.CanManageOrganisation) && user.OrganisationIds.Any();
}
