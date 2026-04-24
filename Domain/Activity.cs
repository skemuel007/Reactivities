namespace Domain;

public class Activity
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public required string Title { get; init; }
    public DateTime Date { get; init; }
    public required string Description { get; init; }
    public required string Category { get; init; }
    public required string City { get; init; }
    public required string Venue { get; init; }

    public bool IsCancelled { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}
