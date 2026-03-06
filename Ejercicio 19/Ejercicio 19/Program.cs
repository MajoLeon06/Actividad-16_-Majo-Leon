Console.WriteLine("Ingrese un número:");
int number = int.Parse(Console.ReadLine());
int i = 1;
Console.WriteLine("TABLA DEL "+number);
do
{
    Console.WriteLine($"{i}x{number}={i * number}");
    i++;
}
while (i <= 10);