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
        Category GetCategoryById(int categoryId);
        void AddCategory(Category category);
        void UpdateCategory(int categoryId, Category newData);
        void DeleteCategory(int categoryId);
    }
}