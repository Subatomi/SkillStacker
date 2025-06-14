using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface TopicRepository
    {
        IQueryable<Topic> GetAll();
        Topic GetById(int id);
        IQueryable<Topic> GetByTrainingId(int trainingId);
        void Add(Topic topic);
        void Update(Topic topic);
        void Delete(int id);
    }
}
