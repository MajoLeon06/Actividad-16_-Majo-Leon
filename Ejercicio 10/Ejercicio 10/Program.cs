Console.WriteLine("Contador de números del 1 al 50");
int i = 1;
int contador = 0;
do
{
    Console.WriteLine(i);
    contador++;
    i++;
}
while (i <= 50);
Console.WriteLine($"Hay {contador} números del 1 al 50");