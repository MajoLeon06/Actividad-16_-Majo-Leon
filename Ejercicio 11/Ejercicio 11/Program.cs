int number = 0;
int suma = 0;
int contador = 0;
do
{
    Console.WriteLine("Ingrese número:");
    number = int.Parse(Console.ReadLine());
    suma = suma + number;
    contador++;
}
while (contador < 5);
Console.WriteLine($"Suma: {suma}");