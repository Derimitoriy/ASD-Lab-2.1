using System;

namespace MathMethodsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Оберіть режим роботи програми:");
            Console.WriteLine("1 - Автоматичний (всі початкові дані вже підставлені)");
            Console.WriteLine("2 - Ручний (вводити інтервали та кроки з клавіатури згідно з методичкою)");

            string choice = Console.ReadLine();
            bool isAuto = (choice == "1");

            Console.WriteLine("\n\n=======================================================");
            Console.WriteLine("=== РІВЕНЬ 1: Чисельне інтегрування ===");
            RunLevel1(isAuto);

            Console.WriteLine("\n=======================================================");
            Console.WriteLine("=== РІВЕНЬ 2: Знаходження коренів рівняння ===");
            RunLevel2(isAuto);

            Console.WriteLine("\n=======================================================");
            Console.WriteLine("=== РІВЕНЬ 3: Розв'язання диференціального рівняння ===");
            RunLevel3(isAuto);

            Console.WriteLine("\nРоботу завершено. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
// Рівень 1
        static double IntegralFunction(double x)
        {
            return (Math.Pow(x, 2) * Math.Asin(x)) / Math.Sqrt(1 + Math.Pow(x, 2));
        }

        static void RunLevel1(bool isAuto)
        {
            Console.WriteLine("Функція: (x^2 * arcsin(x)) / sqrt(1 + x^2)");

            double a, b, h;

            if (isAuto)
            {
                a = -1.0;
                b = 1.0;
                h = 0.2;
                Console.WriteLine($"[АВТОМАТИЧНО] Інтервал: від {a} до {b}, крок: {h}");
            }
            else
            {
                a = GetDoubleInput("Введіть початок інтервалу (a): ");
                b = GetDoubleInput("Введіть кінець інтервалу (b): ");
                h = GetDoubleInput("Введіть крок (h): ");
            }

            int n = (int)Math.Ceiling((b - a) / h);

            double sumRect = 0;
            for (int i = 0; i < n; i++)
            {
                sumRect += IntegralFunction(a + i * h) * h;
            }

            double sumTrap = 0;
            for (int i = 0; i < n; i++)
            {
                double x0 = a + i * h;
                double x1 = a + (i + 1) * h;
                if (x1 > b) x1 = b;
                sumTrap += (IntegralFunction(x0) + IntegralFunction(x1)) / 2.0 * (x1 - x0);
            }

            double sumSimpson = 0;
            for (int i = 0; i < n; i++)
            {
                double x0 = a + i * h;
                double x1 = a + (i + 1) * h;
                if (x1 > b) x1 = b;
                double xMid = (x0 + x1) / 2.0;
                double step = x1 - x0;
                sumSimpson += (step / 6.0) * (IntegralFunction(x0) + 4 * IntegralFunction(xMid) + IntegralFunction(x1));
            }

            Console.WriteLine($"\nТочне аналітичне рішення: 0 (оскільки функція непарна, а межі симетричні)");
            Console.WriteLine($"Результат (Метод прямокутників): {sumRect:F6}");
            Console.WriteLine($"Результат (Метод трапецій):      {sumTrap:F6}");
            Console.WriteLine($"Результат (Метод Сімпсона):      {sumSimpson:F6}");
        }
// Рівень 2
        static double EquationFunction(double x)
        {
            return Math.Pow(x, 3) + 2 * x - 11;
        }

        static double EquationDerivative(double x)
        {
            return 3 * Math.Pow(x, 2) + 2;
        }

        static void RunLevel2(bool isAuto)
        {
            Console.WriteLine("Рівняння: x^3 + 2x - 11 = 0");

            double a, b;
            double eps = 0.0001;

            if (isAuto)
            {
                a = 1.0;
                b = 2.0;
                Console.WriteLine($"[АВТОМАТИЧНО] Інтервал пошуку кореня: від {a} до {b}, точність: {eps}");
            }
            else
            {
                a = GetDoubleInput("Введіть початок інтервалу (a): ");
                b = GetDoubleInput("Введіть кінець інтервалу (b): ");
            }

            if (EquationFunction(a) * EquationFunction(b) > 0)
            {
                Console.WriteLine("Помилка: На цьому інтервалі може не бути коренів (знаки функції на кінцях однакові).");
                return;
            }

            double left = a, right = b, rootBisect = 0;
            while ((right - left) > eps) // Половинчасте ділення
            {
                rootBisect = (left + right) / 2.0;
                if (EquationFunction(left) * EquationFunction(rootBisect) <= 0)
                    right = rootBisect;
                else
                    left = rootBisect;
            }

            double rootNewton = b;
            while (Math.Abs(EquationFunction(rootNewton)) > eps) // Метод дотичних 
            {
                rootNewton = rootNewton - EquationFunction(rootNewton) / EquationDerivative(rootNewton);
            }

            double x0 = a, x1 = b, rootChord = 0;
            while (Math.Abs(x1 - x0) > eps) // Метод хорд
            {
                rootChord = x1 - (x1 - x0) * EquationFunction(x1) / (EquationFunction(x1) - EquationFunction(x0));
                x0 = x1;
                x1 = rootChord;
            }

            Console.WriteLine($"\nКорінь (Метод ділення навпіл): x = {rootBisect:F5}");
            Console.WriteLine($"Корінь (Метод дотичних):       x = {rootNewton:F5}");
            Console.WriteLine($"Корінь (Метод хорд):           x = {rootChord:F5}");
        }
// Рівень 3
        static double DiffEquation(double x, double y)
        {
            return 4 * x - 2 * y;
        }

        static void RunLevel3(bool isAuto)
        {
            Console.WriteLine("Диференціальне рівняння: dy/dx = 4x - 2y");

            double x0, y0, xEnd, h;

            if (isAuto)
            {
                x0 = 0.0;
                y0 = 1.0;
                xEnd = 1.0;
                h = 0.1;
                Console.WriteLine($"[АВТОМАТИЧНО] Початкові умови: x0={x0}, y0={y0}. Рахуємо до x={xEnd} з кроком {h}");
            }
            else
            {
                x0 = GetDoubleInput("Введіть початкове значення x0: ");
                y0 = GetDoubleInput("Введіть початкове значення y0: ");
                xEnd = GetDoubleInput("Введіть кінцеве значення аргументу x: ");
                h = GetDoubleInput("Введіть крок h: ");
            }

            Console.WriteLine("\nРезультат (Метод Рунге-Кутти 4-го порядку):");
            Console.WriteLine("-------------------------");
            Console.WriteLine("|    x    |      y      |");
            Console.WriteLine("-------------------------");

            double x = x0;
            double y = y0;

            while (x <= xEnd + 0.000001)
            {
                Console.WriteLine($"| {x,7:F4} | {y,11:F6} |");

                double k1 = h * DiffEquation(x, y);
                double k2 = h * DiffEquation(x + h / 2.0, y + k1 / 2.0);
                double k3 = h * DiffEquation(x + h / 2.0, y + k2 / 2.0);
                double k4 = h * DiffEquation(x + h, y + k3);

                y = y + (k1 + 2 * k2 + 2 * k3 + k4) / 6.0;
                x += h;
            }
            Console.WriteLine("-------------------------");
        }

        static double GetDoubleInput(string prompt)
        {
            Console.Write(prompt);
            while (true)
            {
                if (double.TryParse(Console.ReadLine().Replace('.', ','), out double result))
                    return result;
                Console.Write("Помилка вводу. Введіть число (наприклад 0,2): ");
            }
        }
    }
}