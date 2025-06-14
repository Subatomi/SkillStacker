using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface ITrainingRepository
    {
        IQueryable<Training> GetAll();
        Training GetById(int id);
        IQueryable<Training> GetByCategoryId(int categoryId);
        IQueryable<Training> GetByAuthorId(int authorId);
        void Add(Training training);
        void Update(Training training);
        void Delete(int id);
    }
}
