using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MeetingRoomTests
{
    [Theory]
    [MemberData(nameof(MeetingRoomTestData))]
    public void MeetingRoom_AddAndCheckBusy_WorksCorrectly(
        string roomName,
        List<(string id, DateTime start, DateTime end)> meetingsToAdd,
        DateTime testStart,
        DateTime testEnd,
        bool expectedIsBusy)
    {
        MeetingRoom room = new MeetingRoom(roomName);
        foreach ((string id, DateTime start, DateTime end) meeting in meetingsToAdd)
        {
            room.Add(meeting.id, new DateTimeInterval(meeting.start, meeting.end));
        }

        DateTimeInterval testInterval = new DateTimeInterval(testStart, testEnd);
        bool isBusy = room.IsBusy(testInterval);
        Assert.Equal(expectedIsBusy, isBusy);
        Assert.Equal(roomName, room.Name);
    }

    public static IEnumerable<object[]> MeetingRoomTestData()
    {
        DateTime now = DateTime.Now;

        yield return new object[]
        {
            "Conference Room A",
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
            "Room 101",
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
    [MemberData(nameof(MeetingRoomConstructorTestData))]
    public void MeetingRoom_Constructor_InvalidName_ThrowsArgumentException(string roomName)
    {
        Assert.Throws<ArgumentException>(() => new MeetingRoom(roomName));
    }

    public static IEnumerable<object[]> MeetingRoomConstructorTestData()
    {
        yield return new object[] { null! };
        yield return new object[] { "" };
        yield return new object[] { "   " };
    }

    [Theory]
    [MemberData(nameof(ContainsMeetingTestData))]
    public void MeetingRoom_ContainsMeeting_ReturnsCorrectResult(
        string roomName,
        List<(string id, DateTime start, DateTime end)> meetingsToAdd,
        string meetingToCheck,
        bool expectedContains)
    {
        MeetingRoom room = new MeetingRoom(roomName);

        foreach ((string id, DateTime start, DateTime end) meeting in meetingsToAdd)
        {
            room.Add(meeting.id, new DateTimeInterval(meeting.start, meeting.end));
        }

        bool contains = room.ContainsMeeting(meetingToCheck);
        Assert.Equal(expectedContains, contains);
    }

    public static IEnumerable<object[]> ContainsMeetingTestData()
    {
        DateTime now = DateTime.Now;

        yield return new object[]
        {
            "Test Room",
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            "meeting1",
            true,
        };

        yield return new object[]
        {
            "Test Room",
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            "meeting2",
            false,
        };
    }

    [Theory]
    [MemberData(nameof(AddPastMeetingTestData))]
    public void MeetingRoom_AddPastMeeting_ThrowsInvalidOperationException(
        DateTime start,
        DateTime end)
    {
        MeetingRoom room = new MeetingRoom("Test Room");
        DateTimeInterval pastInterval = new DateTimeInterval(start, end);
        Assert.Throws<InvalidOperationException>(() => room.Add("pastMeeting", pastInterval));
    }

    public static IEnumerable<object[]> AddPastMeetingTestData()
    {
        yield return new object[] { DateTime.Now.AddHours(-2), DateTime.Now.AddHours(-1) };
        yield return new object[] { DateTime.Now.AddMinutes(-30), DateTime.Now.AddMinutes(-15) };
    }

    [Theory]
    [MemberData(nameof(AddOverlappingMeetingTestData))]
    public void MeetingRoom_AddOverlappingMeeting_ThrowsInvalidOperationException(
        List<(string id, DateTime start, DateTime end)> existingMeetings,
        DateTime newStart,
        DateTime newEnd)
    {
        MeetingRoom room = new MeetingRoom("Test Room");

        foreach ((string id, DateTime start, DateTime end) meeting in existingMeetings)
        {
            room.Add(meeting.id, new DateTimeInterval(meeting.start, meeting.end));
        }

        DateTimeInterval overlappingInterval = new DateTimeInterval(newStart, newEnd);
        Assert.Throws<InvalidOperationException>(() => room.Add("overlappingMeeting", overlappingInterval));
    }

    public static IEnumerable<object[]> AddOverlappingMeetingTestData()
    {
        DateTime now = DateTime.Now;

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(1), now.AddHours(2)),
            },
            now.AddHours(1.5),
            now.AddHours(2.5),
        };

        yield return new object[]
        {
            new List<(string, DateTime, DateTime)>
            {
                ("meeting1", now.AddHours(2), now.AddHours(3)),
            },
            now.AddHours(1),
            now.AddHours(2.5),
        };
    }

    [Theory]
    [MemberData(nameof(AddSameMeetingTestData))]
    public void MeetingRoom_AddSameMeetingTwice_DoesNothing(
    string meetingId,
    DateTime start,
    DateTime end)
    {
        MeetingRoom room = new MeetingRoom("Test Room");
        DateTimeInterval interval = new DateTimeInterval(start, end);

        room.Add(meetingId, interval);

        room.Add(meetingId, interval);

        Assert.True(room.ContainsMeeting(meetingId));
    }

    public static IEnumerable<object[]> AddSameMeetingTestData()
    {
        DateTime now = DateTime.Now;
        yield return new object[] { "meeting1", now.AddHours(10), now.AddHours(11) };
        yield return new object[] { "meeting2", now.AddHours(12), now.AddHours(13) };
    }
}