namespace UniversitetSistemi.Models
{
    public class Müəllim
    {
        public int MüəllimID { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefon { get; set; } = "";
        public int FakültəID { get; set; }
        public string Vəzifə { get; set; } = "";
        public decimal Maaş { get; set; }
        public string FakültəAdı { get; set; } = "";
    }
}