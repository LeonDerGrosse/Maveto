namespace Maveto.Models;

internal class Person
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    
    public List<Loan> Loan { get; set; } = new();
}