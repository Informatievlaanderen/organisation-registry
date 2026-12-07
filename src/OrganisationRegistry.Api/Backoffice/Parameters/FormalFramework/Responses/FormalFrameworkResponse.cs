namespace OrganisationRegistry.Api.Backoffice.Parameters.FormalFramework.Responses;

using System;
using OrganisationRegistry.SqlServer.FormalFramework;

public sealed record FormalFrameworkResponse(Guid Id, string Name, string Code, Guid FormalFrameworkCategoryId, string FormalFrameworkCategoryName)
{
    public FormalFrameworkResponse(FormalFrameworkListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.Code, projectionItem.FormalFrameworkCategoryId, projectionItem.FormalFrameworkCategoryName)
    {
    }
}
