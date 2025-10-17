//declaração de variáveis
class Program
{
    static void Main()
    {
        Console.Write("Nota 1: ");
        double n1 = double.Parse(Console.ReadLine());
        Console.Write("Peso 1: ");
        double p1 = double.Parse(Console.ReadLine());

        Console.Write("Nota 2: ");
        double n2 = double.Parse(Console.ReadLine());
        Console.Write("Peso 2: ");
        double p2 = double.Parse(Console.ReadLine());

        Console.Write("Nota 3: ");
        double n3 = double.Parse(Console.ReadLine());
        Console.Write("Peso 3: ");
        double p3 = double.Parse(Console.ReadLine());

        double media = (n1 * p1 + n2 * p2 + n3 * p3) / (p1 + p2 + p3);

        Console.WriteLine($"\nMédia: {media:F1}");

        if (media >= 7)
            Console.WriteLine("Aprovado!");
        else if (media >= 5)
            Console.WriteLine("Recuperação!");
        else
            Console.WriteLine("Reprovado!");
    }
}