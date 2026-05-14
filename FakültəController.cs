using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class FakültəController : Controller
    {
        private readonly DBHelper _db;
        public FakültəController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM Fakültələr");
            List<Fakültə> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Fakültə
                {
                    FakültəID = Convert.ToInt32(row["FakültəID"]),
                    FakültəAdı = row["FakültəAdı"].ToString()!,
                    Dekan = row["Dekan"].ToString()!
                });
            return View(list);
        }

        public IActionResult Əlavə() => View();

        [HttpPost]
        public IActionResult Əlavə(Fakültə f)
        {
            _db.ExecuteNonQuery("INSERT INTO Fakültələr (FakültəAdı, Dekan) VALUES (?, ?)",
                new[] { new OleDbParameter("FakültəAdı", f.FakültəAdı),
                        new OleDbParameter("Dekan", f.Dekan) });
            return RedirectToAction("Index");
        }

        public IActionResult Redaktə(int id)
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM Fakültələr WHERE FakültəID=?",
                new[] { new OleDbParameter("id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            var row = dt.Rows[0];
            return View(new Fakültə
            {
                FakültəID = Convert.ToInt32(row["FakültəID"]),
                FakültəAdı = row["FakültəAdı"].ToString()!,
                Dekan = row["Dekan"].ToString()!
            });
        }

        [HttpPost]
        public IActionResult Redaktə(Fakültə f)
        {
            _db.ExecuteNonQuery("UPDATE Fakültələr SET FakültəAdı=?, Dekan=? WHERE FakültəID=?",
                new[] { new OleDbParameter("FakültəAdı", f.FakültəAdı),
                        new OleDbParameter("Dekan", f.Dekan),
                        new OleDbParameter("FakültəID", f.FakültəID) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Fakültələr WHERE FakültəID=?",
                new[] { new OleDbParameter("id", id) });
            return RedirectToAction("Index");
        }
    }
}