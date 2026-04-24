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
            if (data == null)
                throw new Exception("DTO is null");

            return data.ScenarioType?.ToLower() switch
            {
                "triple" => await AnalyzeTriple(data),
                "inventory" => await AnalyzeInventory(data),
                _ => await AnalyzeBasic(data)
            };
        }
        private async Task<string> AnalyzeBasic(SimulationAnalysisDto data)
        {
            string serversInfo = data.NumberOfServers == 1 ? "Single server system":
                              $"Multi-server system with {data.NumberOfServers} servers";

            if (data.Basic == null)
                throw new Exception("Basic data missing");

            var b = data.Basic;

            string perServerUtil = b.ServerUtilizations != null
                ? string.Join(", ", b.ServerUtilizations)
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
                            System Type Info: {serversInfo}

                            Avg Wait: {b.AvgWait}
                            Avg Response: {b.AvgResponse}
                            Max Wait: {b.MaxWait}
                            Min Wait: {b.MinWait}
                            Total Time: {b.TotalTime}
                            Avg Utilization: {b.AvgUtilization}
                            Server Utilizations: {perServerUtil}
                             Tasks:
                            1. Evaluate system performance
                            3. Suggest practical improvements
                            4. Focus on Reducing waiting time";
                            

            return await SendRequestToAI(systemPrompt, userPrompt);
        }
        private async Task<string> AnalyzeTriple(SimulationAnalysisDto data)
        {
            string serversInfo = data.NumberOfServers == 1    ? "Single server system" : 
                $"Multi-server system with {data.NumberOfServers} servers";

            if (data.Triple == null)
                throw new Exception("Triple data missing");

            var t = data.Triple;

            if (data.Basic == null)
                throw new Exception("Basic data missing");

            var b = data.Basic;

            var systemPrompt = @"
                                You are a medical triage system expert.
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

                                System:
                                - Cardiologist
                                - Surgeon
                                - General

                                Focus on:
                                - Doctor utilization balance
                                - Patient distribution
                                - Bottlenecks
                                - Waiting time impact
                                ";

            var userPrompt = $@"
                                SYSTEM INFO:  {serversInfo}
                               
                                COMMON METRICS:

                                Avg Wait: {b.AvgWait}
                                Avg Response: {b.AvgResponse}
                                Max Wait: {b.MaxWait}
                                Min Wait: {b.MinWait}
                                Total Time: {b.TotalTime}
                                Total Patients: {t.TotalPatients}

                                DOCTOR UTILIZATION:

                                Cardiologist: {t.CardiologistUtilization}
                                Surgeon: {t.SurgeonUtilization}
                                General: {t.GeneralUtilization}

                                PATIENT DISTRIBUTION:

                                Cardiologist Patients: {t.CardiologistPatients}
                                Surgeon Patients: {t.SurgeonPatients}
                                General Patients: {t.GeneralPatients}
                                ";

            return await SendRequestToAI(systemPrompt, userPrompt);
        }
        private async Task<string> AnalyzeInventory(SimulationAnalysisDto data)
        {
            if (data.Inventory == null)
                throw new Exception("Inventory data missing");

            var i = data.Inventory;

            var systemPrompt = @"
                            You are an inventory optimization expert.

                            Focus on:
                            - EOQ (Economic Order Quantity)
                            - Profit optimization
                            - Service level
                            - Fill rate
                            - Unsold inventory

                            Give short actionable recommendations.
                             - Include numbers when possible
                             - Do NOT give general advice
                             - All recommendations must be numbered like:
                              1.
                              2.
                              3.
                            ";

            var userPrompt = $@"
                            INVENTORY RESULTS:
                           
                            Optimal Order Quantity: {i.OptimalOrderQuantity}
                            Critical Ratio: {i.CriticalRatio}

                            STATISTICS:

                            Total Profit: {i.TotalProfit}
                            Avg Profit/Day: {i.AvgProfitPerDay}
                            Service Level: {i.ServiceLevel}
                            Total Unsold: {i.TotalUnsold}
                            Fill Rate: {i.FillRate}
                            Profit Margin: {i.ProfitMargin}
                            ";

            return await SendRequestToAI(systemPrompt, userPrompt);
        }

    }
}
