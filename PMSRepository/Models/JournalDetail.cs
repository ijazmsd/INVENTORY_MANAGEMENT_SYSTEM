namespace PMSRepository.Models
{
    public class JournalDetail : BaseEntity
    {
        public long JournalId { get; set; }

        public int AccountId { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }
    }
}
