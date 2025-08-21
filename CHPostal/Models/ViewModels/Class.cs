namespace CHPostal.Models.ViewModels
{
    public class DollReportRow
    {
        public int DollId { get; set; }
        public string Doll { get; set; } = string.Empty;
        public int TotalSent { get; set; }
        public int DistinctClients { get; set; }
    }
}