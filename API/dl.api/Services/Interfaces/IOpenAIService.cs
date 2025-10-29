
namespace dl.api.Services.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GenerateSummaryAsync(string longText);
    }
}
