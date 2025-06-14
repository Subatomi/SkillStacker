using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Services.Interfaces
{
    public interface ICategoryService
    {
        void AddCategory(Category category);
        Category GetCategoryById(int categoryId);

        IQueryable<Category> GetAllCategories();

        void UpdateCategory(int categoryId, Category newData);
        void DeleteCategory(int categoryId);
    }
}