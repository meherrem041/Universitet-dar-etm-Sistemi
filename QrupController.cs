using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class QrupController : Controller
    {
        private readonly DBHelper _db;
        public QrupController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT q.*, f.FakültəAdı FROM Qruplar q LEFT JOIN Fakültələr f ON q.FakültəID=f.FakültəID");
            List<Qrup> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Qrup
                {
                    QrupID = Convert.ToInt32(row["QrupID"]),
                    QrupAdı = row["QrupAdı"].ToString()!,
                    FakültəID = Convert.ToInt32(row["FakültəID"]),
                    Kurs = Convert.ToInt32(row["Kurs"]),
                    FakültəAdı = row["FakültəAdı"].ToString()!
                });
            return View(list);
        }

        public IActionResult Əlavə()
        {
            ViewBag.Fakültələr = GetFakültələr();
            return View();
        }

        [HttpPost]
        public IActionResult Əlavə(Qrup q)
        {
            _db.ExecuteNonQuery("INSERT INTO Qruplar (QrupAdı, FakültəID, Kurs) VALUES (?, ?, ?)",
                new[] { new OleDbParameter("QrupAdı", q.QrupAdı),
                        new OleDbParameter("FakültəID", q.FakültəID),
                        new OleDbParameter("Kurs", q.Kurs) });
            return RedirectToAction("Index");
        }

        public IActionResult Redaktə(int id)
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM Qruplar WHERE QrupID=?",
                new[] { new OleDbParameter("id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            var row = dt.Rows[0];
            ViewBag.Fakültələr = GetFakültələr();
            return View(new Qrup
            {
                QrupID = Convert.ToInt32(row["QrupID"]),
                QrupAdı = row["QrupAdı"].ToString()!,
                FakültəID = Convert.ToInt32(row["FakültəID"]),
                Kurs = Convert.ToInt32(row["Kurs"])
            });
        }

        [HttpPost]
        public IActionResult Redaktə(Qrup q)
        {
            _db.ExecuteNonQuery("UPDATE Qruplar SET QrupAdı=?, FakültəID=?, Kurs=? WHERE QrupID=?",
                new[] { new OleDbParameter("QrupAdı", q.QrupAdı),
                        new OleDbParameter("FakültəID", q.FakültəID),
                        new OleDbParameter("Kurs", q.Kurs),
                        new OleDbParameter("QrupID", q.QrupID) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Qruplar WHERE QrupID=?",
                new[] { new OleDbParameter("id", id) });
            return RedirectToAction("Index");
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