namespace OrganisationRegistry.Api.Backoffice.Parameters.SeatType;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
using Queries;
using SqlServer.Infrastructure;
using SqlServer.SeatType;
using Swashbuckle.AspNetCore.Filters;
using OrganisationRegistry.Api.Backoffice.Parameters.SeatType.Responses;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("seattypes")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class SeatTypeController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van zeteltypes op.</summary>
    /// <response code="200">Een lijst van zeteltypes.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<SeatTypeResponse>), StatusCodes.Status200OK)]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(SeatTypeListExamples))]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context)
    {
        var filtering = Request.ExtractFilteringRequest<SeatTypeListItem>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedSeatTypes = new SeatTypeListQuery(context).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedSeatTypes.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok((await pagedSeatTypes.Items.ToListAsync()).ConvertAll(item => new SeatTypeResponse(item)));
    }

    /// <summary>Vraag een zeteltype op.</summary>
    /// <response code="200">Als het zeteltype gevonden is.</response>
    /// <response code="404">Als het zeteltype niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SeatTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var key = await context.SeatTypeList.FirstOrDefaultAsync(x => x.Id == id);

        if (key == null)
            return NotFound();

        return Ok(new SeatTypeResponse(key));
    }
}
