using System.ComponentModel.DataAnnotations;

namespace ZamZamAcademy.Models;

public class Tutor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tutor name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [StringLength(25)]
    public string WhatsAppNumber { get; set; } = string.Empty;

    [StringLength(50)]
    public string Specialty { get; set; } = "Quran";

    [StringLength(20)]
    public string Gender { get; set; } = "No Preference";

    [StringLength(50)]
    public string Status { get; set; } = "Available";

    [StringLength(100)]
    public string Timezone { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
