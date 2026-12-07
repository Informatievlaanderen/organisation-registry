namespace OrganisationRegistry.Api.Backoffice.Parameters.SeatType.Responses;

using System;
using OrganisationRegistry.SqlServer.SeatType;

public sealed record SeatTypeResponse(Guid Id, string Name, int? Order, bool IsEffective)
{
    public SeatTypeResponse(SeatTypeListItem projectionItem)
        : this(projectionItem.Id, projectionItem.Name, projectionItem.Order, projectionItem.IsEffective)
    {
    }
}
