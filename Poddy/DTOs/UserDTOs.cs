namespace Poddy.DTOs;

public record UserRegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName
);

public record UserLoginRequest(
    string Email,
    string Password
);

public record UserLoginResponse(
    string Token,
    UserProfileResponse User
);

public record UserProfileResponse(
    int Id,
    string Email,
    string FirstName,
    string LastName,
    DateTime CreatedAt
);
