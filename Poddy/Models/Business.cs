using System.ComponentModel.DataAnnotations;

namespace Poddy.Models;

public class Business
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Category { get; set; } = string.Empty;
    
    [Required]
    public string Subcategory { get; set; } = string.Empty;
    
    [Required]
    public string Address { get; set; } = string.Empty;
    
    public string About { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign key
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;
    
    // Navigation properties
    public virtual LoyaltyProgram? LoyaltyProgram { get; set; }
}
