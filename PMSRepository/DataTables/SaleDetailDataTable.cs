using PMSRepository.Models;
using System;
using System.Collections.Generic;
using System.Data;


namespace PMSRepository.DataTables
{
    public class SaleDetailDataTable
    {
        public DataTable DataTable { get; private set; }

        public SaleDetailDataTable()
        {
            DataTable = new DataTable();

            DataTable.Columns.Add(new DataColumn("sale_detail_id", typeof(long)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("product_id", typeof(int)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("quantity", typeof(int)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("price", typeof(long)) { AllowDBNull = true });
            DataTable.Columns.Add(new DataColumn("net_total", typeof(long)) { AllowDBNull = true });
        }

        public void FillDataTable(List<ManageSaleDetail> list)
        {
            if (list == null || list.Count == 0)
                return;
            DataRow currentRow;
            foreach (var currentObj in list)
            {
                currentRow = DataTable.NewRow();
                currentRow["sale_detail_id"] = currentObj.SaleDetailId;
                currentRow["product_id"] = currentObj.ProductID;
                currentRow["quantity"] = currentObj.Quantity;
                currentRow["price"] = currentObj.Price;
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
