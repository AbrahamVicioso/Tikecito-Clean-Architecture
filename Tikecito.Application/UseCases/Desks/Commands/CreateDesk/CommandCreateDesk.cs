using Tikecito.Application.Utilities.Mediator;

namespace Tikecito.Application.UseCases.Desks.Commands.CreateDesk
{
    public class CommandCreateDesk : IRequest<Guid>
    {
        public required string Name { get; set; }
    }
}
