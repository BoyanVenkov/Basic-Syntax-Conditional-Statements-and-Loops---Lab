int input = int.Parse(Console.ReadLine());

int num = 1;

for (int i = num; i < 11; i++)
{
    Console.WriteLine($"{input} X {num} = {input * num}");
    num++;
}