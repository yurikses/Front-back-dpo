namespace HelpDesk.Results.Models;

public sealed record Ticket(
    int Id,
    string Title,
    string Status,
    int Priority,
    DateTime CreatedAt);
