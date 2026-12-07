namespace OrganisationRegistry.Api.Backoffice.Organisation.BankAccount.Responses;

using System;
using OrganisationRegistry.SqlServer.Organisation;

public sealed record OrganisationBankAccountResponse(Guid OrganisationBankAccountId, Guid OrganisationId, string BankAccountNumber, bool IsIban, string? Bic, bool IsBic, DateTime? ValidFrom, DateTime? ValidTo, string? Source, bool IsEditable)
{
    public OrganisationBankAccountResponse(OrganisationBankAccountListItem projectionItem)
        : this(projectionItem.OrganisationBankAccountId, projectionItem.OrganisationId, projectionItem.BankAccountNumber, projectionItem.IsIban, projectionItem.Bic, projectionItem.IsBic, projectionItem.ValidFrom, projectionItem.ValidTo, projectionItem.Source, projectionItem.IsEditable)
    {
    }
}
