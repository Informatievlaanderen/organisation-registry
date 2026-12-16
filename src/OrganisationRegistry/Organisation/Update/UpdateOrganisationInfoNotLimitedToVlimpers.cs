namespace OrganisationRegistry.Organisation;

using System.Collections.Generic;
using Purpose;

[System.Obsolete("Use UpdateOrganisationInfo instead: its handler applies only the fields the user may edit (OrganisationInfoPolicy). No longer sent by the API; kept until retired.")]
public class UpdateOrganisationInfoNotLimitedToVlimpers : BaseCommand<OrganisationId>
{
    public OrganisationId OrganisationId
        => Id;

    public string? Description { get; }
    public List<PurposeId> Purposes { get; }
    public bool ShowOnVlaamseOverheidSites { get; }


    public UpdateOrganisationInfoNotLimitedToVlimpers(
        OrganisationId organisationId,
        string? bodyDescription,
        List<PurposeId> purposes,
        bool bodyShowOnVlaamseOverheidSites)
    {
        Id = organisationId;
        Description = bodyDescription;
        Purposes = purposes;
        ShowOnVlaamseOverheidSites = bodyShowOnVlaamseOverheidSites;
    }
}
