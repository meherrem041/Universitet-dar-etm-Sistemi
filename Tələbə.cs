namespace UniversitetSistemi.Models
{
    public class Tələbə
    {
        public int TələbəID { get; set; }
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string AtaAdı { get; set; } = "";
        public DateTime DoğumTarixi { get; set; }
        public string Cins { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Ünvan { get; set; } = "";
        public DateTime QeydiyyatTarixi { get; set; }
        public int FakültəID { get; set; }
        public int QrupID { get; set; }

        // Əlavə göstərmək üçün
        public string FakültəAdı { get; set; } = "";
        public string QrupAdı { get; set; } = "";
    }
}