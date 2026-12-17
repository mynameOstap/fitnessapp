namespace FitnessApp.Api.Patterns.Observers;

public class ActivityPublisher(IEnumerable<IActivityObserver> observers)
{
    public async Task NotifyAsync(int userId, CancellationToken cancellationToken)
    {
        foreach (var observer in observers)
        {
            await observer.OnActivityChangedAsync(userId, cancellationToken);
        }
    }
}
