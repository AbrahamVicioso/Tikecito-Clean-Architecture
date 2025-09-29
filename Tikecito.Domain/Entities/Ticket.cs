using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tikecito.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; private set; }
        public string ShiftCode { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
    }
}
