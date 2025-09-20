using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MeetingRoom
{
    private readonly MeetingSchedule schedule;

    public MeetingRoom(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Room name cannot be null or empty", nameof(name));
        }

        Name = name;
        schedule = new MeetingSchedule();
    }

    public string Name { get; }

    public bool IsBusy(DateTimeInterval interval)
    {
        return schedule.IsBusy(interval);
    }

    public void Add(string meetingId, DateTimeInterval interval)
    {
        schedule.Add(meetingId, interval);
    }

    public bool ContainsMeeting(string meetingId)
    {
        return schedule.ContainsMeeting(meetingId);
    }
}