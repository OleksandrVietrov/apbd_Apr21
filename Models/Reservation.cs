using System.ComponentModel.DataAnnotations;

namespace Apr_21_2.Models;

public class Reservation : IValidatableObject
{
    private static readonly string[] AllowedStatuses = ["planned", "confirmed", "cancelled"];

    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    [NotBlank]
    [StringLength(100)]
    public string OrganizerName { get; set; } = string.Empty;

    [Required]
    [NotBlank]
    [StringLength(150)]
    public string Topic { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [Required]
    [NotBlank]
    [StringLength(20)]
    public string Status { get; set; } = string.Empty;




    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {

        if (Date == default)
        {
            yield return new ValidationResult(
                "Date is required.",
                [nameof(Date)]);
        }

        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "EndTime must be later than StartTime.",
                [nameof(EndTime), nameof(StartTime)]);
        }

        if (!AllowedStatuses.Contains(Status, StringComparer.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "Incorect status",
                [nameof(Status)]);
        }
    }
}
