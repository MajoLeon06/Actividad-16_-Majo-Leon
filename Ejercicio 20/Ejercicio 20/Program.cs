double suma = 0;
int contador = 0;
double number = 0;
do
{
    Console.WriteLine("Ingrese un número:");
    number = double.Parse(Console.ReadLine());
    suma = suma + number;
    if (number != 0)
    {
        contador++;
    }
}
while (number != 0);
Console.WriteLine("Suma: "+suma);
Console.WriteLine($"Ingresó {contador} números (sin contar el 0)");
Console.WriteLine($"Promedio: {suma/contador}");