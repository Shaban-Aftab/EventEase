namespace EventEase.Data;

// Tracks who registered for which event, and whether they showed up.
// Also scoped: the registrations belong to one browser session.
public class AttendanceTracker
{
    private readonly EventService eventService;

    // user email -> ids of the events they registered for
    private readonly Dictionary<string, List<int>> registrations = new(StringComparer.OrdinalIgnoreCase);

    // "email|eventId" pairs for people who actually attended
    private readonly HashSet<string> attended = new(StringComparer.OrdinalIgnoreCase);

    public AttendanceTracker(EventService eventService)
    {
        this.eventService = eventService;
    }

    public bool IsRegistered(string user, int eventId)
    {
        return registrations.ContainsKey(user) && registrations[user].Contains(eventId);
    }

    // Throws when the user is already on the list, so the caller can
    // catch it and show a friendly message instead of registering twice.
    public void Register(string user, int eventId)
    {
        if (IsRegistered(user, eventId))
        {
            throw new InvalidOperationException("This user is already registered for that event.");
        }

        if (!registrations.ContainsKey(user))
        {
            registrations[user] = new List<int>();
        }

        registrations[user].Add(eventId);
    }

    public void MarkAttended(string user, int eventId)
    {
        attended.Add(user + "|" + eventId);
    }

    public bool HasAttended(string user, int eventId)
    {
        return attended.Contains(user + "|" + eventId);
    }

    // The events a user signed up for, soonest first.
    public List<Event> GetRegisteredEvents(string user)
    {
        List<Event> result = new();

        if (registrations.ContainsKey(user))
        {
            foreach (int id in registrations[user])
            {
                Event? e = eventService.FindEvent(id);

                if (e != null)
                {
                    result.Add(e);
                }
            }
        }

        return result.OrderBy(e => e.EventDate).ToList();
    }

    public int GetRegistrationCount(string user)
    {
        if (registrations.ContainsKey(user))
        {
            return registrations[user].Count;
        }

        return 0;
    }
}
