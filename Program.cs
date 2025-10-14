using System;

namespace LabWork
{
    /*
     * Лабораторна робота:
     * Тема: Абстрактні класи, наслідування, поліморфізм
     * Завдання: створити абстрактний клас Solid (тіло), 
     * реалізувати похідні класи Sphere та Ellipsoid,
     * продемонструвати поліморфізм при виклику методів.
     */

    // ===== Абстрактний базовий клас =====
    abstract class Solid
    {
        // Координати центру
        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        protected Solid(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // Абстрактний метод для обчислення об’єму
        public abstract double Volume();

        // Віртуальний метод для виведення параметрів
        public virtual void PrintCoefficients()
        {
            Console.WriteLine($"Центр фігури: ({X}, {Y}, {Z})");
        }
    }

    // ===== Клас "Сфера" =====
    class Sphere : Solid
    {
        public double Radius { get; }

        public Sphere(double x, double y, double z, double radius) : base(x, y, z)
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радіус має бути додатним числом!");
            Radius = radius;
        }

        public override double Volume()
        {
            // Формула об’єму сфери: 4/3 * π * r³
            return (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
        }

        public override void PrintCoefficients()
        {
            Console.WriteLine("Сфера:");
            base.PrintCoefficients();
            Console.WriteLine($"Радіус: {Radius}");
        }
    }

    // ===== Клас "Еліпсоїд" =====
    class Ellipsoid : Solid
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Ellipsoid(double x, double y, double z, double a, double b, double c) : base(x, y, z)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                throw new ArgumentOutOfRangeException("Півосі еліпсоїда мають бути додатними!");
            A = a; B = b; C = c;
        }

        public override double Volume()
        {
            // Формула об’єму еліпсоїда: 4/3 * π * a * b * c
            return (4.0 / 3.0) * Math.PI * A * B * C;
        }

        public override void PrintCoefficients()
        {
            Console.WriteLine("Еліпсоїд:");
            base.PrintCoefficients();
            Console.WriteLine($"Півосі: a={A}, b={B}, c={C}");
        }
    }

    // ===== Головний клас програми =====
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // для українських символів

            // Масив фігур типу Solid (демонстрація поліморфізму)
            Solid[] solids = new Solid[]
            {
                new Sphere(0, 0, 0, 2.5),
                new Ellipsoid(1, 1, 1, 2.0, 3.0, 4.0)
            };

            // Перебір масиву і виклик методів
            foreach (Solid s in solids)
            {
                s.PrintCoefficients();                 // поліморфний виклик
                Console.WriteLine($"Об'єм = {s.Volume():F4}\n");
            }

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}

