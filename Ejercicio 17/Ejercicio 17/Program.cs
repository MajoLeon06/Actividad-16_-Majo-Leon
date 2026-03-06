int number = 0;
int contador = 0;
do
{
    Console.WriteLine("Ingrese un númer (0 para salir):");
    number = int.Parse(Console.ReadLine());
    if (number % 2 == 0 && number!=0)
    {
        contador++;
    }
}
while (number != 0);
Console.WriteLine($"Hay {contador} pares");