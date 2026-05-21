using System;

namespace AbstractClassMazhlisov
{
    public abstract class Shape
    {
        public abstract double Area();
        public abstract double Perimeter();
    }

    public class Circle : Shape
    {
        public double Radius { get; }

        public Circle(double radius)
        {
            if (radius <= 0)
                throw new ArgumentException("Радиус должен быть больше нуля.");

            Radius = radius;
        }

        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override double Perimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    public class Rectangle : Shape
    {
        public double SideA { get; }
        public double SideB { get; }

        public Rectangle(double sideA, double sideB)
        {
            if (sideA <= 0 || sideB <= 0)
                throw new ArgumentException("Стороны прямоугольника должны быть больше нуля.");

            SideA = sideA;
            SideB = sideB;
        }

        public override double Area()
        {
            return SideA * SideB;
        }

        public override double Perimeter()
        {
            return 2 * (SideA + SideB);
        }
    }

    public class Triangle : Shape
    {
        public double SideA { get; }
        public double SideB { get; }
        public double SideC { get; }

        public Triangle(double sideA, double sideB, double sideC)
        {
            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
                throw new ArgumentException("Стороны треугольника должны быть больше нуля.");

            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
                throw new ArgumentException("Треугольник с такими сторонами не существует.");

            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double Area()
        {
            double p = Perimeter() / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }

        public override double Perimeter()
        {
            return SideA + SideB + SideC;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Shape circle = new Circle(5);
                Shape rectangle = new Rectangle(4, 6);
                Shape triangle = new Triangle(3, 4, 5);

                PrintShapeInfo(circle);
                PrintShapeInfo(rectangle);
                PrintShapeInfo(triangle);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка инициализации: {ex.Message}");
            }
        }

        public static void PrintShapeInfo(Shape shape)
        {
            string typeName = shape.GetType().Name;
            double area = shape.Area();
            double perimeter = shape.Perimeter();

            Console.WriteLine($"Фигура {typeName} имеет площадь {area:F2} и периметр {perimeter:F2}");
        }
    }
}
