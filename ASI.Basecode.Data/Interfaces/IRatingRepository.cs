using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IRatingRepository
    {
        IQueryable<Rating> GetAll();
        Rating GetById(int id);
        IQueryable<Rating> GetByTrainingId(int trainingId);
        IQueryable<Rating> GetByUserId(int userId);
        void Add(Rating rating);
        void Update(Rating rating);
        void Delete(int id);
    }
}   
