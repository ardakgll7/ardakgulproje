using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ardakgulproje.Data;
using ardakgulproje.Models;


namespace ardakgulproje.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Arizalar()
        {
            var arizalar = _context.ArizaKayitlari
                .Include(a => a.Demirbas)
                .Include(a => a.Kullanici)
                .OrderByDescending(a => a.Id)
                .ToList();

            return View(arizalar);
        }

        public IActionResult Index(string? arama, string? kategori, string? durum)
        {
            var sorgu = _context.Demirbaslar
         .Where(d => d.IsDeleted == false)
         .Include(d => d.Zimmetler)
         .ThenInclude(z => z.Kullanici)
         .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                sorgu = sorgu.Where(d => d.Ad.Contains(arama) || d.SeriNo.Contains(arama));
            }

            if (!string.IsNullOrWhiteSpace(kategori))
            {
                sorgu = sorgu.Where(d => d.Kategori == kategori);
            }

            if (durum == "Zimmetli")
            {
                sorgu = sorgu.Where(d => d.ZimmetliMi == true);
            }
            else if (durum == "Bosta")
            {
                sorgu = sorgu.Where(d => d.ZimmetliMi == false);
            }

            ViewBag.Kategoriler = _context.Demirbaslar
                .Where(d => d.IsDeleted == false)
                .Select(d => d.Kategori)
                .Distinct()
                .ToList();

            ViewBag.Arama = arama;
            ViewBag.SeciliKategori = kategori;
            ViewBag.SeciliDurum = durum;

            return View(sorgu.ToList());           
        }

        public IActionResult Silinenler()
        {
            var silinenler = _context.Demirbaslar
                .Where(d => d.IsDeleted == true)
                .ToList();

            return View(silinenler);
        }

        [HttpGet]
        public IActionResult DemirbasEkle()
        {
            return View();
        }
        [HttpGet]
        public IActionResult DemirbasGuncelle(int id)
        {
            var demirbas = _context.Demirbaslar
                .FirstOrDefault(d => d.Id == id && d.IsDeleted == false);

            if (demirbas == null)
            {
                return NotFound();
            }

            return View(demirbas);
        }

        [HttpPost]
        public IActionResult DemirbasGuncelle(Demirbas demirbas)
        {
            if (ModelState.IsValid)
            {
                var kayit = _context.Demirbaslar
                    .FirstOrDefault(d => d.Id == demirbas.Id && d.IsDeleted == false);

                if (kayit == null)
                {
                    return NotFound();
                }

                kayit.SeriNo = demirbas.SeriNo;
                kayit.Ad = demirbas.Ad;
                kayit.Kategori = demirbas.Kategori;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(demirbas);
        }
        [HttpPost]
        public IActionResult DemirbasEkle(Demirbas demirbas)
        {
            if (ModelState.IsValid)
            {
                _context.Demirbaslar.Add(demirbas);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(demirbas);
        }

        [HttpGet]
        public IActionResult ZimmetAta(int id)
        {
            var demirbas = _context.Demirbaslar
                .FirstOrDefault(d => d.Id == id && d.IsDeleted == false);

            if (demirbas == null)
            {
                return NotFound();
            }

            if (demirbas.ZimmetliMi || demirbas.HurdaMi)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Kullanicilar = _context.Kullanicilar.Where(k => k.Rol == "User").ToList();
            return View(demirbas);
        }

        [HttpPost]
        public IActionResult ZimmetAta(int demirbasId, int kullaniciId)
        {
            var demirbas = _context.Demirbaslar
                .FirstOrDefault(d => d.Id == demirbasId && d.IsDeleted == false);

            if (demirbas == null || demirbas.ZimmetliMi)
            {
                TempData["Error"] = "Bu cihaz zaten zimmetli veya bulunamadi.";
                return RedirectToAction("Index");
            }

            var zimmet = new Zimmet
            {
                DemirbasId = demirbasId,
                KullaniciId = kullaniciId,
                ZimmetTarihi = DateTime.Now,
                AktifMi = true
            };

            demirbas.ZimmetliMi = true;
            _context.Zimmetler.Add(zimmet);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ZimmetIadeEt(int demirbasId)
        {
            var aktifZimmet = _context.Zimmetler
                .FirstOrDefault(z => z.DemirbasId == demirbasId && z.AktifMi);

            if (aktifZimmet != null)
            {
                aktifZimmet.AktifMi = false;
                aktifZimmet.IadeTarihi = DateTime.Now;

                var demirbas = _context.Demirbaslar.Find(demirbasId);
                if (demirbas != null)
                {
                    demirbas.ZimmetliMi = false;
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Sil(int id)
        {
            var demirbas = _context.Demirbaslar.Find(id);
            if (demirbas != null)
            {
                var aktifZimmet = _context.Zimmetler
                    .FirstOrDefault(z => z.DemirbasId == id && z.AktifMi);

                if (aktifZimmet != null)
                {
                    aktifZimmet.AktifMi = false;
                    aktifZimmet.IadeTarihi = DateTime.Now;
                }

                demirbas.ZimmetliMi = false;
                demirbas.IsDeleted = true;
                demirbas.DeletedAt = DateTime.Now;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult GeriYukle(int id)
        {
            var demirbas = _context.Demirbaslar.Find(id);
            if (demirbas != null)
            {
                demirbas.IsDeleted = false;
                demirbas.DeletedAt = null;
                _context.SaveChanges();
            }

            return RedirectToAction("Silinenler");
        }
        [HttpGet]
        public IActionResult KullaniciEkle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult KullaniciEkle(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(kullanici.Rol))
                {
                    kullanici.Rol = "Kullanici";
                }

                _context.Kullanicilar.Add(kullanici);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(kullanici);
        }
        public IActionResult ExcelIndir(string? arama, string? kategori, string? durum)
        {
            var sorgu = _context.Demirbaslar
                .Where(d => d.IsDeleted == false)
                .Include(d => d.Zimmetler)
                .ThenInclude(z => z.Kullanici)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(d => d.Ad.Contains(arama) || d.SeriNo.Contains(arama));

            if (!string.IsNullOrWhiteSpace(kategori))
                sorgu = sorgu.Where(d => d.Kategori == kategori);

            if (durum == "Zimmetli")
                sorgu = sorgu.Where(d => d.ZimmetliMi == true);
            else if (durum == "Bosta")
                sorgu = sorgu.Where(d => d.ZimmetliMi == false);

            var liste = sorgu.ToList();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Demirbaslar");

            worksheet.Cell(1, 1).Value = "Seri No";
            worksheet.Cell(1, 2).Value = "Demirbaş Adı";
            worksheet.Cell(1, 3).Value = "Kategori";
            worksheet.Cell(1, 4).Value = "Zimmet Durumu";
            worksheet.Cell(1, 5).Value = "Durum";

            var baslikSatiri = worksheet.Range("A1:E1");
            baslikSatiri.Style.Font.Bold = true;
            baslikSatiri.Style.Fill.BackgroundColor = XLColor.DarkSlateBlue;
            baslikSatiri.Style.Font.FontColor = XLColor.White;

            int satir = 2;
            foreach (var d in liste)
            {
                worksheet.Cell(satir, 1).Value = d.SeriNo;
                worksheet.Cell(satir, 2).Value = d.Ad;
                worksheet.Cell(satir, 3).Value = d.Kategori;
                worksheet.Cell(satir, 4).Value = d.ZimmetliMi ? "Zimmetli" : "Boşta";
                worksheet.Cell(satir, 5).Value = d.HurdaMi ? "Hurda" : "Aktif";
                satir++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var dosyaAdi = $"Demirbas_Listesi_{DateTime.Now:yyyyMMdd}.xlsx";

            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", dosyaAdi);
        }

        public IActionResult PdfIndir(string? arama, string? kategori, string? durum)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var sorgu = _context.Demirbaslar
                .Where(d => d.IsDeleted == false)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(d => d.Ad.Contains(arama) || d.SeriNo.Contains(arama));

            if (!string.IsNullOrWhiteSpace(kategori))
                sorgu = sorgu.Where(d => d.Kategori == kategori);

            if (durum == "Zimmetli")
                sorgu = sorgu.Where(d => d.ZimmetliMi == true);
            else if (durum == "Bosta")
                sorgu = sorgu.Where(d => d.ZimmetliMi == false);

            var liste = sorgu.ToList();

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Kurumsal Zimmet Takip Sistemi - Demirbaş Raporu").Bold().FontSize(15).FontColor(Colors.Blue.Darken3);
                        col.Item().Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingBottom(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Seri No").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Demirbaş Adı").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Kategori").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Zimmet Durumu").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Durum").FontColor(Colors.White).Bold();
                        });

                        foreach (var d in liste)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.SeriNo);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.Ad);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.Kategori);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.ZimmetliMi ? "Zimmetli" : "Boşta");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(d.HurdaMi ? "Hurda" : "Aktif");
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Sayfa ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();

            var dosyaAdi = $"Demirbas_Raporu_{DateTime.Now:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", dosyaAdi);
        }
        public IActionResult Kullanicilar()
        {
            var kullanicilar = _context.Kullanicilar.ToList();
            return View(kullanicilar);
        }

        [HttpPost]
        public IActionResult KullaniciDurumGuncelle(int id, string durum)
        {
            var kullanici = _context.Kullanicilar.Find(id);
            if (kullanici != null && (durum == "Approved" || durum == "Rejected" || durum == "Pending"))
            {
                kullanici.OnayDurumu = durum;
                _context.SaveChanges();
            }
            return RedirectToAction("Kullanicilar");
        }
    }
}