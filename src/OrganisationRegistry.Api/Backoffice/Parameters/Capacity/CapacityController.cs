namespace OrganisationRegistry.Api.Backoffice.Parameters.Capacity;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Handling.Authorization;
using Infrastructure;
using Infrastructure.Security;
using OrganisationRegistry.Infrastructure.Authorization;
using Infrastructure.Search.Filtering;
using Infrastructure.Search.Pagination;
using Infrastructure.Search.Sorting;
using Infrastructure.Swagger.Examples;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganisationRegistry.Infrastructure.AppSpecific;
using Queries;
using SqlServer.Capacity;
using SqlServer.Infrastructure;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Parameters.Capacity.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("capacities")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class CapacityController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van hoedanigheden op.</summary>
    /// <response code="200">Een lijst van hoedanigheden.</response>
    [HttpGet]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CapacityListExamples))]
    [ProducesResponseType(typeof(List<CapacityListItemResult>), StatusCodes.Status200OK)]
    [ActionName("List")]
    public async Task<IActionResult> Get(
        [FromServices] OrganisationRegistryContext context,
        [FromServices] IMemoryCaches memoryCaches,
        [FromServices] ISecurityService securityService,
        [FromQuery] Guid? forOrganisationId)
    {
        var filtering = Request.ExtractFilteringRequest<CapacityListQuery.CapacityListFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var user = await securityService.GetUser(User);
        Func<Guid, bool> isAuthorizedForCapacity = capacityId =>
            !forOrganisationId.HasValue ||
            new CapacityPolicy(
                    memoryCaches.OvoNumbers[forOrganisationId.Value],
                    memoryCaches.UnderVlimpersManagement.Contains(forOrganisationId.Value),
                    capacityId)
                .Check(user)
                .IsSuccessful;

        var pagedCapacities = new CapacityListQuery(context, isAuthorizedForCapacity).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedCapacities.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedCapacities.Items.ToListAsync());
    }

    /// <summary>Vraag een hoedanigheid op.</summary>
    /// <response code="200">Als de hoedanigheid gevonden is.</response>
    /// <response code="404">Als de hoedanigheid niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CapacityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var key = await context.CapacityList.FirstOrDefaultAsync(x => x.Id == id);

        if (key == null)
            return NotFound();

        return Ok(new CapacityResponse(key));
    }
}
