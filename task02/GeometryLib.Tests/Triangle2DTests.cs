using GeometryLib;

namespace GeometryLib.Tests
{
    public class Triangle2DTests
    {
        public static TheoryData<Point2D, Point2D, Point2D> ConstructorCollinearPointsData => new()
        {
            { new Point2D(0, 0), new Point2D(1, 1), new Point2D(2, 2) },
            { new Point2D(0, 0), new Point2D(0, 1), new Point2D(0, 2) },
            { new Point2D(1, 1), new Point2D(2, 2), new Point2D(3, 3) },
            { new Point2D(5, 5), new Point2D(10, 10), new Point2D(15, 15) },
        };

        public static TheoryData<Point2D, Point2D, Point2D, double, double, double> SidesCalculatedData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 4), 3, 5, 4 },
            { new Point2D(0, 0), new Point2D(5, 0), new Point2D(0, 12), 5, 13, 12 },
            { new Point2D(1, 1), new Point2D(4, 1), new Point2D(1, 5), 3, 5, 4 },
        };

        public static TheoryData<Point2D, Point2D, Point2D, double> PerimeterCalculatedData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 4), 12 },
            { new Point2D(0, 0), new Point2D(5, 0), new Point2D(0, 12), 30 },
            { new Point2D(1, 1), new Point2D(4, 1), new Point2D(1, 5), 12 },
        };

        public static TheoryData<Point2D, Point2D, Point2D, double> AreaCalculatedData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 4), 6 },
            { new Point2D(0, 0), new Point2D(5, 0), new Point2D(0, 12), 30 },
            { new Point2D(1, 1), new Point2D(4, 1), new Point2D(1, 5), 6 },
        };

        public static TheoryData<Point2D, Point2D, Point2D, double, double> CentroidCalculatedData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 3), 1, 1 },
            { new Point2D(0, 0), new Point2D(6, 0), new Point2D(0, 6), 2, 2 },
            { new Point2D(1, 1), new Point2D(4, 1), new Point2D(1, 4), 2, 2 },
        };

        public static TheoryData<Point2D, Point2D, Point2D, bool> IsRightAngledData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 4), true },
            { new Point2D(0, 0), new Point2D(5, 0), new Point2D(0, 12), true },
            { new Point2D(0, 0), new Point2D(2, 0), new Point2D(1, 2), false },
            { new Point2D(1, 1), new Point2D(4, 1), new Point2D(1, 5), true },
        };

        public static TheoryData<Point2D, Point2D, Point2D, Point2D, bool> ContainsPointData => new()
        {
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 3), new Point2D(1, 1), true },
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 3), new Point2D(2, 2), false },
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 3), new Point2D(0, 0), true },
            { new Point2D(0, 0), new Point2D(3, 0), new Point2D(0, 3), new Point2D(1.5, 0), true },
        };

        [Theory]
        [MemberData(nameof(ConstructorCollinearPointsData))]
        public void Constructor_ThrowsForCollinearPoints(Point2D a, Point2D b, Point2D c)
        {
            Assert.Throws<ArgumentException>(() => new Triangle2D(a, b, c));
        }

        [Theory]
        [MemberData(nameof(SidesCalculatedData))]
        public void Sides_CalculatedCorrectly(Point2D a, Point2D b, Point2D c, double expectedAB, double expectedBC, double expectedCA)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);

            Assert.Equal(expectedAB, triangle.SideAB);
            Assert.Equal(expectedBC, triangle.SideBC);
            Assert.Equal(expectedCA, triangle.SideCA);
        }

        [Theory]
        [MemberData(nameof(PerimeterCalculatedData))]
        public void Perimeter_CalculatedCorrectly(Point2D a, Point2D b, Point2D c, double expectedPerimeter)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);
            Assert.Equal(expectedPerimeter, triangle.Perimeter);
        }

        [Theory]
        [MemberData(nameof(AreaCalculatedData))]
        public void Area_CalculatedCorrectly(Point2D a, Point2D b, Point2D c, double expectedArea)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);
            Assert.Equal(expectedArea, triangle.Area);
        }

        [Theory]
        [MemberData(nameof(CentroidCalculatedData))]
        public void Centroid_CalculatedCorrectly(Point2D a, Point2D b, Point2D c, double expectedX, double expectedY)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);
            Point2D centroid = triangle.Centroid;

            Assert.Equal(expectedX, centroid.X);
            Assert.Equal(expectedY, centroid.Y);
        }

        [Theory]
        [MemberData(nameof(IsRightAngledData))]
        public void IsRightAngled_ReturnsCorrectResult(Point2D a, Point2D b, Point2D c, bool expected)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);
            Assert.Equal(expected, triangle.IsRightAngled);
        }

        [Theory]
        [MemberData(nameof(ContainsPointData))]
        public void Contains_ReturnsCorrectResult(Point2D a, Point2D b, Point2D c, Point2D point, bool expected)
        {
            Triangle2D triangle = new Triangle2D(a, b, c);
            Assert.Equal(expected, triangle.Contains(point));
        }
    }
}