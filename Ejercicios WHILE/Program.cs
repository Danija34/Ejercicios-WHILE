Console.WriteLine("Ingrese numeros hasta que ingrese 0");
int numero = -1;
while (numero !=0)
{
    Console.Write("Ingrese un numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero != 0)
    {
        Console.WriteLine("Has ingresado el :" + numero);
    }
}
Console.WriteLine("!Programa terminado!Ingresate un 0.");