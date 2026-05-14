using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.OleDb;
using UniversitetSistemi.Helpers;
using UniversitetSistemi.Models;

namespace UniversitetSistemi.Controllers
{
    public class TələbəController : Controller
    {
        private readonly DBHelper _db;

        public TələbəController(DBHelper db)
        {
            _db = db;
        }

        // ── Siyahı ──────────────────────────────────────────
        public IActionResult Index()
        {
            string query = @"
                SELECT t.*, f.FakültəAdı, q.QrupAdı
                FROM (Tələbələr t
                LEFT JOIN Fakültələr f ON t.FakültəID = f.FakültəID)
                LEFT JOIN Qruplar q ON t.QrupID = q.QrupID";

            DataTable dt = _db.ExecuteQuery(query);
            List<Tələbə> siyahı = new List<Tələbə>();

            foreach (DataRow row in dt.Rows)
            {
                siyahı.Add(new Tələbə
                {
                    TələbəID = Convert.ToInt32(row["TələbəID"]),
                    Ad = row["Ad"].ToString()!,
                    Soyad = row["Soyad"].ToString()!,
                    AtaAdı = row["AtaAdı"].ToString()!,
                    DoğumTarixi = Convert.ToDateTime(row["DoğumTarixi"]),
                    Cins = row["Cins"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Telefon = row["Telefon"].ToString()!,
                    Ünvan = row["Ünvan"].ToString()!,
                    QeydiyyatTarixi = Convert.ToDateTime(row["QeydiyyatTarixi"]),
                    FakültəID = Convert.ToInt32(row["FakültəID"]),
                    QrupID = Convert.ToInt32(row["QrupID"]),
                    FakültəAdı = row["FakültəAdı"].ToString()!,
                    QrupAdı = row["QrupAdı"].ToString()!
                });
            }
            return View(siyahı);
        }

        // ── Əlavə Et (GET) ───────────────────────────────────
        public IActionResult Əlavə()
        {
            ViewBag.Fakültələr = GetFakültələr();
            ViewBag.Qruplar = GetQruplar();
            return View();
        }

        // ── Əlavə Et (POST) ──────────────────────────────────
        [HttpPost]
        public IActionResult Əlavə(Tələbə t)
        {
            string query = @"INSERT INTO Tələbələr
                (Ad, Soyad, AtaAdı, DoğumTarixi, Cins, Email, Telefon, Ünvan, QeydiyyatTarixi, FakültəID, QrupID)
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

            var p = new OleDbParameter[]
            {
                new OleDbParameter("Ad",              t.Ad),
                new OleDbParameter("Soyad",           t.Soyad),
                new OleDbParameter("AtaAdı",          t.AtaAdı),
                new OleDbParameter("DoğumTarixi",     t.DoğumTarixi),
                new OleDbParameter("Cins",            t.Cins),
                new OleDbParameter("Email",           t.Email),
                new OleDbParameter("Telefon",         t.Telefon),
                new OleDbParameter("Ünvan",           t.Ünvan),
                new OleDbParameter("QeydiyyatTarixi", t.QeydiyyatTarixi),
                new OleDbParameter("FakültəID",       t.FakültəID),
                new OleDbParameter("QrupID",          t.QrupID)
            };

            _db.ExecuteNonQuery(query, p);
            return RedirectToAction("Index");
        }

        // ── Redaktə (GET) ────────────────────────────────────
        public IActionResult Redaktə(int id)
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT * FROM Tələbələr WHERE TələbəID = ?",
                new[] { new OleDbParameter("TələbəID", id) });

            if (dt.Rows.Count == 0) return NotFound();
            DataRow row = dt.Rows[0];

            var t = new Tələbə
            {
                TələbəID = Convert.ToInt32(row["TələbəID"]),
                Ad = row["Ad"].ToString()!,
                Soyad = row["Soyad"].ToString()!,
                AtaAdı = row["AtaAdı"].ToString()!,
                DoğumTarixi = Convert.ToDateTime(row["DoğumTarixi"]),
                Cins = row["Cins"].ToString()!,
                Email = row["Email"].ToString()!,
                Telefon = row["Telefon"].ToString()!,
                Ünvan = row["Ünvan"].ToString()!,
                QeydiyyatTarixi = Convert.ToDateTime(row["QeydiyyatTarixi"]),
                FakültəID = Convert.ToInt32(row["FakültəID"]),
                QrupID = Convert.ToInt32(row["QrupID"])
            };

            ViewBag.Fakültələr = GetFakültələr();
            ViewBag.Qruplar = GetQruplar();
            return View(t);
        }

        // ── Redaktə (POST) ───────────────────────────────────
        [HttpPost]
        public IActionResult Redaktə(Tələbə t)
        {
            string query = @"UPDATE Tələbələr SET
                Ad=?, Soyad=?, AtaAdı=?, DoğumTarixi=?, Cins=?,
                Email=?, Telefon=?, Ünvan=?, QeydiyyatTarixi=?,
                FakültəID=?, QrupID=?
                WHERE TələbəID=?";

            var p = new OleDbParameter[]
            {
                new OleDbParameter("Ad",              t.Ad),
                new OleDbParameter("Soyad",           t.Soyad),
                new OleDbParameter("AtaAdı",          t.AtaAdı),
                new OleDbParameter("DoğumTarixi",     t.DoğumTarixi),
                new OleDbParameter("Cins",            t.Cins),
                new OleDbParameter("Email",           t.Email),
                new OleDbParameter("Telefon",         t.Telefon),
                new OleDbParameter("Ünvan",           t.Ünvan),
                new OleDbParameter("QeydiyyatTarixi", t.QeydiyyatTarixi),
                new OleDbParameter("FakültəID",       t.FakültəID),
                new OleDbParameter("QrupID",          t.QrupID),
                new OleDbParameter("TələbəID",        t.TələbəID)
            };

            _db.ExecuteNonQuery(query, p);
            return RedirectToAction("Index");
        }

        // ── Sil ─────────────────────────────────────────────
        public IActionResult Sil(int id)
        {
            _db.ExecuteNonQuery(
                "DELETE FROM Tələbələr WHERE TələbəID = ?",
                new[] { new OleDbParameter("TələbəID", id) });
            return RedirectToAction("Index");
        }

        // ── Köməkçi metodlar ─────────────────────────────────
        private List<SelectListItem> GetFakültələr()
        {
            DataTable dt = _db.ExecuteQuery("SELECT FakültəID, FakültəAdı FROM Fakültələr");
            var list = new List<SelectListItem>();
            foreach (DataRow row in dt.Rows)
                list.Add(new SelectListItem(row["FakültəAdı"].ToString(), row["FakültəID"].ToString()));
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