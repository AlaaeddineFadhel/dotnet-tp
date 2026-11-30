using TP1.Models;

namespace TP1.VM;

public class MovieDetailsVM
{
    public Movie movie {get; set;}
    public List<Review>? review {get; set;}
}