using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name jest wymagane.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "BuildingCode jest wymagane.")]
    public string BuildingCode { get; set; } = string.Empty;

    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Capacity musi być większe od zera.")]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}