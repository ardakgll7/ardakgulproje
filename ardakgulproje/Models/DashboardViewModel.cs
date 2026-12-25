namespace ardakgulproje.Models
{
    public class DashboardViewModel
    {
        public int ToplamDemirbas { get; set; }
        public int ZimmetliDemirbas { get; set; }
        public int BostaDemirbas { get; set; }
        public int ToplamAriza { get; set; }
        public List<Demirbas> SonEklenenler { get; set; } = new();
    }
}