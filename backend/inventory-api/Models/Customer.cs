using System.Numerics;

namespace inventory_api.Models
{
    public class Customer
    {
        public int customerid { get; set; }
        public string? firstname { get; set; }
        public string? lastname { get; set; }
        public string? email { get; set; }
        public string? phone{ get; set; }
        public DateTime registrationdate { get; set; }
}
}
