using ASI.Basecode.Data;
using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Data.Repositories;
using ASI.Basecode.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;


namespace ASI.Basecode.WebApp.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _repository;

        public CategoriesController(ICategoryService repository)
        {
            _repository = repository;
        }

        // GET: CategoriesController
        [HttpGet]
        public ActionResult Index()
        {
            var categories = _repository.GetAllCategories().ToList();
            return View(categories);
        }

        // GET: CategoriesController/Details/5
        [HttpGet]
        public ActionResult Details(int categoryId)
        {
            Category trainingCategory = _repository.GetCategoryById(categoryId);
            return View(trainingCategory);
        }

        // GET: CategoriesController/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category model)
        {
            if (ModelState.IsValid)
            {
                _repository.AddCategory(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: CategoriesController/Edit/5
        [HttpGet]
        public ActionResult Edit(int categoryId)
        {
            Category trainingCategory = _repository.GetCategoryById(categoryId);
            return View(trainingCategory);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int categoryId, Category newData)
        {
            try
            {
                _repository.UpdateCategory(categoryId, newData);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoriesController/Delete/5

        [HttpGet]
        public ActionResult Delete(int categoryId)
        {
            Category trainingCategory = _repository.GetCategoryById(categoryId);
            return View(trainingCategory);
        }

        // POST: CategoriesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCategory(int categoryId)
        {
            try
            {
                _repository.DeleteCategory(categoryId);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}