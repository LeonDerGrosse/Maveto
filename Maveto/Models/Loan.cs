namespace Maveto.Models;

internal class Loan
{
    public Guid Id { get; set; }
    public bool IsReturned { get; set; }
    public DateTime LoanStartDate { get; set; }
    public DateTime LoanEndDate { get; set; }

    public Person Person { get; set; } = null!;
    public Guid PersonId { get; set; }
    
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;


}