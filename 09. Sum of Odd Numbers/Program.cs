int numbers = int.Parse(Console.ReadLine());
int oddCount = 0;
int i = 1;
int sum = 0;
while (oddCount != numbers)
{
        if (i % 2 != 0)
        {
            Console.WriteLine(i);
            oddCount++;
        sum += i;
        }
    if (oddCount == numbers)
    {
        Console.WriteLine($"Sum: {sum}");
        return;
    }
    i++;
}