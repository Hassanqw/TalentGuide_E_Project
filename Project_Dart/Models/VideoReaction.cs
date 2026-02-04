using Project_Dart.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Dart.Models
{
    public enum ReactionType
    {
        Like = 1,
        Dislike = 2
    }

    public class VideoReaction
    {
        [Key]
        public int Id { get; set; }

        public int UploadId { get; set; }
        [ForeignKey(nameof(UploadId))]
        public Uploads Upload { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;

        public ReactionType Reaction { get; set; }
    }
}
