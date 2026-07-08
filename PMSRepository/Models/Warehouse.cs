namespace PMSRepository.Models
{
    public class Warehouse : BaseEntity
    {
        public string WarehouseName { get; set; }

        public string Address { get; set; }

        public bool IsActive { get; set; }

    }
}
