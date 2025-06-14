using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Repositories
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }

        public IQueryable<User> GetUsers()
        {
            return this.GetDbSet<User>();
        }

        public User GetUserById(int userId)
        {
            return this.GetDbSet<User>().FirstOrDefault(x => x.UserId == userId);
        }

        public User GetUserByEmail(string email)
        {
            return this.GetDbSet<User>().FirstOrDefault(x => x.Email == email);
        }

        public bool UserExists(int userId)
        {
            return this.GetDbSet<User>().Any(x => x.UserId == userId);
        }

        public void AddUser(User user)
        {
            this.GetDbSet<User>().Add(user);
            UnitOfWork.SaveChanges();
        }

        public void Update(User user)
        {
            this.SetEntityState(user, Microsoft.EntityFrameworkCore.EntityState.Modified);
            UnitOfWork.SaveChanges();
        }

        public void Delete(int userId)
        {
            this.SetEntityState(new User { UserId = userId }, Microsoft.EntityFrameworkCore.EntityState.Deleted);
        }
    }
}
