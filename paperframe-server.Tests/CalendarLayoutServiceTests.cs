using FluentAssertions;
using paperframe_server.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace paperframe_server.Tests;

public class CalendarLayoutServiceTests
{
    [Fact]
    public void CompileScript_generates_valid_fbink_shell_script()
    {
        var service = new CalendarLayoutService();
        var config = new AppSettings.CalendarConfig
        {
            IcalUrls = new[] { "https://calendar.example/feed.ics" },
            CultureInfoName = "en-US",
            TimeZoneId = "UTC",
            HeaderToday = "Today Label",
            HeaderTomorrow = "Tomorrow Label",
            FbinkPath = "/mnt/us/libkh/bin/fbink",
            FontPath = "/mnt/us/documents/Cal_Sans/CalSans-Regular.ttf"
        };

        var referenceDate = new DateTime(2026, 5, 25, 12, 0, 0, DateTimeKind.Utc);
        var events = new List<ICalendarService.CalendarEntry>
        {
            new()
            {
                UtcDate = referenceDate,
                Summary = "Diner with $Family",
                IsAllDayEvent = false
            }
        };

        var context = new CalendarLayoutContext
        {
            Config = config,
            ScaleMultiplier = 1.0m,
            ReferenceDate = referenceDate,
            Culture = CultureInfo.GetCultureInfo("en-US"),
            TimeZone = TimeZoneInfo.Utc,
            Events = events
        };

        var script = service.CompileScript(context);

        script.Should().StartWith("#!/bin/sh");
        script.Should().Contain("FBINK=\"/mnt/us/libkh/bin/fbink\"");
        script.Should().Contain("Diner with Family");
        script.Should().NotContain("$Family");
        script.Should().Contain("TODAY LABEL");
    }

    [Fact]
    public void CompileScript_puts_next_year_events_after_this_year_events()
    {
        var script = CompileFor(
            new DateTime(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc),
            ("New Year", new DateTime(2027, 1, 1, 10, 0, 0, DateTimeKind.Utc)),
            ("Today Event", new DateTime(2026, 12, 27, 15, 0, 0, DateTimeKind.Utc)),
            ("Late December", new DateTime(2026, 12, 30, 9, 0, 0, DateTimeKind.Utc)));

        script.Should().MatchRegex("(?s)TODAY LABEL.*Today Event.*Late December.*1 JANUARY.*New Year");
    }

    [Fact]
    public void CompileScript_labels_first_of_january_as_tomorrow_on_new_years_eve()
    {
        var script = CompileFor(
            new DateTime(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc),
            ("New Year", new DateTime(2027, 1, 1, 10, 0, 0, DateTimeKind.Utc)));

        script.Should().Contain("TOMORROW LABEL");
        script.Should().NotContain("1 JANUARY");
    }

    private static string CompileFor(DateTime referenceDate, params (string Summary, DateTime UtcDate)[] events)
        => new CalendarLayoutService().CompileScript(new CalendarLayoutContext
        {
            Config = new AppSettings.CalendarConfig
            {
                HeaderToday = "Today Label",
                HeaderTomorrow = "Tomorrow Label",
                FbinkPath = "/mnt/us/libkh/bin/fbink"
            },
            ScaleMultiplier = 1.0m,
            ReferenceDate = referenceDate,
            Culture = CultureInfo.GetCultureInfo("en-US"),
            TimeZone = TimeZoneInfo.Utc,
            Events = events
                .Select(e => new ICalendarService.CalendarEntry { UtcDate = e.UtcDate, Summary = e.Summary })
                .ToList()
        });
}
