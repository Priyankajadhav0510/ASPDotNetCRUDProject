using Microsoft.AspNetCore.Mvc;
using Product_CRUD.Data;
using Product_CRUD.Models;
using Product_CRUD.Services;

namespace Product_CRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService ser;
        private readonly ICategoryService cser;
        public ProductController(IProductService _ser,ICategoryService _cser)
        {
            ser = _ser;
            cser = _cser;
        }
        public async Task<ActionResult> Index(int page = 1, int pageSize = 10)
        {
            if(page < 1) page = 1;
            var totalCount = await ser.GetProductCountAsync();
            ViewBag.Page = page;
            ViewBag.PageSize=pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)System.Math.Ceiling((double)totalCount / pageSize);
            var products = await ser.GetAllProduct(page,pageSize);
            return View(products);
        }

        public async Task<ActionResult> Create()
        {
            ViewBag.Categories = await cser.GetAllCategory();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Product product)
        {
            try
            {
                int result = await ser.AddPrdouct(product);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorMessage = "Product Creation Failed";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            return View();
        }

        public async Task<ActionResult> Edit(int id)
        {
            var model = await ser.GetProductById(id);
            ViewBag.Categories = await cser.GetAllCategory();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Product product)
        {
            try
            {
                int result = await ser.UpdateProduct(product);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorMessage = "Product Updation Failed";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            return View();
        }

        public async Task<ActionResult> Delete(int id)
        {
            var model = await ser.GetProductById(id);
            ViewBag.Category = await cser.GetCategoryById(model.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<ActionResult> DeleteConfirm(int id)
        {
            try
            {
                int result = await ser.DeleteProduct(id);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorMessage = "Product Deletion Failed.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            return View();
        }
    }
}
