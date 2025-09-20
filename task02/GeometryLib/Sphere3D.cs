using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib
{
    public class Sphere3D
    {
        private double _radius;

        public Point3D Center { get; }

        public double Radius
        {
            get => _radius;
            private set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Радиус должен быть положительным числом", nameof(value));
                }

                _radius = value;
            }
        }

        public double Diameter => 2 * Radius;

        public double Area => 4 * Math.PI * Radius * Radius;

        public double Volume => (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);

        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Ожидание>")]
        public Sphere3D(Point3D center, double radius)
        {
            Center = center;
            Radius = radius;
        }

        public double DistanceTo(Point3D p)
        {
            double distanceToCenter = Center.DistanceTo(p);
            return Math.Max(0, distanceToCenter - Radius);
        }

        public double DistanceTo(Sphere3D other)
        {
            double centerDistance = Center.DistanceTo(other.Center);
            return Math.Max(0, centerDistance - Radius - other.Radius);
        }

        public bool Contains(Point3D p)
        {
            return Center.DistanceTo(p) <= Radius;
        }

        public bool IntersectsWith(Sphere3D other)
        {
            double centerDistance = Center.DistanceTo(other.Center);
            return centerDistance <= Radius + other.Radius;
        }

        public bool Contains(Sphere3D other)
        {
            double centerDistance = Center.DistanceTo(other.Center);
            return centerDistance + other.Radius <= Radius;
        }

        public override bool Equals(object? obj)
        {
            return obj is Sphere3D other &&
                   Center.Equals(other.Center) &&
                   Math.Abs(Radius - other.Radius) < Point3D.Tolerance;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Center, Math.Round(Radius, Point3D.Precision));
        }

        public override string ToString()
        {
            return FormattableString.Invariant($"Sphere3D(Center: {Center}, Radius: {Radius})");
        }
    }
}