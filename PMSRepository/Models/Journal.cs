using System;

namespace PMSRepository.Models
{
    public class Journal : BaseEntity
    {
        public string VoucherNo { get; set; }

        public DateTime JournalDate { get; set; }

        public string Remarks { get; set; }
    }
}
