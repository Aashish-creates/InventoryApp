namespace inventory_api.Models
{
    public class inventory
    {
        public int ProductId{ get; set; }
        public string? ProductName{ get; set; }
        public int StockAvailable { get; set; }
        public int Reorderstock { get; set; }   
    }
}
