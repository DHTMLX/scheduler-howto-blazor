namespace BlazorApp.Models;

public class WebAPIEvent
{
    public int id { get; set; }
    public string? text { get; set; }
    public string? start_date { get; set; }
    public string? end_date { get; set; }
    public int? duration { get; set; }
    public string? rrule { get; set; }
    public string? recurring_event_id { get; set; }
    public string? original_start { get; set; }
    public bool? deleted { get; set; }

    // SchedulerEvent -> WebAPIEvent
    public static explicit operator WebAPIEvent(SchedulerEvent ev)
    {
        return new WebAPIEvent
        {
            id = ev.Id,
            text = ev.Text,
            start_date = ev.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
            end_date = ev.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
            duration = ev.Duration,
            rrule = ev.Rrule,
            recurring_event_id = ev.RecurringEventId,
            original_start = ev.OriginalStart,
            deleted = ev.Deleted
        };
    }

    // WebAPIEvent -> SchedulerEvent
    public static explicit operator SchedulerEvent(WebAPIEvent ev)
    {
        return new SchedulerEvent
        {
            Id = ev.id,
            Text = ev.text,
            StartDate = ev.start_date != null ? DateTime.Parse(ev.start_date) : DateTime.UtcNow,
            EndDate = ev.end_date != null ? DateTime.Parse(ev.end_date) : DateTime.UtcNow,
            Duration = ev.duration,
            Rrule = ev.rrule,
            RecurringEventId = ev.recurring_event_id,
            OriginalStart = ev.original_start,
            Deleted = ev.deleted ?? false
        };
    }
}
