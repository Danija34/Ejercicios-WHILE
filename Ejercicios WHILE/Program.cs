Console.WriteLine("Ingrese numeros para sumar .El programa se detendra cuando el total supere 100 ");
int suma = 0;
int numero;
while(suma <= 100)
{
    Console.Write("Actual: " + suma + "Ingresa un numero: ");
    numero = int.Parse(Console.ReadLine());
    suma += numero;
}
Console.WriteLine("numero !El limite superado");
Console.WriteLine("El total final es :" + suma);