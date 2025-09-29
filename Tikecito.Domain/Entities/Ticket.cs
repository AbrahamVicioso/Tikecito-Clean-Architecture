using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tikecito.Domain.Enums;
using Tikecito.Domain.Exceptions;
using Tikecito.Domain.ObjectValues;

namespace Tikecito.Domain.Entities
{
    public class Ticket
    {
        public Ticket()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            State = TicketState.Issued;
        }
        public Guid Id { get; private set; }
        public string ShiftCode { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
        public TimeAcceptation TimeAcception { get; private set; }
        public TicketState State { get; private set; }
        public Client? Client { get; private set; }
        public Desk? Desk { get; private set; }

        public void Attend()
        {
            if (State != TicketState.Issued)
            {
                throw new BusinessRuleException("Only issued tickets can be attended.");
            }
            TimeAcception.SetAttendedAt();
            State = TicketState.InProgress;
        }

        public void Complete()
        {
            if (State != TicketState.InProgress)
            {
                throw new BusinessRuleException("Only in progress tickets can be completed");
            }
            TimeAcception.SetCompletedAt();
            State = TicketState.Completed;
        }

        public void Cancel()
        {
            if (State == TicketState.Cancelled)
            {
                throw new BusinessRuleException("The ticket is already cancelled");
            }
            State = TicketState.Cancelled;
        }
    }
}
