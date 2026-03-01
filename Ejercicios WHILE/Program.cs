Console.Write("Ingrese un numero (Maximo 10 digitos) : ");
int numero = int.Parse(Console.ReadLine());
int numeroabsoluto = Math.Abs(numero);
int contador = 0;
if (numeroabsoluto == 0)
{
    contador = 1;
}
else
{
    while(numeroabsoluto > 0)
    {
        numeroabsoluto = numeroabsoluto / 10;
        contador++;
    }
}
Console.WriteLine("El numero tiene " + contador + "digitos.");