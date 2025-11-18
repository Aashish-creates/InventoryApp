namespace inventory_api.Models
{
    public class Bill
    {
        public int BillId { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BillDate { get; set; }
    }
}
