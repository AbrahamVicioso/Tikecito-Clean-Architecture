using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Contracts.Repositories;
using Tikecito.Application.Exceptions;
using Tikecito.Application.Utilities.Mediator;

namespace Tikecito.Application.UseCases.Desks.Queries.GetDetailDesk
{
    public class UseCaseGetDetailDesk : IRequestHandler<QueryGetDetailDesk, DeskDetailDTO>
    {
        private readonly IRepositoryDesk repository;

        public UseCaseGetDetailDesk(IRepositoryDesk repository)
        {
            this.repository = repository;
        }
        public async Task<DeskDetailDTO> Handle(QueryGetDetailDesk request)
        {
            var desk = await repository.GetByIdAsync(request.Id);

            if (desk is null)
            {
                throw new NotFoundException("Desk not found");
            }
            
            return desk.ADto();
        }
    }
}
