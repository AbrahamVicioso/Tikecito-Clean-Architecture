using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Domain.Entities;

namespace Tikecito.Application.UseCases.Desks.Queries.GetDetailDesk
{
    public static class MapperExtension
    {
        public static DeskDetailDTO ADto(this Desk desk)
        {
            var dto = new DeskDetailDTO
            {
                Id = desk.Id,
                Name = desk.Name
            };

            return dto;
        }
    }
}
