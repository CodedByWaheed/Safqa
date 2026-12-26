using SAFQA_BL.Interfaces.Auth;
namespace SAFQA_API.Services;

public sealed class PasswordRecoveryWorker(
    IServiceScopeFactory scopes, ILogger<PasswordRecoveryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var processed = false;
            try
            {
                using var scope = scopes.CreateScope();
                processed = await scope.ServiceProvider
                    .GetRequiredService<IRecoveryDispatcher>().ProcessNextAsync(ct);
            }
            catch (Exception e)
            {
                // النوع فقط: قد تحمل رسالة المزود بيانات المستلم
                logger.LogError("Recovery delivery failed: {Error}", e.GetType().Name);
            }
            if (!processed) await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
    }
}