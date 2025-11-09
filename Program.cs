using System.Text;
using System.Text.Json;

namespace HuggingFace.REST
{
    class Program
    {
        static async Task Main()
        {
            string apiKey = Environment.GetEnvironmentVariable("HUGGINGFACE_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                Console.WriteLine("Please set the HUGGINGFACE_API_KEY environment variable first.");
                return;
            }

            string model = "facebook/bart-large-cnn"; // Hugging Face model for summarization

            Console.WriteLine("Enter text to summarize:");
            string input = Console.ReadLine();

            string summary = await GetSummaryAsync(apiKey, model, input);

            Console.WriteLine("\n--- Summary ---");
            Console.WriteLine(summary);
        }

        static async Task<string> GetSummaryAsync(string apiKey, string model, string text)
        {
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new { inputs = text };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            string url = $"https://api-inference.huggingface.co/models/{model}";
            var response = await httpClient.PostAsync(url, content);
            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return $"Error: {response.StatusCode}\nDetails: {responseText}";
            }

            try
            {
                var summaries = JsonSerializer.Deserialize<List<SummaryResponse>>(responseText);
                return summaries?[0].SummaryText ?? "No summary returned.";
            }
            catch
            {
                return $"Unexpected response format:\n{responseText}";
            }
        }
    }
}