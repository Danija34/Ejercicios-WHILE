int opcion = -1;
while (opcion != 3)
{
    Console.WriteLine("MENU opciones 1.,2,3");
    Console.WriteLine("Opcion 1. Buenos dias ");
    Console.WriteLine("Opcion 2. Como esta");
    Console.WriteLine("Opcion 3. adios");
    opcion = int.Parse(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            {
                Console.WriteLine("Buenos Dias ");
                break;
            }
        case 2:
            {
                Console.WriteLine("Como esta");
                break;
            }
        case 3:
            {
                Console.WriteLine("Saliendo del programa...!adios!");
                break;
            }
        default:
            {
                Console.WriteLine("Opcion Invalida. Vueva a Intentar");
                break;
            }
    }
}