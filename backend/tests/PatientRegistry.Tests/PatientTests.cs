using PatientRegistry.Api.Domain;

namespace PatientRegistry.Tests;

public class PatientTests
{
    private static Patient Create(DateTime dob, string name = "Ola Nordmann") => new(name, dob);

    // ---- Construction ----

    [Fact]
    public void Constructor_GeneratesUniqueIds()
    {
        var a = Create(new DateTime(1990, 1, 1));
        var b = Create(new DateTime(1990, 1, 1));

        Assert.NotEqual(Guid.Empty, a.Id);
        Assert.NotEqual(a.Id, b.Id);
    }

    [Fact]
    public void Constructor_TrimsName()
    {
        Assert.Equal("Ola", Create(new DateTime(1990, 1, 1), "  Ola  ").Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidName_Throws(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Patient(name!, new DateTime(1990, 1, 1)));
    }
    
    [Fact]
    public void Constructor_FutureDateOfBirth_Throws()
    {
        var future = DateTime.Today.AddDays(1);
        Assert.Throws<ArgumentException>(() => new Patient("Flott Navn", future));
    }

    // ---- Conditions ----

    [Fact]
    public void AddCondition_AddsTrimmedCondition()
    {
        var p = Create(new DateTime(1990, 1, 1));

        var c = p.AddCondition("  Diabetes ");

        Assert.Single(p.Conditions);
        Assert.Equal("Diabetes", c.Name);
    }

    [Theory]
    [InlineData("diabetes")]
    [InlineData("DIABETES")]
    [InlineData("  Diabetes  ")]
    public void AddCondition_DuplicateIgnoringCase_Throws(string duplicate)
    {
        var p = Create(new DateTime(1990, 1, 1));
        p.AddCondition("Diabetes");

        Assert.Throws<InvalidOperationException>(() => p.AddCondition(duplicate));
        Assert.Single(p.Conditions);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void AddCondition_Blank_Throws(string? name)
    {
        var p = Create(new DateTime(1990, 1, 1));

        Assert.Throws<ArgumentException>(() => p.AddCondition(name!));
    }

    [Fact]
    public void RemoveCondition_Existing_ReturnsTrueAndRemoves()
    {
        var p = Create(new DateTime(1990, 1, 1));
        var c = p.AddCondition("Hypertensjon");

        Assert.True(p.RemoveCondition(c.Id));
        Assert.Empty(p.Conditions);
    }

    [Fact]
    public void RemoveCondition_Unknown_ReturnsFalse()
    {
        var p = Create(new DateTime(1990, 1, 1));
        p.AddCondition("Diabetes");

        Assert.False(p.RemoveCondition(Guid.NewGuid()));
        Assert.Single(p.Conditions);
    }

    [Fact]
    public void Condition_BlankName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Condition(" "));
    }

    // ---- GetAge: basics and edge cases ----

    [Theory]
    [InlineData("2000-06-15", "2024-06-14", 23)] // day before birthday
    [InlineData("2000-06-15", "2024-06-15", 24)] // on birthday
    [InlineData("2000-06-15", "2024-06-16", 24)] // day after birthday
    [InlineData("2000-12-31", "2024-12-30", 23)] // end-of-year birthday
    [InlineData("2000-12-31", "2024-12-31", 24)]
    [InlineData("2000-01-01", "2023-12-31", 23)] // start-of-year birthday
    [InlineData("2000-01-01", "2024-01-01", 24)]
    public void GetAge_ReturnsCompletedYears(string dob, string today, int expected)
    {
        var p = Create(DateTime.Parse(dob));

        Assert.Equal(expected, p.GetAge(DateTime.Parse(today)));
    }

    [Fact]
    public void GetAge_BornToday_IsZero()
    {
        var today = new DateTime(2024, 5, 10);

        Assert.Equal(0, Create(today).GetAge(today));
    }

    [Fact]
    public void GetAge_BornYesterdayOneYearAgo_IsZeroUntilBirthday()
    {
        Assert.Equal(0, Create(new DateTime(2023, 5, 11)).GetAge(new DateTime(2024, 5, 10)));
        Assert.Equal(1, Create(new DateTime(2023, 5, 11)).GetAge(new DateTime(2024, 5, 11)));
    }

    [Fact]
    public void GetAge_BornTomorrow_IsNegative()
    {
        // Future birth dates are invalid; documents current behavior so API validation must reject them.
        Assert.True(Create(new DateTime(2024, 5, 11)).GetAge(new DateTime(2024, 5, 10)) < 0);
    }

    [Fact]
    public void GetAge_IgnoresTimeOfDayOnBothDates()
    {
        var p = Create(new DateTime(2000, 6, 15, 23, 59, 59));

        Assert.Equal(24, p.GetAge(new DateTime(2024, 6, 15, 0, 0, 1)));
        Assert.Equal(23, p.GetAge(new DateTime(2024, 6, 14, 23, 59, 59)));
    }

    [Fact]
    public void GetAge_NoArgument_MatchesToday()
    {
        var p = Create(new DateTime(1980, 3, 3));

        Assert.Equal(p.GetAge(DateTime.Today), p.GetAge());
    }

