using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib.Tests
{
    public class Sphere3DTests
    {
        public static TheoryData<Point3D, double> ConstructorTestData => new()
        {
            { new Point3D(0, 0, 0), 1.0 },
            { new Point3D(1, 2, 3), 5.0 },
            { new Point3D(-1, -2, -3), 2.5 },
            { new Point3D(10, 20, 30), 0.1 },
        };

        public static TheoryData<double> InvalidRadiusTestData => new()
        {
            { 0.0 },
            { -1.0 },
            { -5.5 },
            { -0.0001 },
        };

        public static TheoryData<Sphere3D, Point3D, double> DistanceToPointTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(0, 0, 0), 0 },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(2, 0, 0), 1 },
            { new Sphere3D(new Point3D(0, 0, 0), 2), new Point3D(5, 0, 0), 3 },
            { new Sphere3D(new Point3D(1, 2, 3), 3), new Point3D(1, 2, 3), 0 },
            { new Sphere3D(new Point3D(1, 2, 3), 3), new Point3D(7, 2, 3), 3 },
        };

        public static TheoryData<Sphere3D, Sphere3D, double> DistanceToSphereTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(3, 0, 0), 1), 1 },
            { new Sphere3D(new Point3D(0, 0, 0), 2), new Sphere3D(new Point3D(5, 0, 0), 2), 1 },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(0, 0, 0), 1), 0 },
            { new Sphere3D(new Point3D(1, 1, 1), 2), new Sphere3D(new Point3D(4, 4, 4), 2), Math.Sqrt(27) - 4 },
        };

        public static TheoryData<Sphere3D, Point3D, bool> ContainsPointTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(0, 0, 0), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(0.5, 0, 0), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(1, 0, 0), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Point3D(1.1, 0, 0), false },
            { new Sphere3D(new Point3D(1, 2, 3), 2), new Point3D(1, 2, 3), true },
            { new Sphere3D(new Point3D(1, 2, 3), 2), new Point3D(3, 2, 3), true },
            { new Sphere3D(new Point3D(1, 2, 3), 2), new Point3D(3.1, 2, 3), false },
        };

        public static TheoryData<Sphere3D, Sphere3D, bool> IntersectsWithTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(2, 0, 0), 1), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(2.1, 0, 0), 1), false },
            { new Sphere3D(new Point3D(0, 0, 0), 2), new Sphere3D(new Point3D(3, 0, 0), 2), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(0, 0, 0), 1), true },
            { new Sphere3D(new Point3D(1, 1, 1), 1), new Sphere3D(new Point3D(1, 1, 4), 2), true },
        };

        public static TheoryData<Sphere3D, Sphere3D, bool> ContainsSphereTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 3), new Sphere3D(new Point3D(0, 0, 0), 1), true },
            { new Sphere3D(new Point3D(0, 0, 0), 3), new Sphere3D(new Point3D(1, 0, 0), 1), true },
            { new Sphere3D(new Point3D(0, 0, 0), 3), new Sphere3D(new Point3D(2, 0, 0), 1), true },
            { new Sphere3D(new Point3D(0, 0, 0), 3), new Sphere3D(new Point3D(2.1, 0, 0), 1), false },
            { new Sphere3D(new Point3D(0, 0, 0), 2), new Sphere3D(new Point3D(0, 0, 0), 2), true },
            { new Sphere3D(new Point3D(1, 1, 1), 5), new Sphere3D(new Point3D(2, 2, 2), 2), true },
        };

        public static TheoryData<Sphere3D, Sphere3D, bool> EqualsTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(0, 0, 0), 1), true },
            { new Sphere3D(new Point3D(1, 2, 3), 5), new Sphere3D(new Point3D(1, 2, 3), 5), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1.00000000001), new Sphere3D(new Point3D(0, 0, 0), 1.0), true },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(1, 0, 0), 1), false },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(0, 0, 0), 2), false },
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(1, 1, 1), 1), false },
        };

        public static TheoryData<Sphere3D, Sphere3D> GetHashCodeTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), new Sphere3D(new Point3D(0, 0, 0), 1) },
            { new Sphere3D(new Point3D(1, 2, 3), 5), new Sphere3D(new Point3D(1, 2, 3), 5) },
            { new Sphere3D(new Point3D(0, 0, 0), 1.00000000001), new Sphere3D(new Point3D(0, 0, 0), 1.0) },
        };

        public static TheoryData<Sphere3D, string> ToStringTestData => new()
        {
            { new Sphere3D(new Point3D(0, 0, 0), 1), "Sphere3D(Center: (0, 0, 0), Radius: 1)" },
            { new Sphere3D(new Point3D(1.5, 2.5, 3.5), 4.5), "Sphere3D(Center: (1.5, 2.5, 3.5), Radius: 4.5)" },
            { new Sphere3D(new Point3D(-1, -2, -3), 10), "Sphere3D(Center: (-1, -2, -3), Radius: 10)" },
        };

        [Theory]
        [MemberData(nameof(ConstructorTestData))]
        public void Constructor_ValidParameters_CreatesSphere(Point3D center, double radius)
        {
            Sphere3D sphere = new Sphere3D(center, radius);

            Assert.Equal(center, sphere.Center);
            Assert.Equal(radius, sphere.Radius);
            Assert.Equal(2 * radius, sphere.Diameter);
            Assert.Equal(4 * Math.PI * radius * radius, sphere.Area);
            Assert.Equal((4.0 / 3.0) * Math.PI * Math.Pow(radius, 3), sphere.Volume);
        }

        [Theory]
        [MemberData(nameof(InvalidRadiusTestData))]
        public void Constructor_InvalidRadius_ThrowsArgumentException(double radius)
        {
            Point3D center = new Point3D(0, 0, 0);
            Assert.Throws<ArgumentException>(() => new Sphere3D(center, radius));
        }

        [Theory]
        [MemberData(nameof(DistanceToPointTestData))]
        public void DistanceTo_Point_ReturnsCorrectDistance(Sphere3D sphere, Point3D point, double expectedDistance)
        {
            double distance = sphere.DistanceTo(point);
            Assert.Equal(expectedDistance, distance, Point3D.Precision);
        }

        [Theory]
        [MemberData(nameof(DistanceToSphereTestData))]
        public void DistanceTo_Sphere_ReturnsCorrectDistance(Sphere3D sphere1, Sphere3D sphere2, double expectedDistance)
        {
            double distance = sphere1.DistanceTo(sphere2);
            Assert.Equal(expectedDistance, distance, Point3D.Precision);
        }

        [Theory]
        [MemberData(nameof(ContainsPointTestData))]
        public void Contains_Point_ReturnsCorrectResult(Sphere3D sphere, Point3D point, bool expected)
        {
            bool contains = sphere.Contains(point);
            Assert.Equal(expected, contains);
        }

        [Theory]
        [MemberData(nameof(IntersectsWithTestData))]
        public void IntersectsWith_Sphere_ReturnsCorrectResult(Sphere3D sphere1, Sphere3D sphere2, bool expected)
        {
            bool intersects = sphere1.IntersectsWith(sphere2);
            Assert.Equal(expected, intersects);
        }

        [Theory]
        [MemberData(nameof(ContainsSphereTestData))]
        public void Contains_Sphere_ReturnsCorrectResult(Sphere3D sphere1, Sphere3D sphere2, bool expected)
        {
            bool contains = sphere1.Contains(sphere2);
            Assert.Equal(expected, contains);
        }

        [Theory]
        [MemberData(nameof(EqualsTestData))]
        public void Equals_ReturnsCorrectResult(Sphere3D sphere1, Sphere3D sphere2, bool expected)
        {
            Assert.Equal(expected, sphere1.Equals(sphere2));
            Assert.Equal(expected, sphere2.Equals(sphere1));
            Assert.Equal(expected, sphere1.Equals((object)sphere2));
            Assert.Equal(expected, sphere2.Equals((object)sphere1));
        }

        [Theory]
        [MemberData(nameof(GetHashCodeTestData))]
        public void GetHashCode_ReturnsSameValueForEqualSpheres(Sphere3D sphere1, Sphere3D sphere2)
        {
            int hash1 = sphere1.GetHashCode();
            int hash2 = sphere2.GetHashCode();
            Assert.Equal(hash1, hash2);
        }

        [Theory]
        [MemberData(nameof(ToStringTestData))]
        public void ToString_ReturnsCorrectFormat(Sphere3D sphere, string expected)
        {
            string result = sphere.ToString();
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Properties_CalculateCorrectValues()
        {
            Sphere3D sphere = new Sphere3D(new Point3D(1, 2, 3), 5);

            Assert.Equal(10, sphere.Diameter);
            Assert.Equal(4 * Math.PI * 25, sphere.Area);
            Assert.Equal((4.0 / 3.0) * Math.PI * 125, sphere.Volume);
        }
    }
}