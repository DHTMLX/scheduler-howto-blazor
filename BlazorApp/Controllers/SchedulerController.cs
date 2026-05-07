using BlazorApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp.Controllers;

[ApiController]
[Route("api/scheduler")]
public class SchedulerController : ControllerBase
{
    private static List<SchedulerEvent> _events = new()
    {
        new SchedulerEvent
        {
            Id = 1,
            Text = "Test event 1",
            StartDate = DateTime.Now.Date.AddHours(6),
            EndDate = DateTime.Now.Date.AddHours(8)
        },
        new SchedulerEvent
        {
            Id = 2,
            Text = "Test event 2",
            StartDate = DateTime.Now.Date.AddHours(9),
            EndDate = DateTime.Now.Date.AddHours(11)
        }
    };

    private static int _nextId = 3;

    [HttpGet]
    public IActionResult Get([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        IEnumerable<SchedulerEvent> filteredEvents = _events;

        if (from.HasValue && to.HasValue)
        {
            filteredEvents = _events.Where(e =>
                e.StartDate < to.Value &&
                e.EndDate > from.Value);
        }

        var result = filteredEvents.Select(e => (WebAPIEvent)e).ToList();
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Post([FromBody] WebAPIEvent dto)
    {
        if (!ModelState.IsValid) return BadRequest();
        var evt = (SchedulerEvent)dto;
        var action = "inserted";
        if (dto.deleted == true)
        {
            // Delete a single occurrence from recurring series
            action = "deleted";
        }
        evt.Id = _nextId++;
        _events.Add(evt);
        return Ok(new { tid = evt.Id, action });
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] WebAPIEvent dto)
    {
        if (!ModelState.IsValid) return BadRequest();
        var index = _events.FindIndex(e => e.Id == id);
        if (index == -1) return NotFound();

        var evt = _events[index];
        // Update all properties
        evt.Text = dto.text;
        evt.StartDate = (dto.start_date != null) ? DateTime.Parse(dto.start_date) : evt.StartDate;
        evt.EndDate = (dto.end_date != null) ? DateTime.Parse(dto.end_date) : evt.EndDate;
        evt.Duration = dto.duration;
        evt.Rrule = dto.rrule;
        evt.RecurringEventId = dto.recurring_event_id;
        evt.OriginalStart = dto.original_start;
        evt.Deleted = dto.deleted ?? false;

        // If editing series (rrule present, no recurring_event_id), delete all child occurrences
        if (!string.IsNullOrEmpty(evt.Rrule) && string.IsNullOrEmpty(evt.RecurringEventId))
        {
            var children = _events
                .Where(e => !string.IsNullOrEmpty(e.RecurringEventId)
                    && e.RecurringEventId == evt.Id.ToString())
                .ToList();
            foreach (var child in children)
            {
                _events.Remove(child);
            }
        }

        return Ok(new { action = "updated" });
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var evtIndex = _events.FindIndex(e => e.Id == id);
        if (evtIndex == -1) return NotFound();

        var evt = _events[evtIndex];

        if (!string.IsNullOrEmpty(evt.RecurringEventId))
        {
            // Deleting modified occurrence: soft-delete (set deleted = true)
            evt.Deleted = true;
        }
        else
        {
            // Deleting series or standalone: remove children + itself
            if (!string.IsNullOrEmpty(evt.Rrule))
            {
                var children = _events
                    .Where(e => !string.IsNullOrEmpty(e.RecurringEventId)
                        && e.RecurringEventId == evt.Id.ToString())
                    .ToList();
                foreach (var child in children)
                {
                    _events.Remove(child);
                }
            }
            _events.RemoveAt(evtIndex);
        }

        return Ok(new { action = "deleted" });
    }
}
