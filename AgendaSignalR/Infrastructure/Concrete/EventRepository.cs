using AgendaSignalR.Domain.Entities;
using AgendaSignalR.Infrastructure.Abstract;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class EventRepository : IEventRepository
    {
        private AgendaContext context;

        public EventRepository(AgendaContext cont)
        {
            context = cont;
        }
        public IQueryable<aevent> Events
        {
            get
            {
                return context.aevent.Include(b => b.location).Include(b => b.user);
            }
        }
        public bool SaveEvent(aevent aevent)
        {
            if (aevent.ID == 0)
            {
                context.aevent.Add(aevent);
            }
            else
            {
                context.aevent.Find(aevent.ID).CopyFrom(aevent);
            }
            try
            {
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteEvent(aevent aevent)
        {
            try
            {
                context.aevent.Remove(aevent);
                context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
