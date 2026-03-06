int number = 0;
int contador = 0;
int suma = 0;
do
{
    Console.WriteLine("Ingrese número:");
    number=int.Parse(Console.ReadLine());
    suma = suma + number;
    contador++;
}
while (number != 0);
Console.WriteLine($"El usuario ingresó {contador} números (contando el 0)\n La suma es: {suma}");