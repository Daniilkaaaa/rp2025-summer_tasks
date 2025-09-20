using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib.Tests
{
    public class Point3DTests
    {
        [Theory]
        [MemberData(nameof(DistanceToTestData))]
        public void DistanceTo_CalculatesCorrectDistance(Point3D a, Point3D b, double expectedDistance)
        {
            Assert.Equal(expectedDistance, a.DistanceTo(b), precision: Point3D.Precision);
            Assert.Equal(expectedDistance, b.DistanceTo(a), precision: Point3D.Precision);
        }

#pragma warning disable SA1201
        public static TheoryData<Point3D, Point3D, double> DistanceToTestData
#pragma warning restore SA1201
        {
            get
            {
                return new()
                {
                    { new Point3D(0, 0, 0), new Point3D(0, 0, 0), 0 },
                    { new Point3D(0, 0, 0), new Point3D(3, 0, 0), 3 },
                    { new Point3D(0, 0, 0), new Point3D(0, 4, 0), 4 },
                    { new Point3D(0, 0, 0), new Point3D(0, 0, 5), 5 },
                    { new Point3D(1, 2, 3), new Point3D(4, 6, 8), Math.Sqrt(9 + 16 + 25) },
                    { new Point3D(1, 1, 1), new Point3D(4, 5, 6), Math.Sqrt(9 + 16 + 25) },
                };
            }
        }

        [Theory]
        [MemberData(nameof(EqualsTestData))]
        public void Equals_ReturnsCorrectResult(Point3D a, Point3D b, bool expected)
        {
            Assert.Equal(expected, a.Equals(b));
            Assert.Equal(expected, b.Equals(a));
            Assert.Equal(expected, a == b);
            Assert.Equal(expected, b == a);
            Assert.Equal(!expected, a != b);
            Assert.Equal(!expected, b != a);
        }

#pragma warning disable SA1201
        public static TheoryData<Point3D, Point3D, bool> EqualsTestData
#pragma warning restore SA1201
        {
            get
            {
                return new()
                {
                    { new Point3D(0, 0, 0), new Point3D(0, 0, 0), true },
                    { new Point3D(1.00000000001, 2.00000000001, 3.00000000001), new Point3D(1.0, 2.0, 3.0), true },
                    { new Point3D(0, 0, 0), new Point3D(1, 0, 0), false },
                    { new Point3D(0, 0, 0), new Point3D(0, 1, 0), false },
                    { new Point3D(0, 0, 0), new Point3D(0, 0, 1), false },
                    { new Point3D(0, 0, 0), new Point3D(1, 1, 1), false },
                };
            }
        }

        [Theory]
        [MemberData(nameof(GetHashCodeTestData))]
        public void GetHashCode_ReturnsSameValueForEqualPoints(Point3D point1, Point3D point2)
        {
            int hash1 = point1.GetHashCode();
            int hash2 = point2.GetHashCode();
            Assert.Equal(hash1, hash2);
        }

        public static TheoryData<Point3D, Point3D> GetHashCodeTestData
        {
            get
            {
                return new()
                {
                    { new Point3D(1.23456789, 2.3456789, 3.456789), new Point3D(1.23456789, 2.3456789, 3.456789) },
                    { new Point3D(0, 0, 0), new Point3D(0, 0, 0) },
                    { new Point3D(1.00000000001, 2.00000000001, 3.00000000001), new Point3D(1.0, 2.0, 3.0) },
                    { new Point3D(-5.5, 10.2, -3.7), new Point3D(-5.5, 10.2, -3.7) },
                };
            }
        }

        [Theory]
        [MemberData(nameof(ToStringTestData))]
        public void ToString_ReturnsCorrectFormat(Point3D point, string expectedString)
        {
            string result = point.ToString();
            Assert.Equal(expectedString, result, ignoreCase: false, ignoreLineEndingDifferences: false, ignoreWhiteSpaceDifferences: false);
        }

        public static TheoryData<Point3D, string> ToStringTestData
        {
            get
            {
                return new()
                {
                    { new Point3D(1.5, 2.5, 3.5), "(1.5, 2.5, 3.5)" },
                    { new Point3D(0, 0, 0), "(0, 0, 0)" },
                    { new Point3D(-1.2, 3.4, -5.6), "(-1.2, 3.4, -5.6)" },
                    { new Point3D(1.23456789, 2.3456789, 3.456789), "(1.23456789, 2.3456789, 3.456789)" },
                    { new Point3D(1e6, 2e6, 3e6), "(1000000, 2000000, 3000000)" },
                };
            }
        }

        [Theory]
        [MemberData(nameof(DistanceToLargeCoordinatesTestData))]
        public void DistanceTo_WithLargeCoordinates_ReturnsCorrectValue(Point3D point1, Point3D point2, double expectedDistance)
        {
            double distance = point1.DistanceTo(point2);
            Assert.Equal(expectedDistance, distance, precision: Point3D.Precision);
        }

#pragma warning disable SA1201 // Elements should appear in the correct order
        public static TheoryData<Point3D, Point3D, double> DistanceToLargeCoordinatesTestData
#pragma warning restore SA1201 // Elements should appear in the correct order
        {
            get
            {
                return new()
                {
                    { new Point3D(1e6, 2e6, 3e6), new Point3D(4e6, 6e6, 8e6), Math.Sqrt(9e12 + 16e12 + 25e12) },
                    { new Point3D(1e9, 2e9, 3e9), new Point3D(4e9, 6e9, 8e9), Math.Sqrt(9e18 + 16e18 + 25e18) },
                    { new Point3D(-1e6, -2e6, -3e6), new Point3D(-4e6, -6e6, -8e6), Math.Sqrt(9e12 + 16e12 + 25e12) },
                    { new Point3D(1e12, 2e12, 3e12), new Point3D(4e12, 6e12, 8e12), Math.Sqrt(9e24 + 16e24 + 25e24) },
                };
            }
        }
    }
}