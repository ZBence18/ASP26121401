using System.ComponentModel.DataAnnotations;

namespace ASP26121401.Models;

public class UpdateBoardGameDTO
{
    [Required]
    public string Title { get; set; } = null!;

    [Required]
    public string Publisher { get; set; } = null!;

    [Range(1, 100)]
    public int MinPlayers { get; set; }

    [Range(1, 100)]
    public int MaxPlayers { get; set; }

    [Range(1, 1000)]
    public int PlayingTime { get; set; }

    [Range(0, 18)]
    public int MinAge { get; set; }

    public bool IsAvailable { get; set; }
}