using dl.api.Services.Interfaces;

namespace dl.api.Services.Implementation
{
    public class OpenAIService : IOpenAIService
    {
        public Task<string> GenerateSummaryAsync(string longText)
        {
            if (string.IsNullOrEmpty(longText))
            {
                return Task.FromResult("No content provided to summarize.");
            }

            string summary = longText.Length > 200 ? longText.Substring(0, 200) + "..." : longText;
            return Task.FromResult(summary);
        }
    }
}
