namespace Itsmi.Api.Entities;

public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; } = null!; // That tells the compiler "I promise EF will set this."
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!; 
}