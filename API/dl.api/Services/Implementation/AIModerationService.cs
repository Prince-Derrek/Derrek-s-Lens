using dl.api.Services.Interfaces;

namespace dl.api.Services.Implementation
{
    public class AIModerationService : IAIModerationService
    {
        public Task<bool> IsContentSafeAsync(string content)
        {
            return Task.FromResult(true);
        }
    }
}
