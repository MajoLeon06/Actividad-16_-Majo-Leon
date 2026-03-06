int option = 0;
do
{
    Console.WriteLine("MENÚ\n1:Mostrar saludo\n2:Mostrar número aleatorio\n0:Salir");
    Console.WriteLine("Ingresar opción:");
    option = int.Parse(Console.ReadLine());
    switch (option)
    {
        case 1:
            Console.WriteLine("Holiiis");
            Console.WriteLine();
            break;
        case 2:
            int number = new Random().Next(1, 100);
            Console.WriteLine(number);
            Console.WriteLine();
            break;
        case 0:
            Console.WriteLine("Salir");
            break;
        default:
            Console.WriteLine("Opción no aceptada, ingrese una número válido");
            Console.WriteLine();
            break;
    }
}
while (option != 0);
Console.WriteLine("Fin del programa");