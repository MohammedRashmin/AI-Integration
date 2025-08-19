namespace Poddy.DTOs;

public record CreateBusinessRequest(
    string Name,
    string Category,
    string Subcategory,
    string Address
);

public record UpdateBusinessRequest(
    string Name,
    string Category,
    string Subcategory,
    string Address,
    string About
);

public record BusinessResponse(
    int Id,
    string Name,
    string Category,
    string Subcategory,
    string Address,
    string About,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record GenerateDescriptionRequest(
    string BusinessName,
    string Category,
    string Subcategory
);

public record GenerateDescriptionResponse(
    string Description
);
