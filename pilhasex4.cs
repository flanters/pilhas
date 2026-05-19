using System;
using System.Collections.Generic;
using System.Globalization;

class CalculadoraInfixa
{
    public static double Avaliar(string expressao)
    {
        // Divide a expressão usando espaços como separador
        string[] tokens = expressao.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        Stack<double> pilhaOperandos = new Stack<double>();
        Stack<string> pilhaOperadores = new Stack<string>();

        // Dicionário para gerenciar a precedência dos operadores
        Dictionary<string, int> precedencia = new Dictionary<string, int>
        {
            { "+", 1 },
            { "-", 1 },
            { "*", 2 },
            { "/", 2 }
        };

        // Função local auxiliar para aplicar o operador do topo
        void AplicarOperador()
        {
            if (pilhaOperandos.Count < 2 || pilhaOperadores.Count == 0) return;

            string op = pilhaOperadores.Pop();
            double b = pilhaOperandos.Pop(); // Segundo operando
            double a = pilhaOperandos.Pop(); // Primeiro operando

            switch (op)
            {
                case "+": pilhaOperandos.Push(a + b); break;
                case "-": pilhaOperandos.Push(a - b); break;
                case "*": pilhaOperandos.Push(a * b); break;
                case "/": pilhaOperandos.Push(a / b); break;
            }
        }

        foreach (string token in tokens)
        {
            // Tenta converter o token para número (suporta inteiros e decimais)
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double numero))
            {
                pilhaOperandos.Push(numero);
            }
            // Se for um operador válido
            else if (precedencia.ContainsKey(token))
            {
                // Enquanto o topo tiver precedência maior ou igual, resolve o topo primeiro
                while (pilhaOperadores.Count > 0 &&
                       precedencia.ContainsKey(pilhaOperadores.Peek()) &&
                       precedencia[pilhaOperadores.Peek()] >= precedencia[token])
                {
                    AplicarOperador();
                }
                // Empilha o operador atual
                pilhaOperadores.Push(token);
            }
        }

        // Processa todos os operadores que restaram na pilha
        while (pilhaOperadores.Count > 0)
        {
            AplicarOperador();
        }

        // Retorna o resultado final que sobrou na pilha
        return pilhaOperandos.Count > 0 ? pilhaOperandos.Pop() : 0;
    }

    static void Main()
    {
        string expressao = "3 + 4 * 2";
        double resultado = Avaliar(expressao);
        
        Console.WriteLine($"Expressão: {expressao} -> Resultado: {resultado}"); // Saída: 11
    }
}
