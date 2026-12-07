namespace OrganisationRegistry.Api.Backoffice.Parameters.LabelType.Responses;

using System;
using OrganisationRegistry.SqlServer.LabelType;

public sealed record LabelTypeResponse(Guid Id, string Name)
{
    public LabelTypeResponse(LabelTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
