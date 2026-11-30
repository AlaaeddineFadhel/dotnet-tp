using MongoDB.Bson;

namespace TP1.Models;

public class Review
{
    public ObjectId Id { get; set; }

    public int MovieId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public List<string> Tags { get; set; } = new();

    public bool Spoiler { get; set; } =false;
}