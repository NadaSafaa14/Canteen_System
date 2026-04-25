using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_System.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string FoodName { get; set; }
        [Range(0.01, 99999)]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; }
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
        public List<Order>? Orders { get; set; } = new List<Order>();
    }
}
