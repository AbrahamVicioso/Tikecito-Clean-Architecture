using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Domain.Exceptions;

namespace Tikecito.Domain.Entities
{
    public class Client
    {
        public Client(string name, string email, DateTime birthdate)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"${nameof(name)} Cannot be null or empty");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BusinessRuleException($"${nameof(email)} Cannot be null or empty");
            }

            if (!email.Contains("@"))
            {
                throw new BusinessRuleException($"${nameof(email)} can be @ inside");
            }

            if (birthdate > DateTime.UtcNow)
            {
                throw new BusinessRuleException($"${nameof(birthdate)} Cannot be mayor the actual date");
            }

            Id = Guid.CreateVersion7();
            Name = name;
            Email = email;
            BirthDate = birthdate;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public DateTime BirthDate { get; private set; }
    }
}
