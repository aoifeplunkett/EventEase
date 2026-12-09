
using System.Diagnostics;
using EventEase.Models;

namespace EventEase.Services;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class EventService
{
    private readonly List<Event> events = new()
    {
        new Event
        {
            id = 1,
            Name = "Corporate Networking Conference",
            Date = new DateTime(2027, 1, 15),
            Location = "San Francisco, CA"
        },
        new Event
        {
            Id = 2,
            Name = "Creative Design Workshop",
            Date = new DateTime(2027, 2, 20),
            Location = "Oakland, CA"
        },
        new Event
        {
            Id = 3,
            Name = "Annual Social Gala",
            Date = new DateTime(2027, 3, 10),
            Location = "San Jose, CA"
        }
    };

    public List<Event> GetEvents()
    {
        return events;
    }

    public Event? GetEventById(int id)
    {
        return events.FirstOrDefault(e => e.Id == id);
    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}