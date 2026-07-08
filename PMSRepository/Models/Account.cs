namespace PMSRepository.Models
{
    public class Account : BaseEntity
    {
        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public int? ParentAccountId { get; set; }

        public string AccountType { get; set; }
    }
}
