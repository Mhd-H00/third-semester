using System.ComponentModel.DataAnnotations;

namespace KafeTerningkast.Models;

public class BoardGame : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Game name is required.")]
    public string Name { get; set; } = "";

    [Range(1, 20, ErrorMessage = "Minimum players must be between 1 and 20.")]
    public int MinPlayers { get; set; } = 1;

    [Range(1, 20, ErrorMessage = "Maximum players must be between 1 and 20.")]
    public int MaxPlayers { get; set; } = 4;

    [Range(1, 600, ErrorMessage = "Playtime must be between 1 and 600 minutes.")]
    public int PlayTimeMinutes { get; set; } = 30;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; } = "";

    [Range(1, 6, ErrorMessage = "Rating must be between 1 and 6.")]
    public int Rating { get; set; } = 1;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MaxPlayers < MinPlayers)
        {
            yield return new ValidationResult(
                "Maximum players cannot be less than minimum players.",
                new[] { nameof(MaxPlayers) });
        }
    }
}