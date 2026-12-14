Leason2.HMath _clsmath = new Leason2.HMath();

var count = int.Parse(Console.ReadLine());
var array = new int[count];
for (int i = 0; i < count; i++)
    array [i] = int.Parse(Console.ReadLine());
foreach (var elm in array)
    Console.WriteLine(elm);


Console.WriteLine("Факториал");
Console.WriteLine(_clsmath.factorial(5));
Console.WriteLine("Мин число");
Console.WriteLine(_clsmath.Min(array));
Console.WriteLine("Макс число");
Console.WriteLine(_clsmath.Max(array));
Console.WriteLine("Сумма");
Console.WriteLine(_clsmath.Sum(array));