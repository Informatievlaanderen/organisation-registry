namespace OrganisationRegistry.Api.Backoffice.Organisation.Key;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Infrastructure.Search;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Sorting;
using SqlServer.Infrastructure;
using SqlServer.Organisation;

public class OrganisationKeyListQueryResult
{
    public Guid OrganisationKeyId { get; }
    public string KeyTypeName { get; }
    public string KeyValue { get; }
    public DateTime? ValidFrom { get; }
    public DateTime? ValidTo { get; }
    public bool IsActive { get; }

    /// <summary>Obsolete: always equal to <c>permissions.canEdit</c>. Use <c>permissions</c> instead.</summary>
    [Obsolete("Use Permissions.CanEdit instead.")]
    public bool IsEditable { get; }

    /// <summary>Obsolete: always equal to <c>permissions.canEdit</c>. Use <c>permissions</c> instead.</summary>
    [Obsolete("Use Permissions.CanEdit instead.")]
    public bool CanEdit { get; }

    public ResourceEditPermissions Permissions { get; }

    public OrganisationKeyListQueryResult(Guid organisationKeyId,
        string keyTypeName,
        string keyValue,
        DateTime? validFrom,
        DateTime? validTo,
        Guid keyTypeId,
        Func<Guid, bool> isAuthorizedForKeyType)
    {
        OrganisationKeyId = organisationKeyId;
        KeyTypeName = keyTypeName;
        KeyValue = keyValue;
        ValidFrom = validFrom;
        ValidTo = validTo;

        var canEdit = isAuthorizedForKeyType(keyTypeId);
#pragma warning disable CS0618
        IsEditable = canEdit;
        CanEdit = canEdit;
#pragma warning restore CS0618
        Permissions = new ResourceEditPermissions(canEdit);

        IsActive = new Period(new ValidFrom(validFrom), new ValidTo(validTo)).OverlapsWith(DateTime.Today);
    }
}

public class OrganisationKeyListQuery : Query<OrganisationKeyListItem, OrganisationKeyListItemFilter, OrganisationKeyListQueryResult>
{
    private readonly OrganisationRegistryContext _context;
    private readonly Guid _organisationId;
    private readonly Func<Guid, bool> _canUseKeyTypeFunc;

    protected override ISorting Sorting => new OrganisationKeyListSorting();

    protected override Expression<Func<OrganisationKeyListItem, OrganisationKeyListQueryResult>> Transformation =>
        x => new OrganisationKeyListQueryResult(
            x.OrganisationKeyId,
            x.KeyTypeName,
            x.KeyValue,
            x.ValidFrom,
            x.ValidTo,
            x.KeyTypeId,
            _canUseKeyTypeFunc);

    public OrganisationKeyListQuery(OrganisationRegistryContext context, Guid organisationId, Func<Guid, bool> canUseKeyTypeFunc)
    {
        _context = context;
        _organisationId = organisationId;
        _canUseKeyTypeFunc = canUseKeyTypeFunc;
    }

    protected override IQueryable<OrganisationKeyListItem> Filter(FilteringHeader<OrganisationKeyListItemFilter> filtering)
    {
        var organisationKeys = _context.OrganisationKeyList
            .AsQueryable()
            .Where(x => x.OrganisationId == _organisationId).AsQueryable();

        if (filtering.Filter is not { } filter)
            return organisationKeys;

        if (filter.ActiveOnly)
            organisationKeys = organisationKeys.Where(x =>
                (!x.ValidFrom.HasValue || x.ValidFrom <= DateTime.Today) &&
                (!x.ValidTo.HasValue || x.ValidTo >= DateTime.Today));

        return organisationKeys;
    }

    private class OrganisationKeyListSorting : ISorting
    {
        public IEnumerable<string> SortableFields { get; } = new[]
        {
            nameof(OrganisationKeyListItem.KeyTypeName),
            nameof(OrganisationKeyListItem.KeyValue),
            nameof(OrganisationKeyListItem.ValidFrom),
            nameof(OrganisationKeyListItem.ValidTo),
        };

        public SortingHeader DefaultSortingHeader { get; } = new(nameof(OrganisationKeyListItem.KeyTypeName), SortOrder.Ascending);
    }
}

public class OrganisationKeyListItemFilter
{
    public bool ActiveOnly { get; set; }
}
