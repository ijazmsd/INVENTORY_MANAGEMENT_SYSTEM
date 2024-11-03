using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMSRepository.DataTables
{
    public class PurchaseDetailDataTable
    {
        public DataTable DataTable { get; private set; }

        public PurchaseDetailDataTable()
        {
            DataTable = new DataTable();

            DataTable.Columns.Add(new DataColumn("purchase_detail_id", typeof(long)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("product_id", typeof(int)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("quantity", typeof(int)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("DiscountInpercentage", typeof(decimal)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("purchaseprice", typeof(long)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("bonus", typeof(int)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("saleprice", typeof(long)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("net_total", typeof(long)) { AllowDBNull = true });
        }

        public void FillDataTable(List<ManagePurchaseDetail> list)
        {
            if (list == null || list.Count == 0)
                return;
            DataRow currentRow;
            foreach (var currentObj in list)
            {
                currentRow = DataTable.NewRow();
                currentRow["purchase_detail_id"] = currentObj.PurchaseDetailID;
                currentRow["product_id"] = currentObj.ProductID;
                currentRow["quantity"] = currentObj.Quantity;
                currentRow["discountinpercentage"] = currentObj.DiscountInPercentage;
                currentRow["saleprice"] = currentObj.SalePrice;
                currentRow["bonus"] = currentObj.Bonus;
                currentRow["purchaseprice"] = currentObj.PurchasePrice;
                currentRow["net_total"] = currentObj.NetTotal;
                DataTable.Rows.Add(currentRow);
            }
        }

        public void Dispose()
        {
            if (DataTable == null)
                return;

            DataTable.Dispose();
            DataTable = null;
        }
    }
}
