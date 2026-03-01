Console.Write("¿Que tabla quiere ver? : ");
int tabla = int.Parse(Console.ReadLine());
int i = 1;
Console.WriteLine("Numero de la tabla" + tabla + ":");
while(i <= 10)
{
    int resultado = tabla * i;
    Console.WriteLine(tabla + "X" + i + "=" + resultado);
    i++;
}