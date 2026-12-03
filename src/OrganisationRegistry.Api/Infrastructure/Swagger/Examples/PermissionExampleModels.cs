namespace OrganisationRegistry.Api.Infrastructure.Swagger.Examples;

using System;

// Example-only models that mirror the payload of the list endpoints that return permissions.
// The real result types have read-only properties and no parameterless constructor, which the XML
// serializer used for the application/xml and text/xml examples cannot write.

public class ResourceSelectPermissionsExample
{
    public bool CanSelect { get; set; }
}

public class ResourceEditPermissionsExample
{
    public bool CanEdit { get; set; }
}

public class ResourceEditAndDeletePermissionsExample
{
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class CapacityListItemExample
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRemoved { get; set; }
    public ResourceSelectPermissionsExample Permissions { get; set; } = new();
}

public class FormalFrameworkListItemExample
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FormalFrameworkCategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ResourceSelectPermissionsExample Permissions { get; set; } = new();
}

public class KeyTypeListItemExample
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsRemoved { get; set; }
    public bool UserPermitted { get; set; }
    public ResourceSelectPermissionsExample Permissions { get; set; } = new();
}

public class LabelTypeListItemExample
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool UserPermitted { get; set; }
    public ResourceSelectPermissionsExample Permissions { get; set; } = new();
}

public class OrganisationClassificationTypeListItemExample
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool UserPermitted { get; set; }
    public ResourceSelectPermissionsExample Permissions { get; set; } = new();
}

public class OrganisationListItemExample
{
    public Guid Id { get; set; }
    public string OvoNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? ParentOrganisationOvoNumber { get; set; }
    public string? ParentOrganisation { get; set; }
    public Guid? ParentOrganisationId { get; set; }
    public bool CanSelect { get; set; }
}

public class OrganisationCapacityItemExample
{
    public Guid OrganisationCapacityId { get; set; }
    public string CapacityName { get; set; } = string.Empty;
    public string? FunctionName { get; set; }
    public Guid? PersonId { get; set; }
    public string? PersonName { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsEditable { get; set; }
    public ResourceEditAndDeletePermissionsExample Permissions { get; set; } = new();
}

public class OrganisationFormalFrameworkItemExample
{
    public Guid OrganisationFormalFrameworkId { get; set; }
    public Guid FormalFrameworkId { get; set; }
    public string? FormalFrameworkName { get; set; }
    public Guid ParentOrganisationId { get; set; }
    public string? ParentOrganisationName { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsEditable { get; set; }
    public ResourceEditAndDeletePermissionsExample Permissions { get; set; } = new();
}

public class OrganisationKeyItemExample
{
    public Guid OrganisationKeyId { get; set; }
    public string KeyTypeName { get; set; } = string.Empty;
    public string KeyValue { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsEditable { get; set; }
    public bool CanEdit { get; set; }
    public ResourceEditPermissionsExample Permissions { get; set; } = new();
}

public class OrganisationLabelItemExample
{
    public Guid OrganisationLabelId { get; set; }
    public string LabelTypeName { get; set; } = string.Empty;
    public string LabelValue { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsEditable { get; set; }
    public ResourceEditPermissionsExample Permissions { get; set; } = new();
}

public class OrganisationOrganisationClassificationItemExample
{
    public Guid OrganisationOrganisationClassificationId { get; set; }
    public string OrganisationClassificationTypeName { get; set; } = string.Empty;
    public string OrganisationClassificationName { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsEditable { get; set; }
    public ResourceEditPermissionsExample Permissions { get; set; } = new();
}
