using System;

class Program
{
    static void Main(string[] args)
    {
        // Declaração de variáveis
        double num1, num2, resultado;
        string operador;

        // Título da Calculadora
        Console.WriteLine("--- Calculadora Simples em C# ---");
        Console.WriteLine("----------------------------------");

        // Pede o primeiro número ao usuário
        Console.Write("Digite o primeiro número: ");
        // Lê a entrada do usuário e converte de string para double
        num1 = double.Parse(Console.ReadLine());

        // Pede a operação
        Console.Write("Digite a operação (+, -, *, /): ");
        operador = Console.ReadLine();

        // Pede o segundo número
        Console.Write("Digite o segundo número: ");
        num2 = double.Parse(Console.ReadLine());
        
        // Usa uma estrutura switch para decidir qual cálculo fazer
        switch (operador)
        {
            case "+":
                resultado = num1 + num2;
                Console.WriteLine($"Resultado: {num1} + {num2} = {resultado}");
                break;
            case "-":
                resultado = num1 - num2;
                Console.WriteLine($"Resultado: {num1} - {num2} = {resultado}");
                break;
            case "*":
                resultado = num1 * num2;
                Console.WriteLine($"Resultado: {num1} * {num2} = {resultado}");
                break;
            case "/":
                // Verifica se o segundo número é zero para evitar erro de divisão
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                    Console.WriteLine($"Resultado: {num1} / {num2} = {resultado}");
                }
                else
                {
                    Console.WriteLine("Erro: Não é possível dividir por zero!");
                }
                break;
            default:
                // Caso o usuário digite um operador inválido
                Console.WriteLine("Operação inválida! Por favor, use +, -, * ou /.");
                break;
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey(); // Pausa o console para que o usuário veja o resultado
    }
}