    // ---- GetAge: 29 February ----

    [Theory]
    [InlineData("2023-02-27", 22)]
    [InlineData("2023-02-28", 22)] // non-leap year: not yet 23 on 28 Feb
    [InlineData("2023-03-01", 23)] // turns 23 on 1 March
    [InlineData("2024-02-28", 23)]
    [InlineData("2024-02-29", 24)] // leap year: real birthday
    [InlineData("2024-03-01", 24)]
    public void GetAge_BornOnLeapDay(string today, int expected)
    {
        var p = Create(new DateTime(2000, 2, 29));

        Assert.Equal(expected, p.GetAge(DateTime.Parse(today)));
    }

    [Fact]
    public void GetAge_LeapDayBirth_EvaluatedOnLeapDay_Today()
    {
        // Evaluating on 29 Feb of another leap year, born on a non-leap-day date.
        Assert.Equal(24, Create(new DateTime(2000, 2, 28)).GetAge(new DateTime(2024, 2, 29)));
        Assert.Equal(23, Create(new DateTime(2000, 3, 1)).GetAge(new DateTime(2024, 2, 29)));
    }

    [Fact]
    public void GetAge_CenturyNonLeapYear1900_2100()
    {
        var p = Create(new DateTime(2000, 2, 29)); // 2000 is a leap year (divisible by 400)

        Assert.Equal(98, p.GetAge(new DateTime(2099, 2, 28)));
        Assert.Equal(99, p.GetAge(new DateTime(2099, 3, 1)));
        Assert.Equal(100, p.GetAge(new DateTime(2100, 3, 1))); // 2100 is not a leap year
        Assert.Equal(99, p.GetAge(new DateTime(2100, 2, 28)));
    }

    // ---- GetAge: time zones ----

    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

    [Fact]
    public void GetAge_SameInstant_DifferentTimeZones_CanDifferByLocalDate()
    {
        // 2024-06-14 23:30 UTC is already 2024-06-15 in Oslo (UTC+2) but 2024-06-14 in New York.
        var instant = new DateTimeOffset(2024, 6, 14, 23, 30, 0, TimeSpan.Zero);
        var p = Create(new DateTime(2000, 6, 15));

        var oslo = TimeZoneInfo.ConvertTime(instant, Zone("Europe/Oslo")).DateTime;
        var newYork = TimeZoneInfo.ConvertTime(instant, Zone("America/New_York")).DateTime;

        Assert.Equal(24, p.GetAge(oslo));
        Assert.Equal(23, p.GetAge(newYork));
    }

    [Fact]
    public void GetAge_NewYearsEve_AcrossDateLine()
    {
        var instant = new DateTimeOffset(2024, 1, 1, 10, 0, 0, TimeSpan.Zero);
        var p = Create(new DateTime(2000, 1, 1));

        var kiritimati = TimeZoneInfo.ConvertTime(instant, Zone("Pacific/Kiritimati")).DateTime; // UTC+14
        var pagoPago = TimeZoneInfo.ConvertTime(instant, Zone("Pacific/Pago_Pago")).DateTime;    // UTC-11

        Assert.Equal(24, p.GetAge(kiritimati));
        Assert.Equal(23, p.GetAge(pagoPago)); // still 31 Dec 2023 there
    }

    [Fact]
    public void GetAge_LeapDay_InstantNearMidnightDependsOnZone()
    {
        // 2023-02-28 23:30 UTC = 2023-03-01 00:30 in Oslo? No: Oslo is UTC+1 => 2023-03-01 00:30.
        var instant = new DateTimeOffset(2023, 2, 28, 23, 30, 0, TimeSpan.Zero);
        var p = Create(new DateTime(2000, 2, 29));

        Assert.Equal(23, p.GetAge(TimeZoneInfo.ConvertTime(instant, Zone("Europe/Oslo")).DateTime));
        Assert.Equal(22, p.GetAge(TimeZoneInfo.ConvertTime(instant, TimeZoneInfo.Utc).DateTime));
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void GetAge_DateOfBirthKindDoesNotShiftTheDate(DateTimeKind kind)
    {
        // Calendar date of birth must be treated as-is regardless of Kind (no implicit zone conversion).
        var dob = DateTime.SpecifyKind(new DateTime(2000, 6, 15, 0, 0, 0), kind);
        var p = Create(dob);

        Assert.Equal(24, p.GetAge(new DateTime(2024, 6, 15)));
        Assert.Equal(23, p.GetAge(new DateTime(2024, 6, 14)));
    }

    [Fact]
    public void GetAge_DaylightSavingTransitionDay_Unaffected()
    {
        // Oslo spring-forward 2024-03-31; birthday that day.
        var p = Create(new DateTime(2000, 3, 31));
        var oslo = Zone("Europe/Oslo");
        var afterTransition = TimeZoneInfo.ConvertTime(new DateTimeOffset(2024, 3, 31, 12, 0, 0, TimeSpan.Zero), oslo).DateTime;

        Assert.Equal(24, p.GetAge(afterTransition));
        Assert.Equal(23, p.GetAge(new DateTime(2024, 3, 30, 23, 59, 59)));
    }
}
