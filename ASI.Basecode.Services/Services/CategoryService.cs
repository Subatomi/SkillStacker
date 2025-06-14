using ASI.Basecode.Data;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Data.Repositories;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Services.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _CategoryRepository;

        public CategoryService(ICategoryRepository CategoryRepository)
        {
            _CategoryRepository = CategoryRepository;
        }

        public void AddCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            // Normalize given category.Name
            var newCategoryName = category.Name?.Trim().ToLower();

            // Check if the category already exists or has same name
            var exists = _CategoryRepository
               .GetAll()
               .Any(c => c.Name.Trim().ToLower() == newCategoryName);

            if (exists)
                throw new InvalidOperationException("A category with the same name already exists.");

            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;

            _CategoryRepository.AddCategory(category);
        }

        public IQueryable<Category> GetAllCategories()
        {
            return _CategoryRepository.GetAll();
        }

        public Category GetCategoryById(int categoryId)
        {
            var category = _CategoryRepository.GetCategoryById(categoryId);

            if (category == null)
                throw new KeyNotFoundException($"Category with CategoryID {categoryId} not found.");

            return category;
        }

        public void UpdateCategory(int categoryId, Category newData)
        {
            var category = this.GetCategoryById(categoryId);

            // Check if duplicate name exist
            var duplicate = _CategoryRepository
                .GetAll()
                .FirstOrDefault(catergory => catergory.Name == newData.Name && category.CategoryId != categoryId);

            if (duplicate != null)
            {
                throw new InvalidOperationException($"Category name '{newData.Name}' is already in use.");
            }

            category.Name = newData.Name;
            category.Description = newData.Description;
            category.UpdatedAt = DateTime.UtcNow;

            _CategoryRepository.UpdateCategory(categoryId, newData);

        }


        public void DeleteCategory(int categoryId)
        {
            var category = this.GetCategoryById(categoryId);
            if (category == null)
                throw new KeyNotFoundException($"Category with CategoryID {categoryId} not found.");

            _CategoryRepository.DeleteCategory(categoryId);
        }
    }
}