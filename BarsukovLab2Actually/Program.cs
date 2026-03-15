namespace BarsukovLab2Actually
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            Console.WriteLine(rnd.Next());
            Console.WriteLine(rnd.Next(5));
            Console.WriteLine(rnd.Next(-5, 5));

            Console.Write("Введите минимальное число диапазона: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("Введите максимальное число диапазона: ");
            int max = int.Parse(Console.ReadLine());
            int randomInRange = rnd.Next(min, max + 1);
            Console.WriteLine($"Случайное число из диапазона [{min}, {max}]: {randomInRange}");

            float a1 = 3.2f;
            decimal b1 = 2.6m;
            double c1 = 4.5;
            c1 = a1 + (double)b1 + c1;
            Console.WriteLine($"Результат сложения float, decimal и double: {c1}");

            int a2 = 3;
            double b2 = 2.6;
            double sum2 = a2 + b2;
            Console.WriteLine($"Сумма int и double: {sum2}");

            Console.Write("Введите целое число для возведения в квадрат: ");
            int a3 = int.Parse(Console.ReadLine());
            int square = a3 * a3;
            Console.WriteLine($"Квадрат числа {a3} = {square}");

            double numForRound = 123.456789;
            double rounded = Math.Round(numForRound, 2);
            Console.WriteLine($"Число {numForRound} с точностью до сотых: {rounded}");

            double eNumber = Math.E;
            double eRounded = Math.Round(eNumber, 1);
            Console.WriteLine($"Число e с точностью до десятых: {eRounded}");

            Console.Write("Введите число: ");
            int userNum = int.Parse(Console.ReadLine());
            Console.WriteLine($"Вы ввели число {userNum}");

            Console.Write("Введите еще одно число: ");
            int anotherNum = int.Parse(Console.ReadLine());
            Console.WriteLine($"{anotherNum} --- вот какое число Вы ввели");

            Console.WriteLine("1 13 49");

            Console.WriteLine("7  15  100");

            float z;
            int a4 = 1, b4 = 2, c4 = 3;
            const int m = 3;
            z = (float)(a4 + b4 + c4) / m;
            Console.WriteLine($"Результат (a+b+c)/m = {z}");

            Console.Write("Введите первое целое число: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Введите второе целое число: ");
            int num2 = int.Parse(Console.ReadLine());
            double arithMean = (num1 + num2) / 2.0;
            double geomMean = Math.Sqrt(num1 * num2);
            Console.WriteLine($"Среднее арифметическое: {arithMean}");
            Console.WriteLine($"Среднее геометрическое: {geomMean}");

            Console.Write("Введите массу тела (кг): ");
            double mass = double.Parse(Console.ReadLine());
            Console.Write("Введите объем тела (м³): ");
            double volume = double.Parse(Console.ReadLine());
            double density = mass / volume;
            Console.WriteLine($"Плотность материала: {density} кг/м³");

            Console.Write("Введите a (a ≠ 0): ");
            double a5 = double.Parse(Console.ReadLine());
            Console.Write("Введите b: ");
            double b5 = double.Parse(Console.ReadLine());
            if (a5 != 0)
            {
                double x = -b5 / a5;
                Console.WriteLine($"Решение уравнения {a5}x + {b5} = 0: x = {x}");
            }

            Console.Write("Введите a: ");
            double a6 = double.Parse(Console.ReadLine());
            Console.Write("Введите b: ");
            double b6 = double.Parse(Console.ReadLine());
            Console.Write("Введите e: ");
            double e6 = double.Parse(Console.ReadLine());
            double x6 = (e6 + b6) / a6;
            Console.WriteLine($"Решение уравнения {a6}x^2 - {b6}x + ? = {e6}: x = {x6}");

            Console.Write("Введите первый катет: ");
            double cathetus1 = double.Parse(Console.ReadLine());
            Console.Write("Введите второй катет: ");
            double cathetus2 = double.Parse(Console.ReadLine());
            double hypotenuse = Math.Sqrt(cathetus1 * cathetus1 + cathetus2 * cathetus2);
            Console.WriteLine($"Гипотенуза: {hypotenuse}");

            Console.Write("Введите внешний радиус R: ");
            double R = double.Parse(Console.ReadLine());
            Console.Write("Введите внутренний радиус r: ");
            double r = double.Parse(Console.ReadLine());
            double ringArea = Math.PI * (R * R - r * r);
            Console.WriteLine($"Площадь кольца: {ringArea}");

            double perimeter = cathetus1 + cathetus2 + hypotenuse;
            Console.WriteLine($"Периметр прямоугольного треугольника: {perimeter}");

            Console.Write("Введите первое число: ");
            double numForAbs1 = double.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            double numForAbs2 = double.Parse(Console.ReadLine());
            double abs1 = Math.Abs(numForAbs1);
            double abs2 = Math.Abs(numForAbs2);
            double arithMeanAbs = (abs1 + abs2) / 2;
            double geomMeanAbs = Math.Sqrt(abs1 * abs2);
            Console.WriteLine($"Среднее арифметическое модулей: {arithMeanAbs}");
            Console.WriteLine($"Среднее геометрическое модулей: {geomMeanAbs}");

            Console.Write("Введите число a: ");
            int a7 = int.Parse(Console.ReadLine());
            int a4_1 = a7;
            a4_1 = a4_1 * a4_1;
            a4_1 = a4_1 * a4_1;
            Console.WriteLine($"a^4 = {a4_1}");

            int a6_1 = a7;
            a6_1 = a6_1 * a6_1;
            a6_1 = a6_1 * a6_1;
            a6_1 = a6_1 * a6_1 / a7;
            Console.WriteLine($"a^6 = {a6_1}");

            int a7_1 = a7;
            a7_1 = a7_1 * a7_1;
            a7_1 = a7_1 * a7_1;
            a7_1 = a7_1 * a7_1;
            a7_1 = a7_1 / a7;
            Console.WriteLine($"a^7 = {a7_1}");

            int a8_1 = a7;
            a8_1 = a8_1 * a8_1;
            a8_1 = a8_1 * a8_1;
            a8_1 = a8_1 * a8_1;
            Console.WriteLine($"a^8 = {a8_1}");

            int a9_1 = a7;
            a9_1 = a9_1 * a9_1;
            a9_1 = a9_1 * a9_1;
            a9_1 = a9_1 * a9_1;
            a9_1 = a9_1 * a9_1 / a7;
            Console.WriteLine($"a^9 = {a9_1}");

            int a10_1 = a7;
            a10_1 = a10_1 * a10_1;
            a10_1 = a10_1 * a10_1;
            a10_1 = a10_1 * a10_1;
            a10_1 = a10_1 * a10_1 / (a7 * a7);
            Console.WriteLine($"a^10 = {a10_1}");

            Console.Write("Введите четырехзначное число: ");
            int fourDigitNum = int.Parse(Console.ReadLine());
            int digit1 = fourDigitNum / 1000;
            int digit2 = (fourDigitNum / 100) % 10;
            int digit3 = (fourDigitNum / 10) % 10;
            int digit4 = fourDigitNum % 10;
            int sumDigits = digit1 + digit2 + digit3 + digit4;
            int productDigits = digit1 * digit2 * digit3 * digit4;
            Console.WriteLine($"Сумма цифр: {sumDigits}");
            Console.WriteLine($"Произведение цифр: {productDigits}");

            int a8 = 2, b8 = 2, c8 = 2;
            double z8 = a8 * b8 + c8++ / (double)b8 - a8 * b8 * --c8;
            Console.WriteLine($"Исходное выражение = {z8}");

            a8 = 2; b8 = 2; c8 = 2;
            double z8a = (a8 * b8 + c8++) / (double)b8 - a8 * b8 * --c8;
            Console.WriteLine($"а) Результат с измененными скобками = {z8a}");

            a8 = 2; b8 = 2; c8 = 2;
            double z8b = a8 * (b8 + c8++) / (double)b8 - a8 * b8 * --c8;
            Console.WriteLine($"б) Результат с измененными скобками = {z8b}");

            a8 = 2; b8 = 2; c8 = 2;
            double z8c = a8 * b8 + (c8++ / (double)b8 - a8 * b8 * --c8);
            Console.WriteLine($"в) Результат с измененными скобками = {z8c}");

            a8 = 2; b8 = 2; c8 = 2;
            double z8d = a8 * b8 + c8++ / (double)(b8 - a8) * b8 * --c8;
            Console.WriteLine($"г) Результат с измененными скобками = {z8d}");

            a8 = 2; b8 = 2; c8 = 2;
            double z8e = a8 * (b8 + c8++ / (double)b8 - a8) * b8 * --c8;
            Console.WriteLine($"д) Результат с измененными скобками = {z8e}");
        }
    }
}
