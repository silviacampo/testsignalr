using AgendaSignalR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure.Abstract
{
    //not needed, treat in the event aggregate
    public interface ICommentRepository
    {
        IQueryable<comment> Comments { get; }

    }
}
