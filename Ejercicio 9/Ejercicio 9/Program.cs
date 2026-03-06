Console.WriteLine("Pares o impares");
int i = 1;
do
{
    Console.Write(i);
    if (i % 2 == 0)
    {
        Console.WriteLine(" Par");
    }
    else
    {
        Console.WriteLine(" Impar");
    }
    i++;
}
while (i <= 20);