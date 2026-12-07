namespace OrganisationRegistry.Api.Backoffice.Organisation.Regulation.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationRegulationResponse(Guid OrganisationRegulationId, Guid OrganisationId, Guid? RegulationThemeId, string? RegulationThemeName, Guid? RegulationSubThemeId, string? RegulationSubThemeName, string Name, DateTime? Date, string? Url, string? WorkRulesUrl, string? Description, string? DescriptionRendered, DateTime? ValidFrom, DateTime? ValidTo)
{
    public OrganisationRegulationResponse(OrganisationRegulationListItem projectionItem)
        : this(projectionItem.OrganisationRegulationId, projectionItem.OrganisationId, projectionItem.RegulationThemeId, projectionItem.RegulationThemeName, projectionItem.RegulationSubThemeId, projectionItem.RegulationSubThemeName, projectionItem.Name, projectionItem.Date, projectionItem.Url, projectionItem.WorkRulesUrl, projectionItem.Description, projectionItem.DescriptionRendered, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
