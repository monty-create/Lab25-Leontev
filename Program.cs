Console.Write("Введите целое число: ");
string vvod1 = Console.ReadLine() ?? "";

try
{
    int chislo1 = int.Parse(vvod1);

    Console.WriteLine("Вы ввели число " + chislo1);
    Console.WriteLine("Квадрат числа: " + chislo1 * chislo1);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: нужно ввести целое число.");
}


Console.WriteLine();
try
{
    Console.Write("Введите первое число: ");
    int a2 = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Введите второе число: ");
    int b2 = int.Parse(Console.ReadLine() ?? "");

    int result2 = a2 / b2;
    int ostatok2 = a2 % b2;

    Console.WriteLine("Результат: " + result2);
    Console.WriteLine("Остаток от деления: " + ostatok2);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введено не целое число.");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число выходит за диапазон типа int.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Ошибка: делить на ноль нельзя.");
}
finally
{
    Console.WriteLine("Выполнение операции завершено.");
}


Console.WriteLine();
int[] massiv4 = { 10, 20, 30, 40, 50 };

try
{
    Console.Write("Введите индекс от 0 до 4: ");
    int index4 = int.Parse(Console.ReadLine() ?? "");

    Console.WriteLine("Элемент: " + massiv4[index4]);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: нужно ввести целое число.");
}
catch (OverflowException)
{
    Console.WriteLine("Ошибка: число выходит за диапазон int.");
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Ошибка: такого индекса в массиве нет.");
}


Console.WriteLine();
Console.Write("Введите целое число: ");
string vvod6 = Console.ReadLine() ?? "";

bool udalos = int.TryParse(vvod6, out int chislo6);

if (udalos)
{
    Console.WriteLine("Число: " + chislo6);
    Console.WriteLine("Квадрат: " + chislo6 * chislo6);
}
else
{
    Console.WriteLine("Введено не число.");
}


Console.WriteLine();
// задание А
try
{
    Console.Write("Введите первое число: ");
    int aA = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Введите второе число: ");
    int bA = int.Parse(Console.ReadLine() ?? "");

    int resultA = aA / bA;

    Console.WriteLine("Результат деления: " + resultA);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: введено не целое число.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Ошибка: делить на ноль нельзя.");
}


Console.WriteLine();
// задание Б
int[] massivB = { 12, 25, 7, 40, 18 };

try
{
    Console.Write("Введите индекс элемента: ");
    int indexB = int.Parse(Console.ReadLine() ?? "");

    Console.WriteLine("Элемент: " + massivB[indexB]);
}
catch (FormatException)
{
    Console.WriteLine("Ошибка: нужно ввести целое число.");
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Ошибка: такого индекса в массиве нет.");
}


Console.WriteLine();
// вариант 1
try
{
    Console.Write("Введите целое число: ");
    int chisloV1 = int.Parse(Console.ReadLine() ?? "");

    Console.WriteLine("Удвоенное значение: " + chisloV1 * 2);
}
catch (FormatException)
{
    Console.WriteLine("Неверный формат данных.");
}


Console.WriteLine();
// вариант 2
try
{
    Console.Write("Введите первое число: ");
    int aV2 = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Введите второе число: ");
    int bV2 = int.Parse(Console.ReadLine() ?? "");

    int resultV2 = aV2 / bV2;

    Console.WriteLine("Частное: " + resultV2);
}
catch (FormatException)
{
    Console.WriteLine("Неверный формат данных.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Делить на ноль нельзя.");
}