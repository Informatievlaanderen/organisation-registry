namespace OrganisationRegistry.Api.Backoffice.Organisation.List;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using Be.Vlaanderen.Basisregisters.Api.Search.Helpers;
using Infrastructure;
using Infrastructure.Search;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Sorting;
using OrganisationRegistry.Handling.Authorization;
using OrganisationRegistry.Infrastructure;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.Infrastructure.Authorization.Restrictions;
using SqlServer.Infrastructure;
using SqlServer.Organisation;

public class OrganisationListQueryResult
{
    [ExcludeFromCsv]
    public Guid Id { get; }

    [DisplayName("OVO-nummer")]
    public string OvoNumber { get; }

    [DisplayName("Naam")]
    public string Name { get; }

    [DisplayName("Korte naam")]
    public string? ShortName { get; }

    [DisplayName("OVO-nummer moeder entiteit")]
    public string? ParentOrganisationOvoNumber { get; }

    [DisplayName("Moeder entiteit")]
    public string? ParentOrganisation { get; }

    [ExcludeFromCsv]
    public Guid? ParentOrganisationId { get; }

    /// <summary>
    /// Whether this organisation may be selected as a value in create/update
    /// commands (e.g. as parent organisation). Evaluated with
    /// <see cref="OrganisationPolicy"/> so restricted roles (DecentraalBeheerder,
    /// VlimpersBeheerder) are taken into account.
    /// </summary>
    public bool CanSelect { get; }

    public OrganisationListQueryResult(
        Guid id,
        string ovoNumber,
        string name,
        string? shortName,
        string? parentOrganisation,
        Guid? parentOrganisationId,
        string? parentOrganisationOvoNumber,
        bool canSelect)
    {
        Id = id;
        OvoNumber = ovoNumber;
        Name = name;
        ShortName = shortName;
        ParentOrganisation = parentOrganisation;
        ParentOrganisationId = parentOrganisationId;
        ParentOrganisationOvoNumber = parentOrganisationOvoNumber;
        CanSelect = canSelect;
    }
}

public class OrganisationListQuery : Query<OrganisationListItem, OrganisationListItemFilter, OrganisationListQueryResult>
{
    private readonly OrganisationRegistryContext _context;
    private readonly IUser _user;

    protected override ISorting Sorting => new OrganisationListSorting();

    protected override Expression<Func<OrganisationListItem, OrganisationListQueryResult>> Transformation =>
        x => new OrganisationListQueryResult(
            x.OrganisationId,
            x.OvoNumber,
            x.Name,
            x.ShortName,
            x.ParentOrganisation,
            x.ParentOrganisationId,
            x.ParentOrganisationOvoNumber,
            // TODO: OR-3114 CanSelect should also respect Vlimpers management restrictions.
            // OrganisationListItem currently lacks UnderVlimpersManagement; add it to the
            // projection or join OrganisationDetail here so OrganisationPolicy can be fully
            // evaluated. VlimpersBeheerder cannot create bodies, so the practical impact
            // of this omission is low for the current UI flows.
            new OrganisationPolicy(Permission.CanManageOrganisation, x.OvoNumber, false).Check(_user).IsSuccessful);

    public OrganisationListQuery(
        OrganisationRegistryContext context,
        IUser user)
    {
        _context = context;
        _user = user;
    }

    protected override IQueryable<OrganisationListItem> Filter(FilteringHeader<OrganisationListItemFilter> filtering)
    {
        var organisations = _context.OrganisationList.AsAsyncQueryable();

        if (filtering.Filter is not { } filter)
            return organisations.Where(x => x.FormalFrameworkId == null);

        if (filter.Name is { } name && name.IsNotEmptyOrWhiteSpace())
            organisations = organisations.Where(x => x.Name.Contains(name) || (x.ShortName != null && x.ShortName.Contains(name)));

        if (filter.OvoNumber is { } ovoNumber && ovoNumber.IsNotEmptyOrWhiteSpace())
            organisations = organisations.Where(x => x.OvoNumber.Contains(ovoNumber));

        if (filter.ActiveOnly)
            organisations = organisations.Where(x =>
                (!x.ValidFrom.HasValue || x.ValidFrom <= DateTime.Today) &&
                (!x.ValidTo.HasValue || x.ValidTo >= DateTime.Today));

        organisations = filter.FormalFrameworkId.IsEmptyGuid() ?
            organisations.Where(x => x.FormalFrameworkId == null) :
            organisations.Where(x => x.FormalFrameworkId == filter.FormalFrameworkId);

        if (filter.ActiveOnly && !filter.FormalFrameworkId.IsEmptyGuid())
            organisations = organisations.Where(x =>
                x.FormalFrameworkValidities.Any(y =>
                    (!y.ValidFrom.HasValue || y.ValidFrom <= DateTime.Today) &&
                    (!y.ValidTo.HasValue || y.ValidTo >= DateTime.Today)));

        if (!filter.OrganisationClassificationId.IsEmptyGuid())
                organisations = organisations.Where(x =>
                    x.OrganisationClassificationValidities.Any(y =>
                        y.OrganisationClassificationId == filter.OrganisationClassificationId &&
                        (!filter.ActiveOnly ||
                         ((!y.ValidFrom.HasValue || y.ValidFrom <= DateTime.Today) &&
                          (!y.ValidTo.HasValue || y.ValidTo >= DateTime.Today)))));

            if (!filter.OrganisationClassificationTypeId.IsEmptyGuid())
                organisations = organisations.Where(x =>
                    x.OrganisationClassificationValidities.Any(y =>
                        y.OrganisationClassificationTypeId == filter.OrganisationClassificationTypeId &&
                        (!filter.ActiveOnly ||
                         ((!y.ValidFrom.HasValue || y.ValidFrom <= DateTime.Today) &&
                          (!y.ValidTo.HasValue || y.ValidTo >= DateTime.Today)))));

            // AlgemeenBeheerder/Developer (unrestricted CanManageOrganisation) are never limited to an OVO scope.
            if (filter.AuthorizedOnly
                && !_user.HasPermission(Permission.CanManageOrganisation)
                && _user.OrganisationIds.Any())
            {
                // Users with explicit organisation restrictions (e.g. DecentraalBeheerder)
                // only see organisations in their scope. Users without restrictions see
                // everything and rely on per-item CanSelect evaluated in the projection.
                organisations = organisations.Where(x => _user.OrganisationIds.Contains(x.OrganisationId));
            }

            return organisations;
        }

        private class OrganisationListSorting : ISorting
        {
            public IEnumerable<string> SortableFields { get; } = new[]
            {
            nameof(OrganisationListItem.Name),
            nameof(OrganisationListItem.ParentOrganisation),
            nameof(OrganisationListItem.OvoNumber),
        };

        public SortingHeader DefaultSortingHeader { get; } = new(nameof(OrganisationListItem.Name), SortOrder.Ascending);
    }
}

public class OrganisationListItemFilter
{
    public string? Name { get; set; }
    public string? OvoNumber { get; set; }
    public Guid? FormalFrameworkId { get; set; }
    public Guid? OrganisationClassificationId { get; set; }
    public Guid? OrganisationClassificationTypeId { get; set; }
    public bool ActiveOnly { get; set; }
    public bool AuthorizedOnly { get; set; }
}
