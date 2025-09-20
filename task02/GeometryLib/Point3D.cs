using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib
{
#pragma warning disable SA1009
    public readonly struct Point3D(double x, double y, double z) : IEquatable<Point3D>
#pragma warning restore SA1009
    {
        public const double Tolerance = 1e-10;
        public const int Precision = 10;

        public double X { get; } = x;

        public double Y { get; } = y;

        public double Z { get; } = z;

        public double DistanceTo(Point3D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            double dz = Z - other.Z;

            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public bool Equals(Point3D other)
        {
            return Math.Abs(X - other.X) < Tolerance &&
                   Math.Abs(Y - other.Y) < Tolerance &&
                   Math.Abs(Z - other.Z) < Tolerance;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Point3D other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Math.Round(X, Precision),
                Math.Round(Y, Precision),
                Math.Round(Z, Precision));
        }

        [SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Ожидание>")]
        public static bool operator ==(Point3D left, Point3D right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Point3D left, Point3D right)
        {
            return !left.Equals(right);
        }

        public override string ToString()
        {
            return FormattableString.Invariant($"({X}, {Y}, {Z})");
        }
    }
}