public record Client(int Id, string Name, string Email, DateTime CreatedAt);
public record Order(int Id, int ClientId, string Description, decimal Amount, DateOnly DueDate);