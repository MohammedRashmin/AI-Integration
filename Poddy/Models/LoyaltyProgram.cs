using System.ComponentModel.DataAnnotations;

namespace Poddy.Models;

public class LoyaltyProgram
{
    public int Id { get; set; }
    
    public string WelcomeGift { get; set; } = string.Empty;
    public string SilverReward { get; set; } = string.Empty;
    public string GoldReward { get; set; } = string.Empty;
    
    public LoyaltyStatus Status { get; set; } = LoyaltyStatus.Draft;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign key
    public int BusinessId { get; set; }
    public virtual Business Business { get; set; } = null!;
}

public enum LoyaltyStatus
{
    Draft,
    Active,
    Inactive
}
