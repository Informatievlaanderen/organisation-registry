namespace OrganisationRegistry.Api.Backoffice.Parameters.BodyClassificationType.Responses;

using System;
using OrganisationRegistry.SqlServer.BodyClassificationType;

public sealed record BodyClassificationTypeResponse(Guid Id, string Name)
{
    public BodyClassificationTypeResponse(BodyClassificationTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
