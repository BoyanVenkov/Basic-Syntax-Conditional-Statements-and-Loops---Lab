int hours = int.Parse(Console.ReadLine());
int minutes = int.Parse(Console.ReadLine());

int totalMinutes = hours * 60 + minutes + 30;

int newHour = 0;
int newMinutes = 0;

newHour = totalMinutes / 60;
newMinutes = totalMinutes % 60;
if (newHour == 24)
{
    newHour = 00;
}

Console.WriteLine($"{newHour}:{newMinutes:d2}");


