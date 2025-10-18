using Formula.DataAccess.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using project_001.Interfaces;
using project_001.Models;
using project_001.Repositories;

namespace project_001.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork catRep)
        {
            _unitOfWork = catRep;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Category> listOfCategories = _unitOfWork.Category.GetAll().ToList();
            return View(listOfCategories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            if(category.DisplayOrder > 100 ||  category.DisplayOrder < 0)
            {
                ModelState.AddModelError("", "Display Order value should be between 1-100");
            }
            if (category.Name != null && category.Name.ToLower()=="test")
            {
                ModelState.AddModelError("Name", "Name field not correct");
            }
            if (ModelState.IsValid)
            {
                _unitOfWork.Category.Add(category);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }
           return View();
        }

        public IActionResult Edit(int id)
        {
            var obj = _unitOfWork.Category.GetFirstOrDefault(u=>u.Id == id);

            if (obj == null)
            {
                return NotFound();
            }

            return View(obj);
        }

        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            if(ModelState.IsValid)
            {
                _unitOfWork.Category.Update(obj);
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public IActionResult Delete(int id)
        {
            var obj = _unitOfWork.Category.GetFirstOrDefault(u => u.Id == id);

            if (obj == null)
            {
                return NotFound();
            }

            return View(obj);
        }

        [HttpPost, ActionName("Delete")]        
        public IActionResult DeletePOST(int? id)
        {
            var obj = _unitOfWork.Category.GetFirstOrDefault(u => u.Id == id);
            if(obj == null)
            {
                return NotFound();
            }
            _unitOfWork.Category.Remove(obj);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }
    }
}
