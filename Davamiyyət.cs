namespace UniversitetSistemi.Models
{
    public class Davamiyyət
    {
        public int DavamiyyətID { get; set; }
        public int TələbəID { get; set; }
        public int FənnID { get; set; }
        public DateTime Tarix { get; set; }
        public string Status { get; set; } = "";
        public string TələbəAdı { get; set; } = "";
        public string FənnAdı { get; set; } = "";
    }
}