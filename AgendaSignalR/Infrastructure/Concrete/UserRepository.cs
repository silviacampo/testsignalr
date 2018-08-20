using AgendaSignalR.Domain.Entities;
using AgendaSignalR.Infrastructure.Abstract;
using System.Collections.Generic;
using System.Linq;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class UserRepository : IUserRepository
    {
        private AgendaContext context;

        public UserRepository(AgendaContext cont)
        {
            context = cont;
        }

        public IQueryable<user> Users
        {
            get
            {
                return context.user;
            }
        }

        public void SaveUser(user user)
        {
            if (user.ID == 0)
            {
                context.user.Add(user);
            }
            else
            {
                context.user.Find(user.ID).CopyFrom(user);
            }
            context.SaveChanges();
        }

        public void DeleteUser(user user)
        {
            context.user.Remove(user);
            context.SaveChanges();
        }

        //public void AddUser(user user)
        //{
        //    context.user.Add(user);
        //}

        public user FindUser(int user_id)
        {
            return context.user.Single(u => u.ID == user_id);
        }

        //public IEnumerable<user> ListUsers(int pageSize, int pageIndex)
        //{
        //    return context.user.OrderBy(u => u.username).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        //}

        //public void SubmitChanges()
        //{
        //    context.SaveChanges();
        //}
    }
}
