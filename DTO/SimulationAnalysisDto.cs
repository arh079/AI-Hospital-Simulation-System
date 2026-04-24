namespace SimulationAPI.DTO
{
    public class SimulationAnalysisDto
    {
        public required string ScenarioType { get; set; }
        public int? NumberOfServers { get; set; }


        // scenario payloads
        public BasicDataDto? Basic {  get; set; }
        public TripleDataDto? Triple { get; set; }
        public InventoryDataDto? Inventory { get; set; }

    }
}
