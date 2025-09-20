using System;
using System.Collections.Generic;

public class DateTimeInterval : IComparable<DateTimeInterval>
{
    private DateTime _start;
    private readonly DateTime _end;

    public DateTimeInterval(DateTime start, DateTime end)
    {
        if (end <= start)
        {
            throw new ArgumentException("End must be greater than Start");
        }

        this._start = start;
        this._end = end;
    }

    public DateTime Start => _start;

    public DateTime End => _end;

    public TimeSpan Duration => _end - _start;

    public bool Overlaps(DateTimeInterval other)
    {
        if (other == null)
        {
            return false;
        }

        return _start < other._end && other._start < _end;
    }

#pragma warning disable CS8767
    public int CompareTo(DateTimeInterval other)
#pragma warning restore CS8767 
    {
        if (other == null)
        {
            return 1;
        }

        return _start.CompareTo(other._start);
    }

#pragma warning disable CS8765
    public override bool Equals(object obj)
#pragma warning restore CS8765
    {
        return obj is DateTimeInterval other &&
               _start == other._start &&
               _end == other._end;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(_start, _end);
    }
}