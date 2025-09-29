using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Contracts.Repositories;
using Tikecito.Application.UseCases.Desk.Commands.CreateDesk;
using Tikecito.Domain.Entities;

namespace Tikecito.Application.UseCases.Desks.Commands.CreateDesk
{
    public class UseCaseCreateDesk
    {
        private readonly IRepositoryDesk repository;

        public UseCaseCreateDesk(IRepositoryDesk repository)
        {
            this.repository = repository;
        }

        public async Task<Guid> Handle(CommandCreateDesk command)
        {
            var desk = new Desk(command.Name);

            await repository.AddAsync(desk);
        } 
    }
}
