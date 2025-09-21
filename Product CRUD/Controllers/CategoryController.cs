using Microsoft.AspNetCore.Mvc;
using Product_CRUD.Data;
using Product_CRUD.Models;
using Product_CRUD.Services;

namespace Product_CRUD.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService ser;
        public CategoryController(ICategoryService _ser)
        {
            ser = _ser;
        }
        public async Task<ActionResult> Index()
        {
            var model = await ser.GetAllCategory();
            return View(model);
        }
        public async Task<ActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Category category)
        {
            try
            {
                int result = await ser.AddCategory(category);
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ViewBag.ErrorMessage = "Category Creation Failed";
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
            return View(await ser.GetCategoryById(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Category category)
        {
            try
            {
                int result = await ser.UpdateCategory(category);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorMessage = "Category Editing Failed";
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
            return View(await ser.GetCategoryById(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<ActionResult> DeleteConfirm(int id)
        {
            try
            {
                int result = await ser.DeleteCategory(id);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorMessage = "Category Creation Failed";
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
