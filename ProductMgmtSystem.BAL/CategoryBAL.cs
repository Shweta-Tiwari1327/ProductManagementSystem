using ProductMgmtSystem.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMgmtSystem.BAL
{
    public class CategoryBAL
    {
        CategoryDAL dal = new CategoryDAL();
        #region GetCategories
        public List<Category> GetCategories()
        {
            return dal.GetAll();
        }
        #endregion

        #region Save
        public void Save(Category c)
        {
            dal.CategoryCUD("INSERT", c);
        }
        #endregion

        #region Update
        public void Update(Category c)
        {
            dal.CategoryCUD("UPDATE", c);
        }
        #endregion

        #region Delete
        public void Delete(int id)
        {
            dal.CategoryCUD("DELETE", new Category { CategoryId = id });
        }
        #endregion
    }

}
