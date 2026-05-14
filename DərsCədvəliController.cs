using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class DərsCədvəliController : Controller
    {
        private readonly DBHelper _db;
        public DərsCədvəliController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT dc.*, f.FənnAdı, (m.Ad & ' ' & m.Soyad) AS MüəllimAdı, q.QrupAdı
                FROM ((DərsCədvəli dc
                LEFT JOIN Fənlər f ON dc.FənnID=f.FənnID)
                LEFT JOIN Müəllimlər m ON dc.MüəllimID=m.MüəllimID)
                LEFT JOIN Qruplar q ON dc.QrupID=q.QrupID");
            List<DərsCədvəli> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new DərsCədvəli
                {
                    CədvəlID = Convert.ToInt32(row["CədvəlID"]),
                    FənnID = Convert.ToInt32(row["FənnID"]),
                    MüəllimID = Convert.ToInt32(row["MüəllimID"]),
                    QrupID = Convert.ToInt32(row["QrupID"]),
                    GünAdı = row["GünAdı"].ToString()!,
                    BaşlamaSaatı = row["BaşlamaSaatı"].ToString()!,
                    BitisSaatı = row["BitisSaatı"].ToString()!,
                    Otaq = row["Otaq"].ToString()!,
                    FənnAdı = row["FənnAdı"].ToString()!,
                    MüəllimAdı = row["MüəllimAdı"].ToString()!,
                    QrupAdı = row["QrupAdı"].ToString()!
                });
            return View(list);
        }

        public IActionResult Əlavə()
        {
            ViewBag.Fənlər = GetFənlər();
            ViewBag.Müəllimlər = GetMüəllimlər();
            ViewBag.Qruplar = GetQruplar();
            return View();
        }

        [HttpPost]
        public IActionResult Əlavə(DərsCədvəli dc)
        {
            _db.ExecuteNonQuery(
                "INSERT INTO DərsCədvəli (FənnID, MüəllimID, QrupID, GünAdı, BaşlamaSaatı, BitisSaatı, Otaq) VALUES (?,?,?,?,?,?,?)",
                new[] { new OleDbParameter("FənnID", dc.FənnID),
                        new OleDbParameter("MüəllimID", dc.MüəllimID),
                        new OleDbParameter("QrupID", dc.QrupID),
                        new OleDbParameter("GünAdı", dc.GünAdı),
                        new OleDbParameter("BaşlamaSaatı", dc.BaşlamaSaatı),
                        new OleDbParameter("BitisSaatı", dc.BitisSaatı),
                        new OleDbParameter("Otaq", dc.Otaq) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM DərsCədvəli WHERE CədvəlID=?",
                new[] { new OleDbParameter("id", id) });
            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetFənlər()
        {
            DataTable dt = _db.ExecuteQuery("SELECT FənnID, FənnAdı FROM Fənlər");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem(row["FənnAdı"].ToString(), row["FənnID"].ToString()));
            return list;
        }

        private List<SelectListItem> GetMüəllimlər()
        {
            DataTable dt = _db.ExecuteQuery("SELECT MüəllimID, Ad, Soyad FROM Müəllimlər");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem($"{row["Ad"]} {row["Soyad"]}", row["MüəllimID"].ToString()));
            return list;
        }

        private List<SelectListItem> GetQruplar()
        {
            DataTable dt = _db.ExecuteQuery("SELECT QrupID, QrupAdı FROM Qruplar");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem(row["QrupAdı"].ToString(), row["QrupID"].ToString()));
            return list;
        }
    }
}