using System.ComponentModel.DataAnnotations;

namespace Canteen_System.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; } 
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }
        [Required]
        //[MinLength(9)]
        [StringLength(int.MaxValue , MinimumLength = 9)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        [Required]
        //[StringLength(11,MinimumLength = 11)]
        [MaxLength(11)]  
        [MinLength(11)]

        public string? Phone {  get; set; }
        public string Role { get; set; }

        public List<Staff>? Staffs { get; set; } = new List<Staff>();
        public List<FoodItem>? FoodItems { get; set; } = new List<FoodItem>();
        public List<Order>? orders { get; set; } = new List<Order>();
    }
}
