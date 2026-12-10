using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication4.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }
        [ForeignKey("Kategori")]
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }
    }
}
