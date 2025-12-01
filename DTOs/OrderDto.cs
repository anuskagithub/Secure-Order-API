namespace SecureOrderAPI.DTOs;


public record CreateOrderDto(string ProductName, int Quantity, decimal UnitPrice);
public record UpdateOrderDto(string ProductName, int Quantity, decimal UnitPrice);
public record OrderResponse(int Id, string ProductName, int Quantity, decimal UnitPrice, decimal TotalAmount);