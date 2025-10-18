using Formula.DataAccess.UnitOfWork;
using Formula.DataAccess.ViewModels;
using Formula.Models.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace project_001.Controllers
{
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ProductController(IUnitOfWork work)
        {
            _unitOfWork = work;
        }

        public IActionResult Index()
        {
            List<Product> productList = _unitOfWork.Product.GetAll().ToList();
            return View(productList);
        }

        //[HttpGet]
        //public IActionResult Create()
        //{
        //    ProductViewModel productViewModel = new()
        //    {
        //        categoryList = _unitOfWork.Category.GetAll()
        //                        .Select(c => new SelectListItem() { Text = c.Name, Value = c.Id.ToString() }),
        //        Product = new Product()
        //    };

        //    return View(productViewModel);
        //}

        //[HttpPost]
        //public IActionResult Create(ProductViewModel productVM)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _unitOfWork.Product.Add(productVM.Product);
        //        _unitOfWork.Save();
        //        return RedirectToAction("Index");
        //    }
        //    else
        //    {
        //        ProductViewModel productViewModel = new()
        //        {
        //            categoryList = _unitOfWork.Category.GetAll()
        //                        .Select(c => new SelectListItem() { Text = c.Name, Value = c.Id.ToString() }),
        //            Product = productVM.Product
        //        };
        //        return View(productViewModel);
        //    }   
        //}

        public IActionResult UpInsert(int? id)
        {
            ProductViewModel productViewModel = new()
            {
                categoryList = _unitOfWork.Category.GetAll()
                                .Select(c => new SelectListItem() { Text = c.Name, Value = c.Id.ToString() }),
                Product = new Product()
            };

            if(id == 0 || id == null)
            {
                return View(productViewModel);
            }
            else
            {
                productViewModel.Product = _unitOfWork.Product.GetFirstOrDefault(u=>u.Id == id);
                return View(productViewModel);
            }  
        }

        [HttpPost]
        public IActionResult UpInsert(ProductViewModel productVM)
        {
            if(ModelState.IsValid)
            {
                if (productVM.Product.Id == 0)
                {
                    _unitOfWork.Product.Add(productVM.Product);
                    _unitOfWork.Save();
                    return RedirectToAction("Index");
                }
                else
                {
                    _unitOfWork.Product.Update(productVM.Product);
                    _unitOfWork.Save();
                    return RedirectToAction("Index");
                }
            }
            ProductViewModel productViewModel = new()
            {
                categoryList = _unitOfWork.Category.GetAll()
                            .Select(c => new SelectListItem() { Text = c.Name, Value = c.Id.ToString() }),
                Product = productVM.Product
            };
            return View(productVM);
        }

    }
}
