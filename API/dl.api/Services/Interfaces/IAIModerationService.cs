namespace dl.api.Services.Interfaces
{
    public interface IAIModerationService
    {
        Task<bool> IsContentSafeAsync(string content);
    }
}
