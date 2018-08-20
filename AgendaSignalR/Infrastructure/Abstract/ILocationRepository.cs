using AgendaSignalR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure.Abstract
{
    public interface ILocationRepository
    {
        IQueryable<location> Locations { get; }

        bool SaveLocation(location location);
        bool DeleteLocation(location location);
    }
}
