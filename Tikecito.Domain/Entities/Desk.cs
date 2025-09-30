using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Domain.Exceptions;

namespace Tikecito.Domain.Entities
{
    public class Desk
    {
        public Desk(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"${nameof(name)} Cannot be null or empty");
            }

            Name = name;
            Id = Guid.CreateVersion7();
        }
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
    }
}
