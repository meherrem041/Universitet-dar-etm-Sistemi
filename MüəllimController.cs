using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class MüəllimController : Controller
    {
        private readonly DBHelper _db;
        public MüəllimController(DBHelper db) { _db = db; }

        public IActionResult Index()
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT m.*, f.FakültəAdı FROM Müəllimlər m LEFT JOIN Fakültələr f ON m.FakültəID=f.FakültəID");
            List<Müəllim> list = new();
            foreach (DataRow row in dt.Rows)
                list.Add(new Müəllim
                {
                    MüəllimID = Convert.ToInt32(row["MüəllimID"]),
                    Ad = row["Ad"].ToString()!,
                    Soyad = row["Soyad"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Telefon = row["Telefon"].ToString()!,
                    FakültəID = Convert.ToInt32(row["FakültəID"]),
                    Vəzifə = row["Vəzifə"].ToString()!,
                    Maaş = Convert.ToDecimal(row["Maaş"]),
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
        public IActionResult Əlavə(Müəllim m)
        {
            _db.ExecuteNonQuery(
                "INSERT INTO Müəllimlər (Ad, Soyad, Email, Telefon, FakültəID, Vəzifə, Maaş) VALUES (?,?,?,?,?,?,?)",
                new[] { new OleDbParameter("Ad", m.Ad),
                        new OleDbParameter("Soyad", m.Soyad),
                        new OleDbParameter("Email", m.Email),
                        new OleDbParameter("Telefon", m.Telefon),
                        new OleDbParameter("FakültəID", m.FakültəID),
                        new OleDbParameter("Vəzifə", m.Vəzifə),
                        new OleDbParameter("Maaş", m.Maaş) });
            return RedirectToAction("Index");
        }

        public IActionResult Redaktə(int id)
        {
            DataTable dt = _db.ExecuteQuery("SELECT * FROM Müəllimlər WHERE MüəllimID=?",
                new[] { new OleDbParameter("id", id) });
            if (dt.Rows.Count == 0) return NotFound();
            var row = dt.Rows[0];
            ViewBag.Fakültələr = GetFakültələr();
            return View(new Müəllim
            {
                MüəllimID = Convert.ToInt32(row["MüəllimID"]),
                Ad = row["Ad"].ToString()!,
                Soyad = row["Soyad"].ToString()!,
                Email = row["Email"].ToString()!,
                Telefon = row["Telefon"].ToString()!,
                FakültəID = Convert.ToInt32(row["FakültəID"]),
                Vəzifə = row["Vəzifə"].ToString()!,
                Maaş = Convert.ToDecimal(row["Maaş"])
            });
        }

        [HttpPost]
        public IActionResult Redaktə(Müəllim m)
        {
            _db.ExecuteNonQuery(
                "UPDATE Müəllimlər SET Ad=?, Soyad=?, Email=?, Telefon=?, FakültəID=?, Vəzifə=?, Maaş=? WHERE MüəllimID=?",
                new[] { new OleDbParameter("Ad", m.Ad),
                        new OleDbParameter("Soyad", m.Soyad),
                        new OleDbParameter("Email", m.Email),
                        new OleDbParameter("Telefon", m.Telefon),
                        new OleDbParameter("FakültəID", m.FakültəID),
                        new OleDbParameter("Vəzifə", m.Vəzifə),
                        new OleDbParameter("Maaş", m.Maaş),
                        new OleDbParameter("MüəllimID", m.MüəllimID) });
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery("DELETE FROM Müəllimlər WHERE MüəllimID=?",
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