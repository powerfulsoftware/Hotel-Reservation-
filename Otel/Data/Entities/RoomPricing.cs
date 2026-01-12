using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Otel.Data.Entities
{
    public class RoomPricing
    {
        // her bir oda için o odaya ait yaşa göre fiyat listesini oluşturuyorum.

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int RoomId { get; set; }
        [Required, StringLength(30)]
        public string? Title { get; set; } // bebek - Çocuk - Yetişkin 
        public int Age1 { get; set; }  = 0; 
        public int Age2 { get; set; } = 200;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Pricing {  get; set; } = 0m; // m harfi  literal değerin decimal türünde olduğunu belirtir.


        public virtual Room? Room { get; set; } = null!;

    }
}
