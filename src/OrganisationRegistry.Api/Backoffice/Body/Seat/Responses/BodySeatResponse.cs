namespace OrganisationRegistry.Api.Backoffice.Body.Seat.Responses;

using System;
using OrganisationRegistry.SqlServer.Body;

public sealed record BodySeatResponse(Guid BodySeatId, Guid BodyId, string Name, string BodySeatNumber, bool PaidSeat, bool EntitledToVote, Guid SeatTypeId, string SeatTypeName, DateTime? ValidFrom, DateTime? ValidTo)
{
    public BodySeatResponse(BodySeatListItem projectionItem)
        : this(projectionItem.BodySeatId, projectionItem.BodyId, projectionItem.Name, projectionItem.BodySeatNumber, projectionItem.PaidSeat, projectionItem.EntitledToVote, projectionItem.SeatTypeId, projectionItem.SeatTypeName, projectionItem.ValidFrom, projectionItem.ValidTo)
    {
    }
}
