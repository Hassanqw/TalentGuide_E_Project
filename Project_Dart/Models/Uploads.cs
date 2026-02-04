
using Project_Dart.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Dart.Models
{
    // Video Privacy Options
    public enum OptionsPrivacy
    {
        Public = 0,
        Private = 1
    }

    // Video Approval Status
    public enum VideoStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class Uploads
    {
        [Key]
        public int Id { get; set; }


        // 🔐 USER RELATION
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        // =========================
        // Video Basic Info
        // =========================


        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        // =========================
        // Video Upload (Form Only)
        // =========================

        [NotMapped]
        [Required(ErrorMessage = "Video file is required")]
        [Display(Name = "Upload Video")]
        public IFormFile VideoFile { get; set; } = null!;

        // Saved Video Path
        [Display(Name = "Video Path")]
        public string? VideoPath { get; set; }

        // =========================
        // Thumbnail Upload
        // =========================

        [NotMapped]
        [Display(Name = "Upload Thumbnail")]
        public IFormFile? ThumbnailFile { get; set; }

        // Saved Thumbnail Path
        [Display(Name = "Thumbnail Path")]
        public string? ThumbnailUrl { get; set; }

        // =========================
        // Category Relation
        // =========================

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        // =========================
        // Privacy & Status
        // =========================

        [Required]
        public OptionsPrivacy Privacy { get; set; } = OptionsPrivacy.Public;

        [Required]
        public VideoStatus Status { get; set; } = VideoStatus.Pending;

        // =========================
        // Video Stats
        // =========================

        public int Views { get; set; } = 0;

        // =========================
        // Date Info
        // =========================

        [Display(Name = "Upload Date")]
        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}
