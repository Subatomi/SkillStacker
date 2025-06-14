using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IUserRepository
    {
        IQueryable<User> GetUsers();
        User GetUserById(int userId);
        User GetUserByEmail(string email);
        void AddUser(User user);
        void Update(User user);
        void Delete(int id);
        bool UserExists(int userId);
    }
}
