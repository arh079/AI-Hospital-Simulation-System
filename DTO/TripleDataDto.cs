namespace SimulationAPI.DTO
{
    public class TripleDataDto
    {
        public double CardiologistUtilization { get; set; }
        public double SurgeonUtilization { get; set; }
        public double GeneralUtilization { get; set; }

        public int TotalPatients { get; set; }
        public int CardiologistPatients { get; set; }
        public int SurgeonPatients { get; set; }
        public int GeneralPatients { get; set; }
    }
}
