namespace WebTechnology.Models
{
    public class Order
{
    public int Id { get; set; }

    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<OrderItem> Items { get; set; }

    public decimal TotalPrice { get; set; }
}
}