namespace EventEase.Data;

// Keeps the event list in memory while the app runs.
// Scoped on purpose: every browser session gets its own copy, which makes
// the demo data easy to play with without touching other visitors.
public class EventService
{
    private readonly List<Event> events = new();

    // the sorted view is built once, not on every page render
    private readonly List<Event> sortedEvents = new();

    public EventService()
    {
        events.Add(new Event
        {
            Id = 1,
            EventName = "Community Tech Meetup",
            EventDate = new DateTime(2027, 1, 14, 18, 30, 0),
            Location = "Riverside Library, Hall B",
            Description = "An evening of short talks from local developers. Beginners welcome - there is a Q&A at the end."
        });
        events.Add(new Event
        {
            Id = 2,
            EventName = "Blazor Workshop for Beginners",
            EventDate = new DateTime(2027, 1, 23, 10, 0, 0),
            Location = "City College, Lab 204",
            Description = "Bring a laptop. We build a small web app together, step by step, no prior Blazor experience needed."
        });
        events.Add(new Event
        {
            Id = 3,
            EventName = "Charity Fun Run 5K",
            EventDate = new DateTime(2027, 2, 6, 9, 0, 0),
            Location = "Millbrook Park, Main Gate",
            Description = "A relaxed 5K run raising money for the local food bank. Walkers are just as welcome as runners."
        });
        events.Add(new Event
        {
            Id = 4,
            EventName = "Photography Walk: Old Town",
            EventDate = new DateTime(2027, 2, 13, 16, 0, 0),
            Location = "Old Town Square, Clock Tower",
            Description = "A slow walk through the old town with cameras out. We finish with coffee and a photo swap."
        });
        events.Add(new Event
        {
            Id = 5,
            EventName = "Board Games Afternoon",
            EventDate = new DateTime(2027, 2, 20, 14, 0, 0),
            Location = "The Corner Cafe, Back Room",
            Description = "Tables of classic and modern board games. Come alone or bring friends - we mix the groups."
        });


        PrepareSortedView();
    }

    public List<Event> GetEvents()
    {
        return sortedEvents;
    }

    private void PrepareSortedView()
    {
        sortedEvents.Clear();
        // show the soonest events first
        sortedEvents.AddRange(events.OrderBy(e => e.EventDate));
    }

    // Returns the matching event, or null when the id is not in the list.
    public Event? FindEvent(int id)
    {
        foreach (Event e in events)
        {
            if (e.Id == id)
            {
                return e;
            }
        }

        return null;
    }
}
