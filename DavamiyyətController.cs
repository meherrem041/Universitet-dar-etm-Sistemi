using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class DavamiyyətController : Controller
    {
        private readonly DBHelper _db;
        public DavamiyyətController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT d.*, (t.Ad & ' ' & t.Soyad) AS TələbəAdı, f.FənnAdı
                FROM (Davamiyyət d
                LEFT JOIN Tələbələr t ON d.TələbəID=t.TələbəID)
                LEFT JOIN Fənlər f ON d.FənnID=f.FənnID");
            List<Davamiyyət> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Davamiyyət
                {
                    DavamiyyətID = Convert.ToInt32(row["DavamiyyətID"]),
                    TələbəID = Convert.ToInt32(row["TələbəID"]),
                    FənnID = Convert.ToInt32(row["FənnID"]),
                    Tarix = Convert.ToDateTime(row["Tarix"]),
                    Status = row["Status"].ToString()!,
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
        public IActionResult Əlavə(Davamiyyət d)
        {
            _db.ExecuteNonQuery(
                "INSERT INTO Davamiyyət (TələbəID, FənnID, Tarix, Status) VALUES (?,?,?,?)",
                new[] { new OleDbParameter("TələbəID", d.TələbəID),
                        new OleDbParameter("FənnID", d.FənnID),
                        new OleDbParameter("Tarix", d.Tarix),
                        new OleDbParameter("Status", d.Status) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Davamiyyət WHERE DavamiyyətID=?",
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