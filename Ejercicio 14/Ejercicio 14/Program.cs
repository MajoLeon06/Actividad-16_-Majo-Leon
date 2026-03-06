int number = 0;
int mayor = 0;
do
{
    Console.WriteLine("Ingrese número (0 para terminar):");
    number = int.Parse(Console.ReadLine());
    if (number > mayor)
    { mayor = number; }
}
while (number != 0);
Console.WriteLine($"Número mayor: {mayor}");