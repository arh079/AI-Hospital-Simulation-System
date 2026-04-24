using SimulationAPI.DTO;

namespace SimulationAPI.Services
{
    public interface IAIService
    {
        Task<string> SendRequestToAI(string systemPrompt, string userPrompt);
        Task<ResponseDto> ExtractSimulationData(string userMessage);
        Task<string> AnalyzeSimulation(SimulationAnalysisDto data);

        

    }
}
