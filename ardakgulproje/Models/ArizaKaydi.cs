using ardakgulproje.Models;

namespace ardakgulproje.Models
{
    public class ArizaKaydi
    {
        public int Id { get; set; }

        public int DemirbasId { get; set; }
        public Demirbas? Demirbas { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public string Aciklama { get; set; } = string.Empty; // arıza neyle alakalı
        public string Durum { get; set; } = "Beklemede";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}