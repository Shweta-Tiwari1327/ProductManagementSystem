using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace ProductMgmtSystem.DAL
{
    public class CategoryDAL
    {
        Product_DBEntities db = new Product_DBEntities();
        #region GetAll
        public List<Category> GetAll()
        {
            return db.Categories.ToList();
        }
        #endregion

        #region CategoryCUD
        public void CategoryCUD(string action, Category cat)
        {
            string categoryName = string.IsNullOrEmpty(cat.CategoryName)? "NULL" : "'" + cat.CategoryName + "'";
            string description = string.IsNullOrEmpty(cat.Description) ? "NULL" : "'" + cat.Description + "'";
            string sql ="exec SP_AddEditDelete_Category '" + action + "', " + cat.CategoryId + ", " +categoryName + ", " +description;
            db.Database.ExecuteSqlCommand(sql);
        }
        #endregion 
    }
}

