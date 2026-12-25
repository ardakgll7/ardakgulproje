using ardakgulproje.Models;

namespace ardakgulproje.Models
{
    public class Zimmet
    {
        public int Id { get; set; }

        public int DemirbasId { get; set; }
        public Demirbas? Demirbas { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public DateTime ZimmetTarihi { get; set; } = DateTime.Now;
        public DateTime? IadeTarihi { get; set; } 
        public bool AktifMi { get; set; } = true; 
    }
}