namespace OrganisationRegistry.Api.Backoffice.Parameters.FunctionType;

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
using SqlServer.FunctionType;
using SqlServer.Infrastructure;
using Swashbuckle.AspNetCore.Filters;

[ApiVersion("1.0")]
[AdvertiseApiVersions("1.0")]
[OrganisationRegistryRoute("functiontypes")]
[OrganisationRegistryAuthorize]
[AllowAnonymous]
[ApiController]
[ApiExplorerSettings(GroupName = "Scherm APIs: Parameters")]
public class FunctionTypeController : OrganisationRegistryController
{
    /// <summary>Vraag een lijst van functietypes op.</summary>
    /// <response code="200">Een lijst van functietypes.</response>
    [HttpGet]
    [SwaggerResponseExample(StatusCodes.Status200OK, typeof(FunctionTypeListExamples))]
    [ProducesResponseType(typeof(List<FunctionTypeListItemResult>), StatusCodes.Status200OK)]
    [ActionName("List")]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context)
    {
        var filtering = Request.ExtractFilteringRequest<FunctionTypeListQuery.FunctionTypeListFilter>();
        var sorting = Request.ExtractSortingRequest();
        var pagination = Request.ExtractPaginationRequest();

        var pagedFunctionTypes = new FunctionTypeListQuery(context).Fetch(filtering, sorting, pagination);

        Response.AddPaginationResponse(pagedFunctionTypes.PaginationInfo);
        Response.AddSortingResponse(sorting.SortBy, sorting.SortOrder);

        return Ok(await pagedFunctionTypes.Items.ToListAsync());
    }

    /// <summary>Vraag een functietype op.</summary>
    /// <response code="200">Als het functietype gevonden is.</response>
    /// <response code="404">Als het functietype niet gevonden kan worden.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(FunctionTypeListItemResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromServices] OrganisationRegistryContext context, [FromRoute] Guid id)
    {
        var functionTypeListItem = await context.FunctionTypeList.FirstOrDefaultAsync(x => x.Id == id);

        if (functionTypeListItem == null)
            return NotFound();

        return Ok(new FunctionTypeListItemResult(functionTypeListItem.Id, functionTypeListItem.Name, functionTypeListItem.IsRemoved));
    }
}
