using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tikecito.Application.Contracts.Persistence
{
    public interface IUnitWork
    {
        Task Persist();
        Task Reverse();
    }
}
