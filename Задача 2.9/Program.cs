//а
Console.Write("Введите число x: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число y: ");
double y = Convert.ToDouble(Console.ReadLine());
double a;
a = 2 * Math.Pow(x, 3) - 3.44 * x * y + 2.3 * Math.Pow(x, 2) - 7.1 * y + 2;
Console.WriteLine($"При значениях x = {x} и y = {y} функция будет равна {a}");

//б
Console.Write("Введите число a: ");
double s = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число b: ");
double o = Convert.ToDouble(Console.ReadLine());
double b;
b = 3.14 * (Math.Pow(s, 3) + Math.Pow(o, 3)) + 2.75 * Math.Pow(o, 2) - 12.7 * a - 4.1;
Console.WriteLine($"При значениях a = {s} и b = {o} функция будет равна {b}");