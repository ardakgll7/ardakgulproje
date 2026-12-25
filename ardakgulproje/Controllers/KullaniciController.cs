using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ardakgulproje.Data;
using ardakgulproje.Models;
using System.Security.Claims;

namespace ardakgulproje.Controllers
{
    [Authorize(Roles = "User")] 
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public KullaniciController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [HttpGet]
        public IActionResult BelgeYukle()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var kullanici = _context.Kullanicilar.Find(userId);
            if (kullanici == null) return RedirectToAction("Login", "Account");

            return View(kullanici);
        }

        [HttpPost]
        public IActionResult BelgeYukle(IFormFile? belge)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var kullanici = _context.Kullanicilar.Find(userId);
            if (kullanici == null) return RedirectToAction("Login", "Account");

            if (kullanici.OnayDurumu != "Approved")
            {
                TempData["Hata"] = "Belge yükleyebilmek için hesabınızın yönetici tarafından onaylanmış olması gerekir.";
                return RedirectToAction("BelgeYukle");
            }

            if (belge == null || belge.Length == 0)
            {
                TempData["Hata"] = "Lütfen bir dosya seçin.";
                return RedirectToAction("BelgeYukle");
            }

            var izinliUzantilar = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var uzanti = Path.GetExtension(belge.FileName).ToLowerInvariant();
            if (!izinliUzantilar.Contains(uzanti))
            {
                TempData["Hata"] = "Sadece PDF, JPG, JPEG veya PNG dosyaları yükleyebilirsiniz.";
                return RedirectToAction("BelgeYukle");
            }

            if (belge.Length > 5 * 1024 * 1024)
            {
                TempData["Hata"] = "Dosya boyutu en fazla 5 MB olabilir.";
                return RedirectToAction("BelgeYukle");
            }

            var klasorYolu = Path.Combine(_env.WebRootPath, "uploads", "belgeler");
            Directory.CreateDirectory(klasorYolu);

            var yeniDosyaAdi = $"{Guid.NewGuid()}{uzanti}";
            var tamYol = Path.Combine(klasorYolu, yeniDosyaAdi);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                belge.CopyTo(stream);
            }

            kullanici.BelgeAdi = Path.GetFileName(belge.FileName);
            kullanici.BelgeYolu = $"/uploads/belgeler/{yeniDosyaAdi}";
            kullanici.BelgeYuklenmeTarihi = DateTime.Now;
            _context.SaveChanges();

            TempData["Basari"] = "Belge başarıyla yüklendi.";
            return RedirectToAction("BelgeYukle");
        }
        // kullanıcı zimmet listesi
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var zimmetlerim = await _context.Zimmetler
                .Include(z => z.Demirbas)
                .Where(z => z.KullaniciId == userId && z.AktifMi)
                .ToListAsync();

            return View(zimmetlerim);
        }

        // arıza kaydı listesi
        public async Task<IActionResult> ArizaKayitlarim()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var arizalar = await _context.ArizaKayitlari
                .Include(a => a.Demirbas)
                .Where(a => a.KullaniciId == userId)
                .OrderByDescending(a => a.OlusturmaTarihi)
                .ToListAsync();

            return View(arizalar);
        }

        // arıza kaydı ekleme sayfası
        [HttpGet]
        public async Task<IActionResult> ArizaBildir(int demirbasId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var zimmet = await _context.Zimmetler
                .Include(z => z.Demirbas)
                .FirstOrDefaultAsync(z => z.DemirbasId == demirbasId && z.KullaniciId == userId && z.AktifMi);

            if (zimmet == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DemirbasAd = zimmet.Demirbas?.Ad;
            return View(new ArizaKaydi { DemirbasId = demirbasId });
        }

        [HttpPost]
        public async Task<IActionResult> ArizaBildir(ArizaKaydi ariza)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            ariza.KullaniciId = userId;
            ariza.OlusturmaTarihi = DateTime.Now;
            ariza.Durum = "Beklemede";

            _context.ArizaKayitlari.Add(ariza);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ArizaKayitlarim));
        }

        //
        [HttpGet]
        public async Task<IActionResult> ArizaGuncelle(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var ariza = await _context.ArizaKayitlari
                .Include(a => a.Demirbas)
                .FirstOrDefaultAsync(a => a.Id == id && a.KullaniciId == userId);

            if (ariza == null)
            {
                return RedirectToAction(nameof(ArizaKayitlarim));
            }

            return View(ariza);
        }

        
        [HttpPost]
        public async Task<IActionResult> ArizaGuncelle(int id, string aciklama)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var ariza = await _context.ArizaKayitlari
                .FirstOrDefaultAsync(a => a.Id == id && a.KullaniciId == userId);

            if (ariza != null)
            {
                ariza.Aciklama = aciklama;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(ArizaKayitlarim));
        }
    }
}