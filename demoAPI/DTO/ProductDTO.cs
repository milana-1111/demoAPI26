namespace demoAPI.DTO;

public record ProductDTO(int Id, string Name, decimal Price, int CategoryId, string? CategoryName);
public record CreateProductDTO(string Name, decimal Price, int CategoryId);
public record UpdateProductDTO(string Name, decimal Price, int CategoryId);
