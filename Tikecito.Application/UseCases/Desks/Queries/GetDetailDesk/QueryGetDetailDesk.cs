using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Application.Utilities.Mediator;

namespace Tikecito.Application.UseCases.Desks.Queries.GetDetailDesk
{
    public class QueryGetDetailDesk : IRequest<DeskDetailDTO>
    {
        public Guid Id { get; set; }
    }
}
