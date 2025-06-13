using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface ICategoryRepository
    {
        IQueryable<Category> GetAll();
        void AddCategory(Category category);

        Category GetCategoryById(string categoryId);

        void UpdateCategory(string categoryId, Category newData);
        void DeleteCategory(string categoryId);
    }
}