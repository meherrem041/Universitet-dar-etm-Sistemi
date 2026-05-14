namespace UniversitetSistemi.Models
{
    public class DərsCədvəli
    {
        public int CədvəlID { get; set; }
        public int FənnID { get; set; }
        public int MüəllimID { get; set; }
        public int QrupID { get; set; }
        public string GünAdı { get; set; } = "";
        public string BaşlamaSaatı { get; set; } = "";
        public string BitisSaatı { get; set; } = "";
        public string Otaq { get; set; } = "";
        public string FənnAdı { get; set; } = "";
        public string MüəllimAdı { get; set; } = "";
        public string QrupAdı { get; set; } = "";
    }
}