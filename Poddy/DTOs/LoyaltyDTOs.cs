namespace Poddy.DTOs;

public record LoyaltySuggestionsResponse(
    string WelcomeGift,
    string SilverReward,
    string GoldReward
);

public record UpdateLoyaltyRequest(
    string WelcomeGift,
    string SilverReward,
    string GoldReward
);

public record LoyaltyProgramResponse(
    int Id,
    string WelcomeGift,
    string SilverReward,
    string GoldReward,
    string Status,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
