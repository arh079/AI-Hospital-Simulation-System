using SimulationAPI.DTO;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;


namespace SimulationAPI.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public AIService(HttpClient _httpClient, IConfiguration _configuration)
        {
            httpClient = _httpClient;
            configuration = _configuration;
        }

        public async Task<string> SendRequestToAI(string systemPrompt, string userPrompt)
        {
            var apiKey = configuration["OpenRouter:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("API KEY IS NULL");
            }
            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            httpClient.DefaultRequestHeaders.Add("HTTP-Referer", "http://chatbotapi.runasp.net");
            httpClient.DefaultRequestHeaders.Add("X-Title", "SimuAPI");

            var requestBody = new
            {
                model = "openrouter/free",
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                }
            };

            var content = JsonSerializer.Serialize(requestBody);

            var response = await httpClient.PostAsync(
                "https://openrouter.ai/api/v1/chat/completions",
                new StringContent(content, Encoding.UTF8, "application/json"));

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new ApplicationException($"Error: {response.StatusCode} - {responseBody}");

            using var doc = JsonDocument.Parse(responseBody);

            if (!doc.RootElement.TryGetProperty("choices", out var choices))
            {
                throw new ApplicationException($"Unexpected response: {responseBody}");
            }

            var aiContent = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            aiContent = aiContent
                  .Replace("```", "")
                  .Replace("```", "")
                  .Trim();

            return aiContent;
        }

        public async Task<ResponseDto> ExtractSimulationData(string message)
        {

            var systemPrompt = @"
                                You are a simulation data extractor.

                                There are THREE possible scenarios:

                                 1) BASIC HOSPITAL SCENARIO:
                                    - If servicetime is range return 'Random Values from range'
                                   Extract:
                                    - numberOfPatients (integer)
                                    - interArrivalTimes (array of integers in minutes)
                                    - serviceTimes (array of integers in minutes, The length is numberOfPatients )
                                    - numberOfDoctors (integer)
                                   Return format:
                                    {
                                      ""scenarioType"": ""basic"",
                                      ""numberOfPatients"": int,
                                      ""interArrivalTimes"": [int, int, ...],
                                      ""serviceTimes"": [int, int, ...],
                                      ""numberOfDoctors"": int
                                    }

                                 2) TRIAGE DOCTORS SCENARIO:
                                     - If servicetime is range return 'Random Values from range'
                                    Extract a list of patients.
                                    For EACH patient return:
                                    - interArrivalTime (integer)
                                    - doctorType (string, e.g. General, Cardiologist, Surgeon)
                                    - serviceTime (integer)
                                    Return format:
                                    {
                                      ""scenarioType"": ""triple"",
                                      ""patients"": [
                                        {
                                          ""interArrivalTime"": int,
                                          ""doctorType"": ""string"",
                                          ""serviceTime"": int
                                        }
                                      ]
                                    }

                                 3) MEDICINE INVENTORY SCENARIO:
                                   Extract:
                                    - numberOfDays (integer)
                                    - costPerUnit (integer)
                                    - sellingPrice (integer)
                                    - salvageValue (integer)
                                    - demandRange (array of two integers [min, max])

                                    Return format:
                                    {
                                      ""scenarioType"": ""inventory"",
                                      ""numberOfDays"": int,
                                      ""costPerUnit"": int,
                                      ""sellingPrice"": int,
                                      ""salvageValue"": int,
                                      ""demandRange"": [int, int]
                                    }

                                 Rules:
                                    - Detect scenario automatically
                                    - First interarrival = arrival time
                                    - Default doctorType(General)
                                    - DO NOT include null fields
                                    - DO NOT include unrelated fields
                                    - Return ONLY JSON
                                    - DO NOT change property names.
                                    - DO NOT use markdown.
                                    - DO NOT add text.";

            var aiContent = await SendRequestToAI(systemPrompt, message);

            var result = JsonSerializer.Deserialize<ResponseDto>(
                 aiContent, new JsonSerializerOptions
                         {
                              PropertyNameCaseInsensitive = true
                         });

            if (result == null)
                throw new Exception("Deserialization failed");

            return result;

          
        }
        public async Task<string> AnalyzeSimulation(SimulationAnalysisDto data)
        {
            string serversInfo = data.NumberOfServers == 1 ? "Single server system"
        :                        $"Multi-server system with {data.NumberOfServers} servers";

            string perServerUtil = data.ServerUtilizations != null
                ? string.Join(", ", data.ServerUtilizations)
                : "N/A";

            var systemPrompt = @"
                               - You are a hospital operations optimization expert.
                               - You must provide SPECIFIC and ACTIONABLE recommendations
                               - Do NOT give general advice
                               - Every recommendation must include a clear action
                               - Include numbers when possible
                               - Mention exact improvements (e.g. increase servers, reduce service time by X%)
                               - Be concise
                               - All recommendations must be numbered like:
                                 1.
                                 2.
                                 3.
                               - Do not use markdown.    
                               - Do not add text
                               - Do not use sumbols like *, \ and / ";

            var userPrompt = $@"
                            System Type:   {serversInfo}
                           
                        Simulation Results:
                        - Average Waiting Time: {data.AvgWait}
                        - Average Response Time: {data.AvgResponse}
                        - Max Waiting Time: {data.MaxWait}
                        - Min Waiting Time: {data.MinWait}
                        - Total Time: {data.TotalTime}
                        - Average Utilization: {data.AvgUtilization}
                        - Server Utilizations: {perServerUtil}

                        Tasks:
                        1. Evaluate system performance
                        3. Suggest practical improvements
                        4. Focus on Reducing waiting time";


            return await SendRequestToAI(systemPrompt, userPrompt);
        }
    }
}
