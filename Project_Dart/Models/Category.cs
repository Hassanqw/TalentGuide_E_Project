using System.ComponentModel.DataAnnotations;

namespace Project_Dart.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [StringLength(20)]
        public string CategoryName { get; set; }
    }
}
