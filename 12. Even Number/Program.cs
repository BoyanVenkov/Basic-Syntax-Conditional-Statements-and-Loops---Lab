int num = int.Parse(Console.ReadLine());

while (true)
{
    if (Math.Abs(num) % 2 == 0)
    {
        Console.WriteLine($"The number is: {Math.Abs(num)}");
        return;
    }
    else
    {
        Console.WriteLine("Please write an even number.");
    }
    num = int.Parse(Console.ReadLine());
}