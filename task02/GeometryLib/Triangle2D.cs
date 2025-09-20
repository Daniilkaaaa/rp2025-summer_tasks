using System;

namespace GeometryLib
{
    public class Triangle2D
    {
        public Point2D A { get; }

        public Point2D B { get; }

        public Point2D C { get; }

        public Triangle2D(Point2D a, Point2D b, Point2D c)
        {
            if (ArePointsCollinear(a, b, c))
            {
                throw new ArgumentException("Points must not be collinear (they lie on the same straight line)");
            }

            A = a;
            B = b;
            C = c;
        }

        public double SideAB => A.DistanceTo(B);

        public double SideBC => B.DistanceTo(C);

        public double SideCA => C.DistanceTo(A);

        public double Perimeter => SideAB + SideBC + SideCA;

        public double Area
        {
            get
            {
                double s = Perimeter / 2;
                return Math.Sqrt(s * (s - SideAB) * (s - SideBC) * (s - SideCA));
            }
        }

        public Point2D Centroid => new Point2D(
            (A.X + B.X + C.X) / 3,
            (A.Y + B.Y + C.Y) / 3);

        public bool IsRightAngled
        {
            get
            {
                double abSq = SideAB * SideAB;
                double bcSq = SideBC * SideBC;
                double caSq = SideCA * SideCA;

                return Math.Abs(abSq + bcSq - caSq) < 1e-10 ||
                       Math.Abs(abSq + caSq - bcSq) < 1e-10 ||
                       Math.Abs(bcSq + caSq - abSq) < 1e-10;
            }
        }

        public bool Contains(Point2D p)
        {
            double d = (B.Y - C.Y) * (A.X - C.X) + (C.X - B.X) * (A.Y - C.Y);
            double wa = ((B.Y - C.Y) * (p.X - C.X) + (C.X - B.X) * (p.Y - C.Y)) / d;
            double wb = ((C.Y - A.Y) * (p.X - C.X) + (A.X - C.X) * (p.Y - C.Y)) / d;
            double wc = 1 - wa - wb;

            return wa >= 0 && wa <= 1 &&
                   wb >= 0 && wb <= 1 &&
                   wc >= 0 && wc <= 1;
        }

        private static bool ArePointsCollinear(Point2D a, Point2D b, Point2D c)
        {
            return Math.Abs((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X)) < 1e-10;
        }
    }
}