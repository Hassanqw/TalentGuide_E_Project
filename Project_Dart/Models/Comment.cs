using Project_Dart.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Dart.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        public int UploadId { get; set; }
        [ForeignKey(nameof(UploadId))]
        public Uploads Upload { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
