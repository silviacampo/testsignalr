using AgendaSignalR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure.Abstract
{
    public interface IUserRepository
    {
        IQueryable<user> Users { get; }
        void SaveUser(user user);
        void DeleteUser(user user);

        //void AddUser(user user);
        user FindUser(int user_id);
        //IEnumerable<user> ListUsers(int pageSize, int pageIndex);
        //void SubmitChanges();
    }
}
