using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public static class DbInitializer
{
    public static async Task SeedData(AppDbContext context)
    {
        if (await context.Activities.AnyAsync()) return;

        var activities = new List<Activity>
        {
            new()
            {
                Title = "Past Activity 1",
                Date = DateTime.UtcNow.AddMonths(-2),
                Description = "Activity two months ago",
                Category = "drinks",
                City = "London",
                Venue = "The Lamb and Flag, 33 Rose Street, London, WC2E 9EB",
                Latitude = 51.51171665,
                Longitude = -0.1256611057818921
            },
            new()
            {
                Title = "Past Activity 2",
                Date = DateTime.UtcNow.AddMonths(-1),
                Description = "Activity one month ago",
                Category = "culture",
                City = "Paris",
                Venue = "Louvre Museum, Rue de Rivoli, Paris, 75001",
                Latitude = 48.8611473,
                Longitude = 2.33802768704666
            },
            new()
            {
                Title = "Future Activity 1",
                Date = DateTime.UtcNow.AddMonths(1),
                Description = "Activity one month in future",
                Category = "culture",
                City = "London",
                Venue = "Natural History Museum, Cromwell Road, London, SW7 5BD",
                Latitude = 51.496510900000004,
                Longitude = -0.17600190725447445
            },
            new()
            {
                Title = "Future Activity 2",
                Date = DateTime.UtcNow.AddMonths(2),
                Description = "Activity two months in future",
                Category = "music",
                City = "London",
                Venue = "The O2, Peninsula Square, London, SE10 0DX",
                Latitude = 51.502936649999995,
                Longitude = 0.0032029278126681844
            },
            new()
            {
                Title = "Future Activity 3",
                Date = DateTime.UtcNow.AddMonths(3),
                Description = "Activity three months in future",
                Category = "drinks",
                City = "London",
                Venue = "The Mayflower, 117 Rotherhithe Street, London, SE16 4NF",
                Latitude = 51.501778,
                Longitude = -0.053577
            },
            new()
            {
                Title = "Future Activity 4",
                Date = DateTime.UtcNow.AddMonths(4),
                Description = "Activity four months in future",
                Category = "drinks",
                City = "London",
                Venue = "The Blackfriar, 174 Queen Victoria Street, London, EC4V 4EG",
                Latitude = 51.512146650000005,
                Longitude = -0.10364680647106028
            },
            new()
            {
                Title = "Future Activity 5",
                Date = DateTime.UtcNow.AddMonths(5),
                Description = "Activity five months in future",
                Category = "culture",
                City = "Paris",
                Venue = "Musée d'Orsay, 1 Rue de la Légion d'Honneur, Paris, 75007",
                Latitude = 48.8599383,
                Longitude = 2.3265614
            },
            new()
            {
                Title = "Future Activity 6",
                Date = DateTime.UtcNow.AddMonths(6),
                Description = "Activity six months in future",
                Category = "music",
                City = "London",
                Venue = "Roundhouse, Chalk Farm Road, London, NW1 8EH",
                Latitude = 51.5432505,
                Longitude = -0.15197608174931165
            },
            new()
            {
                Title = "Future Activity 7",
                Date = DateTime.UtcNow.AddMonths(7),
                Description = "Activity seven months in future",
                Category = "travel",
                City = "London",
                Venue = "Tower Bridge, Tower Bridge Road, London, SE1 2UP",
                Latitude = 51.5054564,
                Longitude = -0.07535649999999999
            },
            new()
            {
                Title = "Future Activity 8",
                Date = DateTime.UtcNow.AddMonths(8),
                Description = "Activity eight months in future",
                Category = "film",
                City = "London",
                Venue = "BFI Southbank, Belvedere Road, London, SE1 8XT",
                Latitude = 51.5066969,
                Longitude = -0.1155361
            }
        };

        context.Activities.AddRange(activities);

        await context.SaveChangesAsync();
    }
}
