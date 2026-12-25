using ardakgulproje.Models;

namespace ardakgulproje.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string Rol { get; set; } = "User";

        public List<Zimmet>? Zimmetler { get; set; }
        public List<ArizaKaydi>? ArizaKayitlari { get; set; }

        public string OnayDurumu { get; set; } = "Pending"; 
        public string? BelgeAdi { get; set; }
        public string? BelgeYolu { get; set; }
        public DateTime? BelgeYuklenmeTarihi { get; set; }
    }
}