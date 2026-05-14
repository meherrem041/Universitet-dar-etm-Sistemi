using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class QiymətController : Controller
    {
        private readonly DBHelper _db;
        public QiymətController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT q.*, (t.Ad & ' ' & t.Soyad) AS TələbəAdı, f.FənnAdı
                FROM (Qiymətlər q
                LEFT JOIN Tələbələr t ON q.TələbəID=t.TələbəID)
                LEFT JOIN Fənlər f ON q.FənnID=f.FənnID");
            List<Qiymət> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Qiymət
                {
                    QiymətID = Convert.ToInt32(row["QiymətID"]),
                    TələbəID = Convert.ToInt32(row["TələbəID"]),
                    FənnID = Convert.ToInt32(row["FənnID"]),
                    Qiymət_ = Convert.ToDouble(row["Qiymət"]),
                    TarixSaat = Convert.ToDateTime(row["TarixSaat"]),
                    İmtahanNövü = row["İmtahanNövü"].ToString()!,
                    TələbəAdı = row["TələbəAdı"].ToString()!,
                    FənnAdı = row["FənnAdı"].ToString()!
                });
            return View(list);
        }

        public IActionResult Əlavə()
        {
            ViewBag.Tələbələr = GetTələbələr();
            ViewBag.Fənlər = GetFənlər();
            return View();
        }

        [HttpPost]
        public IActionResult Əlavə(Qiymət q)
        {
            _db.ExecuteNonQuery(
                "INSERT INTO Qiymətlər (TələbəID, FənnID, Qiymət, TarixSaat, İmtahanNövü) VALUES (?,?,?,?,?)",
                new[] { new OleDbParameter("TələbəID", q.TələbəID),
                        new OleDbParameter("FənnID", q.FənnID),
                        new OleDbParameter("Qiymət", q.Qiymət_),
                        new OleDbParameter("TarixSaat", q.TarixSaat),
                        new OleDbParameter("İmtahanNövü", q.İmtahanNövü) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Qiymətlər WHERE QiymətID=?",
                new[] { new OleDbParameter("id", id) });
            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetTələbələr()
        {
            DataTable dt = _db.ExecuteQuery("SELECT TələbəID, Ad, Soyad FROM Tələbələr");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem($"{row["Ad"]} {row["Soyad"]}", row["TələbəID"].ToString()));
            return list;
        }

        private List<SelectListItem> GetFənlər()
        {
            DataTable dt = _db.ExecuteQuery("SELECT FənnID, FənnAdı FROM Fənlər");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem(row["FənnAdı"].ToString(), row["FənnID"].ToString()));
            return list;
        }
    }
}