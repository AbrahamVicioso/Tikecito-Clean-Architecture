using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Contracts.Persistence;
using Tikecito.Application.Contracts.Repositories;
using Tikecito.Application.Utilities.Mediator;
using Tikecito.Domain.Entities;

namespace Tikecito.Application.UseCases.Desks.Commands.CreateDesk
{
    public class UseCaseCreateDesk : IRequestHandler<CommandCreateDesk, Guid>
    {
        private readonly IRepositoryDesk repository;
        private readonly IUnitWork unitWork;

        public UseCaseCreateDesk(
            IRepositoryDesk repository,
            IUnitWork unitWork)
        {
            this.repository = repository;
            this.unitWork = unitWork;
        }

        public async Task<Guid> Handle(CommandCreateDesk command)
        {
            var desk = new Desk(command.Name);
            try
            {
                var result = await repository.AddAsync(desk);
                await unitWork.Persist();
                return result.Id;
            }
            catch
            {
                await unitWork.Reverse();
                throw;  
            }
        } 
    }
}
