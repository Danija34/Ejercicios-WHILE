Console.Write("Ingrese un numero para calcular su factorial: ");
int numero = int.Parse(Console.ReadLine());
int numerooriginal = numero;
long factorial = 1;
while (numero > 1)
{
    factorial = factorial * numero;
    numero--;
}
Console.WriteLine("El factorial de  " +numerooriginal+ "es: "+factorial);