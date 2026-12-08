namespace EventEase.Data;

// One event that EventEase can list, show details for and take registrations on.
public class Event
{
    public int Id { get; set; }

    public string EventName { get; set; } = string.Empty;

    public DateTime EventDate { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
