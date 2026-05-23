namespace Task
{
    abstract class GeometricalFigure
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();
    }

    class Triangle : GeometricalFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double Height { get; set; }

        public Triangle(double a, double b, double c, double height)
        {
            A = a;
            B = b;
            C = c;
            Height = height;
        }

        public override double GetArea()
        {
            return A * Height / 2;
        }

        public override double GetPerimeter()
        {
            return A + B + C;
        }
    }

    class Square : GeometricalFigure
    {
        public double A { get; set; }

        public Square(double a)
        {
            A = a;
        }

        public override double GetArea()
        {
            return A * A;
        }

        public override double GetPerimeter()
        {
            return A * 4;
        }
    }

    class Diamond : GeometricalFigure
    {
        public double A { get; set; }
        public double D1 { get; set; }
        public double D2 { get; set; }

        public Diamond(double a, double d1, double d2)
        {
            A = a;
            D1 = d1;
            D2 = d2;
        }

        public override double GetArea()
        {
            return D1 * D2 / 2;
        }

        public override double GetPerimeter()
        {
            return A * 4;
        }
    }

    class Rectangle : GeometricalFigure
    {
        public double A { get; set; }
        public double B { get; set; }

        public Rectangle(double a, double b)
        {
            A = a;
            B = b;
        }

        public override double GetArea()
        {
            return A * B;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }

    class Parallelogram : GeometricalFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double Height { get; set; }

        public Parallelogram(double a, double b, double height)
        {
            A = a;
            B = b;
            Height = height;
        }

        public override double GetArea()
        {
            return A * Height;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
    }

    class Trapeze : GeometricalFigure
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public double D { get; set; }
        public double Height { get; set; }

        public Trapeze(double a, double b, double c,
            double d, double height)
        {
            A = a;
            B = b;
            C = c;
            D = d;
            Height = height;
        }

        public override double GetArea()
        {
            return ((A + B) / 2) * Height;
        }

        public override double GetPerimeter()
        {
            return A + B + C + D;
        }
    }

    class Circle : GeometricalFigure
    {
        public double R { get; set; }

        public Circle(double r)
        {
            R = r;
        }

        public override double GetArea()
        {
            return Math.PI * R * R;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * R;
        }
    }

    class Elipse : GeometricalFigure
    {
        public double R1 { get; set; }
        public double R2 { get; set; }

        public Elipse(double r1, double r2)
        {
            R1 = r1;
            R2 = r2;
        }

        public override double GetArea()
        {
            return Math.PI * R1 * R2;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Math.Sqrt((R1 * R1 + R2 * R2) / 2);
        }
    }

    class CompositeFigure : GeometricalFigure
    {
        private GeometricalFigure[] figures;

        public CompositeFigure(
            params GeometricalFigure[] figures)
        {
            this.figures = figures;
        }

        public override double GetArea()
        {
            double sum = 0;

            foreach (var item in figures)
            {
                sum += item.GetArea();
            }

            return sum;
        }

        public override double GetPerimeter()
        {
            double sum = 0;

            foreach (var item in figures)
            {
                sum += item.GetPerimeter();
            }

            return sum;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Square square = new Square(5);

            Triangle triangle = new Triangle(5, 6, 7, 4);

            Circle circle = new Circle(3);

            CompositeFigure figure = new CompositeFigure(square, triangle, circle);

            Console.WriteLine($"Square area = {square.GetArea()}");

            Console.WriteLine($"Triangle perimeter = {triangle.GetPerimeter()}");

            Console.WriteLine();

            Console.WriteLine($"Total area = {Math.Round(figure.GetArea()), 2}");

            Console.WriteLine($"Total perimeter = {Math.Round(figure.GetPerimeter()), 2}");
        }
    }
}