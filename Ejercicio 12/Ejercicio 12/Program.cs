int number = 0;
int suma = 0;
do
{
    Console.WriteLine("Ingrese un número:");
    number = int.Parse(Console.ReadLine());
    suma = suma + number;
}
while (number != 0);
Console.WriteLine($"Suma: {suma}");