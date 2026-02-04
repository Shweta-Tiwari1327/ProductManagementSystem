using ProductMgmtSystem.BAL;
using ProductMgmtSystem.DAL;
using System.Web.Mvc;

namespace ProductMgmtSystem.Controllers
{
    public class ProductController : Controller
    {
        ProductBAL bal = new ProductBAL();
        CategoryBAL catBal = new CategoryBAL();

        #region Report
        public ActionResult Index()
        {
            var list = bal.GetProductReport();
            return View(list);
        }
        #endregion

        #region Create
        public ActionResult Create()
        {
            ViewBag.Categories = new SelectList(catBal.GetCategories(), "CategoryId", "CategoryName");
            return View("Create", new Product());
        }

        [HttpPost]
        public ActionResult Create(Product p)
        {
            if (ModelState.IsValid)
            {
                bal.Save(p);
                TempData["msg"] = "Product added successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(catBal.GetCategories(), "CategoryId", "CategoryName");
            return View("Create", p);
        }
        #endregion

        #region Edit
        public ActionResult Edit(int id)
        {
            var product = bal.GetProductById(id);
            if (product == null) return HttpNotFound();

            ViewBag.Categories = new SelectList(catBal.GetCategories(), "CategoryId", "CategoryName");
            return View("Create", product);
        }

        [HttpPost]
        public ActionResult Edit(Product p)
        {
            if (ModelState.IsValid)
            {
                bal.Update(p);
                TempData["msg"] = "Product updated successfully!";
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(catBal.GetCategories(), "CategoryId", "CategoryName");
            return View("Create", p);
        }
        #endregion

        #region Delete
        public ActionResult Delete(int id)
        {
            bal.Delete(id);
            TempData["msg"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
        #endregion 
    }
}