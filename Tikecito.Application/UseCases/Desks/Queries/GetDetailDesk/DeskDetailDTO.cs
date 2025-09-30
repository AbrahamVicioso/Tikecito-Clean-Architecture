using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tikecito.Application.UseCases.Desks.Queries.GetDetailDesk
{
    public class DeskDetailDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
