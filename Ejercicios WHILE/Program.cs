Console.WriteLine("Se le mostrara cuantos numeros positivos ingreso");
int numero =-1;
int cantidadpositivos = 0;
Console.WriteLine("Ingresa numeros (Ingresar 0 para terminar)");
while (numero !=0)
{
    Console.Write("Numero: ");
    numero = int.Parse(Console.ReadLine());
    if (numero > 0)
    {
        cantidadpositivos++;
    }
}
Console.WriteLine("Ingresate un total de "+cantidadpositivos+"numeros positivos.");