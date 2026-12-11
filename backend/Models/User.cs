namespace backend.Models;
/// <summary>Пользователь системы: менеджер, начальник участка или инженер.</summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Engineer";
    public string PasswordHash { get; set; } = string.Empty;
    public ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
    public ICollection<Order> AssignedOrders { get; set; } = new List<Order>();
}
