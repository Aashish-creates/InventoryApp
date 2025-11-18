namespace inventory_api.Models
{
    public class Purchase
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? SupplierName { get; set; }
    }
}
