using Application.Activities;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Activities;

public class ActivityRepository(AppDbContext context) : IActivityRepository
{
    public IReadOnlyCollection<Activity> GetAll() => context.Activities.AsNoTracking().ToList();
}
