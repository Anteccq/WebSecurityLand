namespace WebSecurityLand.Alice.Models
{
    public class ShopViewModel
    {
        public List<ShopItem> Items { get; set; } = new();
        public string? SearchQuery { get; set; }
        public List<string> Categories { get; set; } = new();
    }
}
