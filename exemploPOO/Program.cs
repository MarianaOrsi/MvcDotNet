public class Calculadora
{
    // Propriedades(atributos)
    public float numero1;
    public float numero2;

    // Metodos(comportamentos)
    public float Somar()
    {
        Console.WriteLine(numero1 + numero2);
        return numero1 + numero2;
    }

    public float Subtrair()
    {
        Console.WriteLine(numero1 - numero2);
        return numero1 - numero2;
    }

    public float Dividir()
    {
        Console.WriteLine(numero1 / numero2);
        return numero1 / numero2;
    }

    public float Multiplicar()
    {
        Console.WriteLine(Math.Round(numero1 * numero2, 2));
        return numero1 * numero2;
    }
}

/* CONFIGURANDO O AMBIENTE DE EXECUÇÃO DO PROJETO */


class Program {
    static void Main() {

        /* Iniciando o uso da classe para criar objetos */

        // Calculadora calculadora = new Calculadora();

        // calculadora.numero1 = 10;
        // calculadora.numero2 = 11;

        // Executando os métodos contidos na calculadora
        // calculadora.Somar();
        // calculadora.Subtrair();
        // calculadora.Dividir();
        // calculadora.Multiplicar();

        Calculadora calculadora = new Calculadora();

        Console.WriteLine("Bem-Vindo(a) ao sistema de Calculadora");
        Console.WriteLine();

        Console.WriteLine("Digite o primeiro número: ");
        calculadora.numero1 = float.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        calculadora.numero2 = float.Parse(Console.ReadLine());

        Console.WriteLine(@"Escolha a sua operação matemática: 

            1 - Somar
            2 - Subtrair
            3 - Dividir
            4 - Multiplicar

        ");

        int opcaoCalculadora = int.Parse(Console.ReadLine());

        switch (opcaoCalculadora)
        {
            case 1:
                calculadora.Somar();
                break;

            case 2:
                calculadora.Subtrair();
                break;

            case 3:
                calculadora.Dividir();
                break;

            case 4:
                calculadora.Multiplicar();
                break;

            default:
                Console.WriteLine("Nenhuma opção foi selecionada.");
                break;
        }
    }
}