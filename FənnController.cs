using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class FənnController : Controller
    {
        private readonly DBHelper _db;
        public FənnController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT f.*, (m.Ad & ' ' & m.Soyad) AS MüəllimAdı, fk.FakültəAdı
                FROM (Fənlər f
                LEFT JOIN Müəllimlər m ON f.MüəllimID=m.MüəllimID)
                LEFT JOIN Fakültələr fk ON f.FakültəID=fk.FakültəID");
            List<Fənn> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Fənn
                {
                    FənnID = Convert.ToInt32(row["FənnID"]),
                    FənnAdı = row["FənnAdı"].ToString()!,
                    Kredit = Convert.ToInt32(row["Kredit"]),
                    MüəllimID = Convert.ToInt32(row["MüəllimID"]),
                    FakültəID = Convert.ToInt32(row["FakültəID"]),
                    MüəllimAdı = row["MüəllimAdı"].ToString()!,
                    FakültəAdı = row["FakültəAdı"].ToString()!
                });
            return View(list);
        }

        public IActionResult Əlavə()
        {
            ViewBag.Müəllimlər = GetMüəllimlər();
            ViewBag.Fakültələr = GetFakültələr();
            return View();
        }

        [HttpPost]
        public IActionResult Əlavə(Fənn f)
        {
            _db.ExecuteNonQuery("INSERT INTO Fənlər (FənnAdı, Kredit, MüəllimID, FakültəID) VALUES (?,?,?,?)",
                new[] { new OleDbParameter("FənnAdı", f.FənnAdı),
                        new OleDbParameter("Kredit", f.Kredit),
                        new OleDbParameter("MüəllimID", f.MüəllimID),
                        new OleDbParameter("FakültəID", f.FakültəID) });
            return RedirectToAction("Index");
        }

        public IActionResult Redaktə(int id)
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM Fənlər WHERE FənnID=?",
                new[] { new OleDbParameter("id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            var row = dt.Rows[0];
            ViewBag.Müəllimlər = GetMüəllimlər();
            ViewBag.Fakültələr = GetFakültələr();
            return View(new Fənn
            {
                FənnID = Convert.ToInt32(row["FənnID"]),
                FənnAdı = row["FənnAdı"].ToString()!,
                Kredit = Convert.ToInt32(row["Kredit"]),
                MüəllimID = Convert.ToInt32(row["MüəllimID"]),
                FakültəID = Convert.ToInt32(row["FakültəID"])
            });
        }

        [HttpPost]
        public IActionResult Redaktə(Fənn f)
        {
            _db.ExecuteNonQuery("UPDATE Fənlər SET FənnAdı=?, Kredit=?, MüəllimID=?, FakültəID=? WHERE FənnID=?",
                new[] { new OleDbParameter("FənnAdı", f.FənnAdı),
                        new OleDbParameter("Kredit", f.Kredit),
                        new OleDbParameter("MüəllimID", f.MüəllimID),
                        new OleDbParameter("FakültəID", f.FakültəID),
                        new OleDbParameter("FənnID", f.FənnID) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Fənlər WHERE FənnID=?",
                new[] { new OleDbParameter("id", id) });
            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetMüəllimlər()
        {
            DataTable dt = _db.ExecuteQuery("SELECT MüəllimID, Ad, Soyad FROM Müəllimlər");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem($"{row["Ad"]} {row["Soyad"]}", row["MüəllimID"].ToString()));
            return list;
        }

        private List<SelectListItem> GetFakültələr()
        {
            DataTable dt = _db.ExecuteQuery("SELECT FakültəID, FakültəAdı FROM Fakültələr");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem(row["FakültəAdı"].ToString(), row["FakültəID"].ToString()));
            return list;
        }
    }
}