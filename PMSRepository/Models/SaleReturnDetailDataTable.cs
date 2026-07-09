using PMSRepository.Models;
using System.Data;
using System.Collections.Generic;
using System.Globalization;

namespace PMSRepository.DataTables
{
    public class SaleReturnDetailDataTable
    {
        public DataTable DataTable { get; set; }

        public SaleReturnDetailDataTable()
        {
            DataTable = new DataTable();
            DataTable.Columns.Add("ProductID", typeof(int));
            DataTable.Columns.Add("Quantity", typeof(decimal));
            DataTable.Columns.Add("SalePrice", typeof(decimal));
            DataTable.Columns.Add("NetAmount", typeof(decimal));
        }

        public void FillDataTable(List<ManageSaleDetail> list)
        {
            foreach (var item in list)
            {
                decimal qty = 0;
                decimal.TryParse(item.Quantity, NumberStyles.Any, CultureInfo.InvariantCulture, out qty);
                if (qty <= 0) continue; // skip zero-qty rows the UI shouldn't have sent anyway

                DataTable.Rows.Add(item.ProductID, qty, item.Price, qty * item.Price);
            }
        }
    }
}