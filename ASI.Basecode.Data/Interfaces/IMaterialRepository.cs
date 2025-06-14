using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IMaterialRepository
    {
        IQueryable<Material> GetAll();
        Material GetById(int id);
        IQueryable<Material> GetByTopicId(int topicId);
        void Add(Material material);
        void Update(Material material);
        void Delete(int id);
    }
}
