using GeometryLib;

using Xunit;

namespace GeometryLib.Tests;

public class Point2DTests
{
    [Theory]
    [MemberData(nameof(DistanceToTestData))]
    public void Can_calculate_distance(Point2D a, Point2D b, double expectedDistance)
    {
        Assert.Equal(expectedDistance, a.DistanceTo(b), precision: Point2D.Precision);
        Assert.Equal(expectedDistance, b.DistanceTo(a), precision: Point2D.Precision);
    }

    public static TheoryData<Point2D, Point2D, double> DistanceToTestData()
    {
        return new TheoryData<Point2D, Point2D, double>
        {
            { new Point2D(0, 0), new Point2D(0, 0), 0 },
            { new Point2D(0, 0), new Point2D(3, 0), 3 },
            { new Point2D(0, 0), new Point2D(0, 4), 4 },
            { new Point2D(1, 1), new Point2D(4, 5), 5 },
        };
    }

    [Theory]
    [MemberData(nameof(EqualsTestData))]
    public void Can_check_equality(Point2D a, Point2D b, bool expected)
    {
        Assert.Equal(expected, a.Equals(b));
        Assert.Equal(expected, b.Equals(a));
        Assert.Equal(expected, a == b);
        Assert.Equal(expected, b == a);
        Assert.Equal(!expected, a != b);
        Assert.Equal(!expected, b != a);
    }

    public static TheoryData<Point2D, Point2D, bool> EqualsTestData()
    {
        return new TheoryData<Point2D, Point2D, bool>
        {
            { new Point2D(0, 0), new Point2D(0, 0), true },
            { new Point2D(1.00000000001, 2.00000000001), new Point2D(1.0, 2.0), true },
            { new Point2D(0, 0), new Point2D(1, 0), false },
            { new Point2D(0, 0), new Point2D(0, 1), false },
            { new Point2D(0, 0), new Point2D(1, 1), false },
        };
    }
}