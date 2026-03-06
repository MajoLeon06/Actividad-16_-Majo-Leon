Console.WriteLine("Suma de 1 a 10");
int i = 1;
int suma = 0;
do
{
    Console.WriteLine(i);
    suma = suma + i;
    i++;
}
while (i <= 10);
Console.WriteLine("Suma: "+suma);