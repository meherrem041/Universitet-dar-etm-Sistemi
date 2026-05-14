namespace UniversitetSistemi.Models
{
    public class Qrup
    {
        public int QrupID { get; set; }
        public string QrupAdı { get; set; } = "";
        public int FakültəID { get; set; }
        public int Kurs { get; set; }
        public string FakültəAdı { get; set; } = "";
    }
}