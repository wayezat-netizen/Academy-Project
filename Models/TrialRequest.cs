using System.ComponentModel.DataAnnotations;

namespace ZamZamAcademy.Models;

public class TrialRequest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters.")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string ParentName { get; set; } = string.Empty;

    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [StringLength(5)]
    public string CountryCode { get; set; } = string.Empty;

    [StringLength(25)]
    public string? WhatsAppNumber { get; set; }

    [StringLength(50)]
    public string StudentAge { get; set; } = string.Empty;

    [StringLength(50)]
    public string CourseType { get; set; } = string.Empty;

    [StringLength(150)]
    public string? CourseOfInterest { get; set; }

    [StringLength(20)]
    public string TutorPreference { get; set; } = "No Preference";

    public int? AssignedTutorId { get; set; }

    [StringLength(100)]
    public string PreferredTime { get; set; } = string.Empty;

    [StringLength(50)]
    public string Status { get; set; } = "Pending";

    [StringLength(500)]
    public string? MeetLink { get; set; }

    [StringLength(1000)]
    public string? AdminNotes { get; set; }

    public DateTime? StatusUpdatedAt { get; set; }

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}
