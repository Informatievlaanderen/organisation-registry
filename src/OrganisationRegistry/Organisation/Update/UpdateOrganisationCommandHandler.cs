namespace OrganisationRegistry.Organisation;

using System.Linq;
using System.Threading.Tasks;
using Handling;
using Handling.Authorization;
using Infrastructure.Commands;
using Infrastructure.Domain;
using Microsoft.Extensions.Logging;
using Purpose;

public class UpdateOrganisationCommandHandler:
    BaseCommandHandler<UpdateOrganisationCommandHandler>,
    ICommandEnvelopeHandler<UpdateOrganisationInfo>
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateOrganisationCommandHandler(
        ILogger<UpdateOrganisationCommandHandler> logger,
        ISession session,
        IDateTimeProvider dateTimeProvider) : base(logger, session)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    public Task Handle(ICommandEnvelope<UpdateOrganisationInfo> envelope)
        => UpdateHandler<Organisation>.For(envelope.Command, envelope.User, Session)
            .RequiresBeheerderForOrganisationInfo()
            .Handle(
                session =>
                {
                    var command = envelope.Command;
                    var organisation = session.Get<Organisation>(command.OrganisationId);
                    organisation.ThrowIfTerminated(envelope.User);

                    var purposes = command.Purposes
                        .Select(purposeId => session.Get<Purpose>(purposeId))
                        .ToList();
                    var validity = new Period(new ValidFrom(command.ValidFrom), new ValidTo(command.ValidTo));
                    var operationalValidity = new Period(
                        new ValidFrom(command.OperationalValidFrom),
                        new ValidTo(command.OperationalValidTo));

                    var policy = new OrganisationInfoPolicy(
                        organisation.State.OvoNumber,
                        organisation.State.UnderVlimpersManagement);
                    var canEditVlimpersFields = policy.CanEditVlimpersFields(envelope.User);
                    var canEditOtherFields = policy.CanEditOtherFields(envelope.User);

                    if (canEditVlimpersFields && canEditOtherFields)
                    {
                        organisation.UpdateInfo(
                            command.Name,
                            command.Article,
                            command.Description,
                            command.ShortName,
                            purposes,
                            command.ShowOnVlaamseOverheidSites,
                            validity,
                            operationalValidity,
                            _dateTimeProvider);
                    }
                    else if (canEditVlimpersFields)
                    {
                        if (!command.IsSilent)
                            organisation.ThrowIfNonVlimpersFieldsChanged(
                                command.Description,
                                purposes,
                                command.ShowOnVlaamseOverheidSites);

                        organisation.UpdateVlimpersOrganisationInfo(
                            command.Article,
                            command.Name,
                            command.ShortName,
                            validity,
                            operationalValidity,
                            _dateTimeProvider);
                    }
                    else
                    {
                        if (!command.IsSilent)
                            organisation.ThrowIfVlimpersFieldsChanged(
                                command.Name,
                                command.Article,
                                command.ShortName,
                                validity,
                                operationalValidity);

                        organisation.UpdateInfoNotLimitedByVlimpers(
                            command.Description,
                            purposes,
                            command.ShowOnVlaamseOverheidSites);
                    }
                });
}
