using Microsoft.Extensions.Logging;
using Quartz;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Job_Quartz
{
    public sealed class CleanupUnverifiedAccountsJob(
        IAccountRepository _accountRepository,
        ILogger<CleanupUnverifiedAccountsJob> _logger
        ) : IJob
    {

        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Begin the process of cleaning up unverified accounts...");
            var cutOffTime = DateTime.UtcNow.AddHours(-12);
            int totalDeleted = 0;
            int batchSize = 200;

            while (!context.CancellationToken.IsCancellationRequested)
            {
                int deletedInbatch = await _accountRepository.DeleteUnverifiedAccountsBatchAsync(
                    cutOffTime,
                    batchSize,
                    context.CancellationToken
                    );

                if(deletedInbatch == 0)
                {
                    break; //het du lieu can xoa
                }

                totalDeleted += deletedInbatch;
                _logger.LogInformation("Deleted {BatchCount} accounts in this batch...", deletedInbatch);
            }

            if (totalDeleted > 0)
            {
                _logger.LogInformation("Cleanup complete. A total of {Total} unverified accounts were deleted.", totalDeleted);
            }
        }
    }
}
