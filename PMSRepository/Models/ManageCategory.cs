namespace PMSRepository.Models
{
    public class ManageCategory
    {
        
        public int CategoryID { get; set; }
        public int ProductId { get; set; }
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public string Status { get; set; }
        public int StatusID { get; set; }
    }
}
