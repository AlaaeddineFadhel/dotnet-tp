using Microsoft.Build.Framework;

namespace TP1.Models;

public class Rental
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime RentedAt { get; set; }
}