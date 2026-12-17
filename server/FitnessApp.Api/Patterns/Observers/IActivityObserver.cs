namespace FitnessApp.Api.Patterns.Observers;

public interface IActivityObserver
{
    Task OnActivityChangedAsync(int userId, CancellationToken cancellationToken);
}
