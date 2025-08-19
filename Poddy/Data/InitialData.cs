using Poddy.Models;

namespace Poddy.Data;

public static class InitialData
{
    public static void SeedData(PoddyDbContext context)
    {
        // Only seed if no users exist
        if (context.Users.Any())
            return;

        // Create a sample user
        var user = new User
        {
            Email = "admin@poddy.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FirstName = "Admin",
            LastName = "User"
        };

        context.Users.Add(user);
        context.SaveChanges();

        // Create a sample business
        var business = new Business
        {
            Name = "Sample Coffee Shop",
            Category = "Food & Beverage",
            Subcategory = "Coffee Shop",
            Address = "123 Sample St, Sample City, SC",
            About = "A welcoming coffee shop serving premium coffee and fresh pastries.",
            UserId = user.Id
        };

        context.Businesses.Add(business);
        context.SaveChanges();

        // Create a sample loyalty program
        var loyaltyProgram = new LoyaltyProgram
        {
            BusinessId = business.Id,
            WelcomeGift = "Free coffee on first visit",
            SilverReward = "Monthly coffee subscription discount",
            GoldReward = "VIP access to exclusive coffee tastings",
            Status = LoyaltyStatus.Active
        };

        context.LoyaltyPrograms.Add(loyaltyProgram);
        context.SaveChanges();
    }
}
