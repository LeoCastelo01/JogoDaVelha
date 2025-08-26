using System;
using System.Linq;

enum GameMode { HumanVsHuman = 1, HumanVsCpu = 2 }

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Jogo da Velha ===");
            Console.WriteLine("1) Humano vs Humano");
            Console.WriteLine("2) Humano vs Computador");
            Console.Write("Escolha o modo (1/2): ");

            GameMode mode = ReadMode();

            char[] board = Enumerable.Repeat(' ', 9).ToArray();
            char current = 'X';
            bool vsCpu = mode == GameMode.HumanVsCpu;
            char human = 'X';
            char cpu   = 'O';

            Console.Clear();
            while (true)
            {
                DrawBoard(board);

                if (vsCpu && current == cpu)
                {
                    Console.WriteLine("Computador pensando...");
                    int best = BestMove(board, cpu);
                    board[best] = cpu;
                }
                else
                {
                    int move = ReadHumanMove(board, current);
                    board[move] = current;
                }

                if (HasWinner(board, current))
                {
                    DrawBoard(board);
                    Console.WriteLine(current == cpu ? "Computador venceu!" : $"Jogador '{current}' venceu!");
                    break;
                }
                if (IsDraw(board))
                {
                    DrawBoard(board);
                    Console.WriteLine("Deu velha (empate)!");
                    break;
                }

                current = (current == 'X') ? 'O' : 'X';
                Console.Clear();
            }

            Console.Write("\nJogar novamente? (s/n): ");
            var again = Console.ReadKey(true).KeyChar;
            if (char.ToLowerInvariant(again) != 's') break;
        }
    }

    // ======= UI =======
    static void DrawBoard(char[] b)
    {
        Console.WriteLine();
        for (int r = 0; r < 3; r++)
        {
            int i = r * 3;
            Console.WriteLine($" {Cell(b, i)} | {Cell(b, i+1)} | {Cell(b, i+2)} ");
            if (r < 2) Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
        Console.WriteLine("Posições: 1 2 3 / 4 5 6 / 7 8 9");
        Console.WriteLine();
    }
    static string Cell(char[] b, int i) => b[i] == ' ' ? (i + 1).ToString() : b[i].ToString();

    static int ReadHumanMove(char[] board, char current)
    {
        while (true)
        {
            Console.Write($"Jogador '{current}', escolha uma posição (1-9): ");
            string? s = Console.ReadLine();
            if (int.TryParse(s, out int p) && p >= 1 && p <= 9)
            {
                int idx = p - 1;
                if (board[idx] == ' ')
                    return idx;
                Console.WriteLine("Posição ocupada. Tente outra.");
            }
            else
            {
                Console.WriteLine("Entrada inválida. Digite um número de 1 a 9.");
            }
        }
    }

    static GameMode ReadMode()
    {
        while (true)
        {
            string? s = Console.ReadLine();
            if (s == "1") return GameMode.HumanVsHuman;
            if (s == "2") return GameMode.HumanVsCpu;
            Console.Write("Opção inválida. Digite 1 ou 2: ");
        }
    }

    // ======= Regras =======
    static int[][] Wins = new[]
    {
        new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
        new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
        new[] {0,4,8}, new[] {2,4,6}
    };

    static bool HasWinner(char[] b, char p) => Wins.Any(w => w.All(i => b[i] == p));
    static bool IsDraw(char[] b) => b.All(c => c != ' ');

    // ======= IA (Minimax) =======
    static int BestMove(char[] board, char cpu)
    {
        char human = cpu == 'X' ? 'O' : 'X';
        int bestScore = int.MinValue;
        int bestMove = -1;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] != ' ') continue;
            board[i] = cpu;
            int score = Minimax(board, false, cpu, human, 0);
            board[i] = ' ';
            if (score > bestScore)
            {
                bestScore = score;
                bestMove = i;
            }
        }
        return bestMove;
    }

    static int Minimax(char[] board, bool isMax, char cpu, char human, int depth)
    {
        if (HasWinner(board, cpu))   return 10 - depth;
        if (HasWinner(board, human)) return depth - 10;
        if (IsDraw(board))           return 0;

        if (isMax)
        {
            int best = int.MinValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] != ' ') continue;
                board[i] = cpu;
                best = Math.Max(best, Minimax(board, false, cpu, human, depth + 1));
                board[i] = ' ';
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] != ' ') continue;
                board[i] = human;
                best = Math.Min(best, Minimax(board, true, cpu, human, depth + 1));
                board[i] = ' ';
            }
            return best;
        }
    }
}