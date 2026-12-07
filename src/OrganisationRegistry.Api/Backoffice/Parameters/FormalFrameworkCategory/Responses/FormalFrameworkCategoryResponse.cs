namespace OrganisationRegistry.Api.Backoffice.Parameters.FormalFrameworkCategory.Responses;

using System;
using OrganisationRegistry.SqlServer.FormalFrameworkCategory;

public sealed record FormalFrameworkCategoryResponse(Guid Id, string Name)
{
    public FormalFrameworkCategoryResponse(FormalFrameworkCategoryListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name)
    {
    }
}
