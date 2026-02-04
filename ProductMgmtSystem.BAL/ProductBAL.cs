using System.Collections.Generic;
using System.Text.RegularExpressions;
using ProductMgmtSystem.DAL;

namespace ProductMgmtSystem.BAL
{
    public class ProductBAL
    {
        ProductDAL dal = new ProductDAL();

        #region GetProducts
        public List<Product> GetProducts()
        {
            return dal.GetAll();
        }
        #endregion

        #region GetProductById
        public Product GetProductById(int id)
        {
            return dal.GetById(id);
        }
        #endregion

        #region Save
        public void Save(Product p)
        {
            dal.ProductCUD("INSERT", p);
        }
        #endregion

        #region Update
        public void Update(Product p)
        {
            dal.ProductCUD("UPDATE", p);
        }
        #endregion

        #region Delete
        public void Delete(int id)
        {
            dal.ProductCUD("DELETE", new Product { ProductId = id });
        }
        #endregion

        #region GetProductReport
        public List<V_ProductReport> GetProductReport()
        {
            return dal.GetProductReport();
        }
        #endregion
    }
}
