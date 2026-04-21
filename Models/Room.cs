using System.ComponentModel.DataAnnotations;

namespace Apr_21_2.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [NotBlank]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [NotBlank]
    [StringLength(10)]
    public string BuildingCode { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}





