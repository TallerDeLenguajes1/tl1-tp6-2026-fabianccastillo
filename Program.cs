Console.WriteLine("Hello, World!");

int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);


Console.Write("Ingrese un número: ");
string texto = Console.ReadLine();

int numero;

if (int.TryParse(texto, out numero))
{
    int invertido = 0;
    if (numero > 0)
    {
        
    while (numero > 0)
    {
        int digito = numero % 10;
        invertido = invertido * 10 + digito;
        numero = numero / 10;
    }
    }
    else
    {
    Console.WriteLine("El número debe ser mayor a 0");
    }
}
else
{
    Console.WriteLine("El texto ingresado no es un número");
}