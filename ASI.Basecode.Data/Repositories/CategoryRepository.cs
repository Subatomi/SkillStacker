using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Repositories
{
    public class CategoryRepository : BaseRepository, ICategoryRepository
    {
        public CategoryRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public IQueryable<Category> GetAll()
        {
            return this.GetDbSet<Category>().AsQueryable();
        }

        public void AddCategory(Category category)
        {
            this.GetDbSet<Category>().Add(category);
            UnitOfWork.SaveChanges();
        }

        public IQueryable<Category> GetCategoriesByName(string name)
        {
            return this.GetDbSet<Category>().Where(category => category.name.Contains(name)).AsQueryable();
        }

        public Category GetCategoryById(string categoryId)
        {
            return this.GetDbSet<Category>().Where(category => category.categoryId == categoryId).FirstOrDefault();
        }

        public void UpdateCategory(string id, Category newData)
        {
            var existing = this.GetDbSet<Category>().FirstOrDefault(category => category.categoryId == id);
            if (existing != null)
            {
                existing.name = newData.name;
                existing.description = newData.description;
                existing.updatedAt = DateTime.UtcNow;

                UnitOfWork.SaveChanges();
            }
        }

        public void DeleteCategory(string categoryId)
        {
            var category = this.GetDbSet<Category>().FirstOrDefault(category => category.categoryId == categoryId);
            this.GetDbSet<Category>().Remove(category);
            UnitOfWork.SaveChanges();
        }
    }
}