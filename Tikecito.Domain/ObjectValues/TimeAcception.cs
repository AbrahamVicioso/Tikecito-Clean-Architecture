using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Domain.Exceptions;

namespace Tikecito.Domain.ObjectValues
{
    public record TimeAcceptation
    {
        public DateTime? AttendedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        public void SetAttendedAt()
        {
            if (AttendedAt is not null)
            {
                throw new BusinessRuleException("The ticket is already attended");
            }
            AttendedAt = DateTime.UtcNow;
        }

        public void SetCompletedAt()
        {
            if (AttendedAt is null)
            {
                throw new BusinessRuleException("The ticket must be attended before to be completed");
            }

            if (CompletedAt is not null)
            {
                throw new BusinessRuleException("The ticket is already completed");
            }

            CompletedAt = DateTime.UtcNow;
        }
    }
}
