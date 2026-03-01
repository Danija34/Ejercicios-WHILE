Console.WriteLine("Ingrese su contaseña");
string contrasenacorrecta = "123abc";
string intento = "";
Console.WriteLine("---Sistema de Seguridad---");
while (intento != contrasenacorrecta)
{
    Console.WriteLine("Ingrese la Contraseña");
    intento = Console.ReadLine();
    if (intento != contrasenacorrecta)
    {
        Console.WriteLine("Contraseña Incorrecta. Intentelo de nuevo");
    }
}
Console.WriteLine("!Acceso Concedido! Bienvenido");
