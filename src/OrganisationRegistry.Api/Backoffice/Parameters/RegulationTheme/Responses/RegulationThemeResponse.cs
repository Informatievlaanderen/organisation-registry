namespace OrganisationRegistry.Api.Backoffice.Parameters.RegulationTheme.Responses;

using System;
using OrganisationRegistry.SqlServer.RegulationTheme;

public sealed record RegulationThemeResponse(Guid Id, string Name)
{
    public RegulationThemeResponse(RegulationThemeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
