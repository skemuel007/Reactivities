using Domain;

namespace Application.Activities;

public class ActivityService(IActivityRepository repository)
{
    public IReadOnlyCollection<Activity> GetActivities() => repository.GetAll();
}
