using AgendaSignalR.Domain.Entities;
using AgendaSignalR.Infrastructure.Abstract;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class LocationRepository : ILocationRepository
    {
        private AgendaContext context;

        public LocationRepository(AgendaContext cont)
        {
            context = cont;
        }

        public IQueryable<location> Locations
        {
            get
            {
                return context.location;
            }
        }

        public bool SaveLocation(location location)
        {
            if (location.ID == 0)
            {
                context.location.Add(location);
            }
            else
            {
                context.location.Find(location.ID).CopyFrom(location);
            }
            context.SaveChanges();
            return true;
        }

        public bool DeleteLocation(location location)
        {
            try
            {
                context.location.Remove(location);
                context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
