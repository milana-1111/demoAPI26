namespace demoAPI.DTO;

public record CartItemDTO(int Id, int UserId, int ProductId, string? ProductName, decimal Price, int Quantity);
public record AddToCartDTO(int UserId, int ProductId, int Quantity);
public record UpdateCartItemQuantityDTO(int Quantity);
