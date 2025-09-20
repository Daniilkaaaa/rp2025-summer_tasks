using System;
using System.Collections.Generic;

public class MeetingSchedule
{
    private readonly Dictionary<string, DateTimeInterval> meetings;
    private readonly SortedSet<DateTimeInterval> intervals;

    public MeetingSchedule()
    {
        meetings = new Dictionary<string, DateTimeInterval>();
        intervals = new SortedSet<DateTimeInterval>();
    }

    public bool IsBusy(DateTimeInterval interval)
    {
        if (interval == null)
        {
            throw new ArgumentNullException(nameof(interval));
        }

        foreach (DateTimeInterval existingInterval in intervals)
        {
            if (interval.Overlaps(existingInterval))
            {
                return true;
            }
        }

        return false;
    }

    public void Add(string meetingId, DateTimeInterval interval)
    {
        if (string.IsNullOrEmpty(meetingId))
        {
            throw new ArgumentException("Meeting ID cannot be null or empty", nameof(meetingId));
        }

        if (interval == null)
        {
            throw new ArgumentNullException(nameof(interval));
        }

        if (interval.End <= DateTime.Now)
        {
            throw new InvalidOperationException("Cannot add a meeting that has already ended");
        }

        if (meetings.ContainsKey(meetingId))
        {
            return;
        }

        if (IsBusy(interval))
        {
            throw new InvalidOperationException("Meeting overlaps with existing meetings");
        }

        meetings.Add(meetingId, interval);
        intervals.Add(interval);
    }

    public bool ContainsMeeting(string meetingId)
    {
        return meetings.ContainsKey(meetingId);
    }

    public DateTimeInterval? GetMeetingInterval(string meetingId)
    {
        return meetings.TryGetValue(meetingId, out DateTimeInterval? interval) ? interval : null;
    }
}