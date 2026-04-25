using System.ComponentModel.DataAnnotations;
using Canteen_System.Models;

namespace Canteen_System.ViewModels
{
    public class StaffVM
    {
        public int StaffID {  get; set; }   
        [Required]
        public string StaffName { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [StringLength(11 , MinimumLength = 11)]
        public string Phone { get; set; }
        public string Status { get; set; }
        public int? UserId { get; set; }
        public List<User>? Users { get; set; } = new List<User>();
    }
}
