int number = 0;
do
{
    Console.WriteLine("Ingrese un número positivo:");
    number = int.Parse(Console.ReadLine());
}
while (number < 0);
Console.WriteLine("Número válido");