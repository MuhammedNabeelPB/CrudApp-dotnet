namespace CrudApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;  // fix warning
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}