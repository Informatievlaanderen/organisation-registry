namespace OrganisationRegistry.Api.Backoffice.Management.Delegations;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganisationRegistry.Api.Infrastructure;
using OrganisationRegistry.Api.Infrastructure.Search.Filtering;
using OrganisationRegistry.Api.Infrastructure.Search.Pagination;
using OrganisationRegistry.Api.Infrastructure.Search.Sorting;
using OrganisationRegistry.Api.Infrastructure.Security;
using OrganisationRegistry.Api.Infrastructure.Swagger.Examples;
using OrganisationRegistry.Infrastructure.Authorization;
using OrganisationRegistry.SqlServer.Delegations;
using OrganisationRegistry.SqlServer.Infrastructure;
using Queries;
using Responses;
using Swashbuckle.AspNetCore.Filters;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("manage/delegations")]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class DelegationController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van delegaties op.</summary>
    /// <response code="200">Een lijst van delegaties.</response>
    [HttpGet]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.DelegationsRead])]
    [ProducesResponseType(typeof(List<DelegationListQueryResult>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DelegationListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromServices] ISecurityService securityService)
    {
        var filtering = Request.ExtractFilteringRequest<DelegationListItemFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var securityInformation = await securityService.GetSecurityInformation(User);

        var pagedDelegations =
            new DelegationListQuery(context, securityInformation).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedDelegations.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedDelegations.Items.ToListAsync());
    }

    /// <summary>Vraag een delegatie op.</summary>
    /// <response code="200">Als de delegatie gevonden is.</response>
    /// <response code="404">Als de delegatie niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [OrganisationRegistryAuthorize(RequiredPermissions = [Permission.DelegationsRead])]
    [ProducesResponseType(typeof(DelegationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var delegation = await context.DelegationList.FirstOrDefaultAsync(x => x.Id == id);

        if (delegation == null)
            return NotFound();

        return Ok(new DelegationResponse(delegation));
    }
}
