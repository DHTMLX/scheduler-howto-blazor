function initScheduler() {
    scheduler.plugins({
        recurring: true
    });

    // The C# DTO emits ISO yyyy-MM-ddTHH:mm:ss; the default date_format config can't express
    // the "T" delimiter, so override format_date / parse_date instead.
    scheduler.templates.format_date = function (date) {
        return date.toISOString();
    };
    scheduler.templates.parse_date = function (datestr) {
        return new Date(datestr);
    };

    scheduler.init("scheduler_here", new Date(), "week");
    scheduler.setLoadMode("day");
    scheduler.load("/api/scheduler");
    const dp = scheduler.createDataProcessor({
        url: "/api/scheduler",
        mode: "REST-JSON"
    });
}
