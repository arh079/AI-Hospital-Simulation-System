namespace SimulationAPI.DTO
{
    public class InventoryDataDto
    {
        public int OptimalOrderQuantity { get; set; }
        public double CriticalRatio { get; set; }

        public double TotalProfit { get; set; }
        public double AvgProfitPerDay { get; set; }
        public double ServiceLevel { get; set; }
        public int TotalUnsold { get; set; }
        public double FillRate { get; set; }
        public double ProfitMargin { get; set; }
    }
}
