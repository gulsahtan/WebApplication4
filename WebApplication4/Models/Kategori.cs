namespace WebApplication4.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; }
         public List<Kitap> Kitaplar { get; set; } = new List<Kitap>();
    }
}
