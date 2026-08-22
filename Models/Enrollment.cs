using System.ComponentModel.DataAnnotations;

namespace ZamZamAcademy.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters.")]
    public string StudentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Parent/Guardian full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters.")]
    public string ParentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country code is required.")]
    [StringLength(5)]
    public string CountryCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "WhatsApp number is required.")]
    [StringLength(25)]
    public string WhatsAppNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string CityOrRegion { get; set; } = string.Empty;

    [StringLength(100)]
    public string PreferredClassTime { get; set; } = string.Empty;

    [StringLength(50)]
    public string StudentAge { get; set; } = string.Empty;

    // Course selection fields
    [StringLength(50)]
    public string CourseType { get; set; } = string.Empty; // "Quran" or "Academic"

    [StringLength(150)]
    public string SelectedCourse { get; set; } = string.Empty;

    // Tutor preference
    [StringLength(20)]
    public string TutorPreference { get; set; } = "No Preference"; // "Male", "Female", "No Preference"

    public int? AssignedTutorId { get; set; }

    // Legacy field kept for backwards compat
    [StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(50)]
    public string Status { get; set; } = "Pending Review";

    [StringLength(1000)]
    public string? AdminNotes { get; set; }

    public bool CameFromTrial { get; set; } = false;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
