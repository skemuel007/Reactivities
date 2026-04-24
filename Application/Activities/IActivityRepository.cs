using Domain;

namespace Application.Activities;

public interface IActivityRepository
{
    IReadOnlyCollection<Activity> GetAll();
}
