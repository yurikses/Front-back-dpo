using HelpDesk.Results.Models;

namespace HelpDesk.Results.Services;

public sealed class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new()
    {
        new Ticket(1, "Printer does not respond", "Open", 2, DateTime.UtcNow.AddDays(-3)),
        new Ticket(2, "Cannot access student portal", "InProgress", 1, DateTime.UtcNow.AddDays(-2)),
        new Ticket(3, "Projector cable is missing", "Closed", 3, DateTime.UtcNow.AddDays(-1))
    };

    private readonly object _syncRoot = new();

    public IEnumerable<Ticket> GetAll()
    {
        lock (_syncRoot)
        {
            return _tickets.ToArray();
        }
    }

    public Ticket? GetById(int id)
    {
        lock (_syncRoot)
        {
            return _tickets.FirstOrDefault(ticket => ticket.Id == id);
        }
    }

    public Ticket Create(string title, int priority)
    {
        lock (_syncRoot)
        {
            var nextId = _tickets.Max(ticket => ticket.Id) + 1;
            var ticket = new Ticket(nextId, title.Trim(), "Open", priority, DateTime.UtcNow);
            _tickets.Add(ticket);
            return ticket;
        }
    }
}
