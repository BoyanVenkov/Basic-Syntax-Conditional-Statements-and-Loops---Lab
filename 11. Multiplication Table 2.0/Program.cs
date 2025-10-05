int num = int.Parse(Console.ReadLine());

int multiplier = int.Parse(Console.ReadLine());

if (multiplier > 10)
{
    Console.WriteLine($"{num} X {multiplier} = {num * multiplier}");
    return;
}
for (int i = multiplier; i <= 10; i++)
{ 
Console.WriteLine($"{num} X {i} = {num * i}");

}