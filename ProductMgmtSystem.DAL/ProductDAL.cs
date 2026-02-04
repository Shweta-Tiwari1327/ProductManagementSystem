using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ProductMgmtSystem.DAL
{
    public class ProductDAL
    {
        Product_DBEntities db = new Product_DBEntities();

        #region Get all products
        public List<Product> GetAll()
        {
            var products = db.Products.ToList();
            foreach (var p in products)
            {
                p.Categories = db.ProductCategories.Where(pc => pc.ProductId == p.ProductId).Select(pc => pc.CategoryId).ToList();
            }
            return products;
        }

        public List<V_ProductReport> GetProductReport()
        {
            return db.V_ProductReport.ToList();
        }
        #endregion

        #region Get single product by Id
        public Product GetById(int id)
        {
            var product = db.Products.FirstOrDefault(p => p.ProductId == id);
            if (product != null)
            {
                product.Categories = db.ProductCategories.Where(pc => pc.ProductId == id).Select(pc => pc.CategoryId).ToList();
            }
            return product;
        }
        #endregion

        #region ProductCUD
        public void ProductCUD(string action, Product p)
        {
            string productName = string.IsNullOrEmpty(p.ProductName) ? "NULL" : "'" + p.ProductName + "'";
            string description = string.IsNullOrEmpty(p.Description) ? "NULL" : "'" + p.Description + "'";
            string quantity = p.Quantity > 0 ? p.Quantity.ToString() : "0";
            string price = p.Price.HasValue ? p.Price.Value.ToString() : "NULL";
            string categoryIds = (p.Categories != null && p.Categories.Any()) ? "'" + string.Join(",", p.Categories) + "'" : "NULL";
            string sql = "exec SP_AddEditDelete_Product '" + action + "', " + p.ProductId + ", " + productName + ", " + description + ", " + quantity + ", " + price + ", " + categoryIds;

            db.Database.ExecuteSqlCommand(sql);
        }
        #endregion

    }
}


