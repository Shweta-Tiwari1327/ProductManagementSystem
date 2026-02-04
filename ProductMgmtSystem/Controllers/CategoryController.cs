using ProductMgmtSystem.BAL;
using ProductMgmtSystem.DAL;
using System.Linq;
using System.Web.Mvc;

namespace ProductMgmtSystem.Controllers
{
    public class CategoryController : Controller
    {
        CategoryBAL bal = new CategoryBAL();

        #region Report
        public ActionResult Index()
        {
            var list = bal.GetCategories();
            return View(list);
        }
        #endregion

        #region Create
        public ActionResult Create()
        {
            return PartialView("_CategoryForm", new Category());
        }

        [HttpPost]
        public ActionResult Create(Category c)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_CategoryForm", c);
            }

            bal.Save(c);
            TempData["msg"] = "Category added successfully!";
            return RedirectToAction("Index");
        }
        #endregion

        #region Edit
        public ActionResult Edit(int id)
        {
            var cat = bal.GetCategories().FirstOrDefault(x => x.CategoryId == id);
            if (cat == null) return HttpNotFound();
            return PartialView("_CategoryForm", cat);
        }

        [HttpPost]
        public ActionResult Edit(Category cat)
        {
            if (!ModelState.IsValid)
            {
                return PartialView("_CategoryForm", cat);
            }

            bal.Update(cat);
            TempData["msg"] = "Category updated successfully!";
            return RedirectToAction("Index");
        }
        #endregion

        #region Delete
        public ActionResult Delete(int id)
        {
            bal.Delete(id);
            TempData["msg"] = "Category deleted successfully!";
            return RedirectToAction("Index");
        }
        #endregion
    }
}





