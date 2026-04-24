namespace SimulationAPI.DTO
{
    public class BasicDataDto
    {
        public double AvgWait { get; set; }
        public double AvgResponse { get; set; }
        public int MaxWait { get; set; }
        public int MinWait { get; set; }
        public int TotalTime { get; set; }

        public double AvgUtilization { get; set; }


        public List<double>? ServerUtilizations { get; set; }
    }
}
