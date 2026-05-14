namespace UniversitetSistemi.Models
{
    public class Qiymət
    {
        public int QiymətID { get; set; }
        public int TələbəID { get; set; }
        public int FənnID { get; set; }
        public double Qiymət_ { get; set; }
        public DateTime TarixSaat { get; set; }
        public string İmtahanNövü { get; set; } = "";
        public string TələbəAdı { get; set; } = "";
        public string FənnAdı { get; set; } = "";
    }
}