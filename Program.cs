using Aula10._02._2026;

Area triangulo = new Area();
Console.WriteLine("Insira as medidas dos lados do triangulo");

triangulo.x=int.Parse(Console.ReadLine());
triangulo.y=int.Parse(Console.ReadLine());
triangulo.z=int.Parse(Console.ReadLine());

Console.WriteLine("A area do primeiro triangulo é " + triangulo.Perimetro());


Area triangulo2 = new Area();
Console.WriteLine("Insira as medidas dos lados do triangulo 2");

triangulo2.x=int.Parse(Console.ReadLine());
triangulo2.y=int.Parse(Console.ReadLine());
triangulo2.z=int.Parse(Console.ReadLine());

Console.WriteLine("A area do segundo triangulo é " + triangulo2.Perimetro());

if(triangulo.Perimetro() > triangulo2.Perimetro())
{
    Console.WriteLine("O triangulo 1 é maior");
}
else
{
 Console.WriteLine("O triangulo 2 é maior");   
}