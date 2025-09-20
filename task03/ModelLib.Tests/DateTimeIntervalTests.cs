using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class DateTimeIntervalTests
{
    [Theory]
    [MemberData(nameof(ConstructorTestData))]
    public void Constructor_ValidInterval_CreatesSuccessfully(
        DateTime start,
        DateTime end,
        TimeSpan expectedDuration)
    {
        DateTimeInterval interval = new DateTimeInterval(start, end);

        Assert.Equal(start, interval.Start);
        Assert.Equal(end, interval.End);
        Assert.Equal(expectedDuration, interval.Duration);
    }

    public static IEnumerable<object[]> ConstructorTestData()
    {
        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            TimeSpan.FromHours(1),
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 10, 30, 0),
            TimeSpan.FromMinutes(30),
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 1),
            TimeSpan.FromSeconds(1),
        };
    }

    [Theory]
    [MemberData(nameof(InvalidConstructorTestData))]
    public void Constructor_InvalidInterval_ThrowsArgumentException(
        DateTime start,
        DateTime end)
    {
        Assert.Throws<ArgumentException>(() => new DateTimeInterval(start, end));
    }

    public static IEnumerable<object[]> InvalidConstructorTestData()
    {
        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 0),
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 0),
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 16, 10, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 0),
        };
    }

    [Theory]
    [MemberData(nameof(OverlapsTestData))]
    public void Overlaps_VariousIntervals_ReturnsExpectedResult(
        DateTime start1,
        DateTime end1,
        DateTime start2,
        DateTime end2,
        bool expectedOverlap)
    {
        DateTimeInterval interval1 = new DateTimeInterval(start1, end1);
        DateTimeInterval interval2 = new DateTimeInterval(start2, end2);
        bool result = interval1.Overlaps(interval2);
        Assert.Equal(expectedOverlap, result);
    }

    public static IEnumerable<object[]> OverlapsTestData()
    {
        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            new DateTime(2024, 1, 15, 13, 0, 0),
            false,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            false,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 13, 0, 0),
            true,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 13, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            true,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 10, 30, 0),
            new DateTime(2024, 1, 15, 11, 30, 0),
            true,
        };
    }

    [Theory]
    [MemberData(nameof(CompareToTestData))]
    public void CompareTo_VariousIntervals_ReturnsExpectedComparisonResult(
        DateTime start1,
        DateTime end1,
        DateTime start2,
        DateTime end2,
        int expectedComparison)
    {
        DateTimeInterval interval1 = new DateTimeInterval(start1, end1);
        DateTimeInterval interval2 = new DateTimeInterval(start2, end2);
        int result = interval1.CompareTo(interval2);
        Assert.Equal(expectedComparison, result);
    }

    public static IEnumerable<object[]> CompareToTestData()
    {
        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            new DateTime(2024, 1, 15, 13, 0, 0),
            -1,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 12, 0, 0),
            new DateTime(2024, 1, 15, 13, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            1,
        };

        yield return new object[]
        {
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 11, 0, 0),
            new DateTime(2024, 1, 15, 10, 0, 0),
            new DateTime(2024, 1, 15, 12, 0, 0),
            0,
        };
    }
}