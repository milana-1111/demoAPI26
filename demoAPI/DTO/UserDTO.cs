namespace demoAPI.DTO;

public record UserDTO(int Id, string Login, int RoleId, string? RoleDescription);
public record CreateUserDTO(string Login, int RoleId);
