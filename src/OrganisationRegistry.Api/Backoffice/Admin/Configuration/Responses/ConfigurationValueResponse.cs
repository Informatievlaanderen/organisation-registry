namespace OrganisationRegistry.Api.Backoffice.Admin.Configuration.Responses;

using OrganisationRegistry.Configuration.Database;

public sealed record ConfigurationValueResponse(string Key, string Description, string Value)
{
    public ConfigurationValueResponse(ConfigurationValue projectionItem)
        : this(projectionItem.Key, projectionItem.Description, projectionItem.Value)
    {
    }
}
