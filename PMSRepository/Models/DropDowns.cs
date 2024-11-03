using PMSRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.Models
{
  public  class DropDowns
    {
        public List<ManageCategory> GetCategory()
        {
            return CategoryRepository.GetCategory(0);
        }
        public List<ManageCompany> GetCompany()
        {
            return CompanyRepository.GetCompany(0);
        }
        //public List<ManageSupplier> GetSupplier()
        //{
        //    return SupplierRepository.GetSupplier(0);
        //}
        public List<Product> GetProductdropdwon()
        {
            return ProductRepository.GetProductdropdown(null,0);
        }
        //public List<Product> GetProduct()
        //{
        //    return ProductRepository.GetProduct();
        //}
        //public List<ManageDeliveryBoy> GetDeliveryBoy()
        //{
        //    return DeliveryBoyRepository.GetDeliveryBoy(0);
        //}
        public List<ManageExpenseHead> GetExpenseHead()
        {
            return ExpenseHeadRepository.GetExpenseHead(0);
        }
        //public List<ManageSubMenu> GetSubMenu()
        //{
        //    return SubMenuRepository.GetAllSubMenuList(0);
        //}
        public List<ManageExpenseName> GetExpenseName()
        {
            return ExpenseNameRepository.GetExpenseNameDropDown(0);
        }
    }
}
