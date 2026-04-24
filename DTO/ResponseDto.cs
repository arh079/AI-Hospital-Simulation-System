namespace SimulationAPI.DTO
{
    public class ResponseDto
    {

        public required string ScenarioType { get; set; }

        public int? NumberOfPatients { get; set; }
        public List<int>? InterArrivalTimes { get; set; }
        public List<int>? ServiceTimes { get; set; }
        public int? NumberOfDoctors { get; set; }

        public List<PatientDto>? Patients { get; set; }

        // 🟩 inventory
        public int? NumberOfDays { get; set; }
        public int? CostPerUnit { get; set; }
        public int? SellingPrice { get; set; }
        public int? SalvageValue { get; set; }
        public List<int>? DemandRange { get; set; }
    }
}
