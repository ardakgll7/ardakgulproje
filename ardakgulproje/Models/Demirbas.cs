using ardakgulproje.Models;

namespace ardakgulproje.Models
{
    public class Demirbas
    {
        public int Id { get; set; }
        public string SeriNo { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public bool ZimmetliMi { get; set; } = false;
        public bool HurdaMi { get; set; } = false;

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        public List<Zimmet>? Zimmetler { get; set; }
        public List<ArizaKaydi>? ArizaKayitlari { get; set; }
    }
}