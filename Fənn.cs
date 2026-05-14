namespace UniversitetSistemi.Models
{
    public class Fənn
    {
        public int FənnID { get; set; }
        public string FənnAdı { get; set; } = "";
        public int Kredit { get; set; }
        public int MüəllimID { get; set; }
        public int FakültəID { get; set; }
        public string MüəllimAdı { get; set; } = "";
        public string FakültəAdı { get; set; } = "";
    }
}