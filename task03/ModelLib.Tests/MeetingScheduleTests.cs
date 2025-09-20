using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MeetingScheduleTests
{
    [Theory]
    [MemberData(nameof(IsBusyTestData))]
    public void IsBusy_VariousScenarios_ReturnsExpectedResult(
        List<(string id, DateTime start, DateTime end)> existingMeetings,
        DateTime testStart,
        DateTime testEnd,
        bool expectedIsBusy)
    {
        MeetingSchedule schedule = new MeetingSchedule();
        foreach ((string id, DateTime start, DateTime end) meeting in existingMeetings)
        {
            schedule.Add(meeting.id, new DateTimeInterval(meeting.start, meeting.end));
        }

        DateTimeInterval testInterval = new DateTimeInterval(testStart, testEnd);

        bool result = schedule.IsBusy(testInterval);
        Assert.Equal(expectedIsBusy, result);
    }

    public static IEnumerable<object[]> IsBusyTestData()
    {
        DateTime now = DateTime.Now;

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>(),
            now.AddHours(1),
            now.AddHours(2),
            false,
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(3), now.AddHours(4)),
            },
            now.AddHours(1),
            now.AddHours(2),
            false,
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            now.AddHours(1.5),
            now.AddHours(2.5),
            true,
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            now.AddHours(2),
            now.AddHours(3),
            false,
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
                ("meeting2", now.AddHours(3), now.AddHours(4)),
            },
            now.AddHours(1.5),
            now.AddHours(3.5),
            true,
        };
    }

    [Theory]
    [MemberData(nameof(AddMeetingTestData))]
    public void AddMeeting_VariousScenarios_ThrowsExpectedException(
        List<(string id, DateTime start, DateTime end)> existingMeetings,
        string newMeetingId,
        DateTime newStart,
        DateTime newEnd,
        Type expectedExceptionType)
    {
        MeetingSchedule schedule = new MeetingSchedule();
        foreach ((string id, DateTime start, DateTime end) meeting in existingMeetings)
        {
            schedule.Add(meeting.id, new DateTimeInterval(meeting.start, meeting.end));
        }

        DateTimeInterval newInterval = new DateTimeInterval(newStart, newEnd);

        if (expectedExceptionType == null)
        {
            schedule.Add(newMeetingId, newInterval);
            Assert.True(schedule.ContainsMeeting(newMeetingId));
        }
        else
        {
            Assert.Throws(expectedExceptionType, () => schedule.Add(newMeetingId, newInterval));
        }
    }

    public static IEnumerable<object[]> AddMeetingTestData()
    {
        DateTime now = DateTime.Now;

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>(),
            "meeting1",
            now.AddHours(1),
            now.AddHours(2),
            null!,
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            "meeting2",
            now.AddHours(1.5),
            now.AddHours(2.5),
            typeof(InvalidOperationException),
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>(),
            "meeting1",
            now.AddHours(-2),
            now.AddHours(-1),
            typeof(InvalidOperationException),
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            "meeting1",
            now.AddHours(1),
            now.AddHours(2),
            null!,
        };
    }
}