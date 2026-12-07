namespace OrganisationRegistry.Api.Backoffice.Parameters.RegulationSubTheme.Responses;

using System;
using OrganisationRegistry.SqlServer.RegulationSubTheme;

public sealed record RegulationSubThemeResponse(Guid Id, string Name, Guid RegulationThemeId, string RegulationThemeName)
{
    public RegulationSubThemeResponse(RegulationSubThemeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.RegulationThemeId, projectionItem.RegulationThemeName)
    {
    }
}
