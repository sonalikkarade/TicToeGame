using System;

namespace TicTacToeGame
{
    class Game
    {
        Board board = new Board();
        Computer computer = new Computer();
        bool player2IsComputer = false;

        public void Start()
        {
            Console.WriteLine("Enter Player 1 Name");
            string p1 = Console.ReadLine() ?? "Player 1";

            Console.WriteLine("Play against Computer? (yes/no)");
            string response = Console.ReadLine() ?? "no";
            player2IsComputer = response.ToLower() == "yes" || response.ToLower() == "y";

            Player player1 = new Player(p1, 'X');
            Player player2 = new Player(player2IsComputer ? "Computer" : (Console.ReadLine() ?? "Player 2"), 'O');

            if (!player2IsComputer)
            {
                Console.WriteLine("Enter Player 2 Name");
                player2.Name = Console.ReadLine() ?? "Player 2";
            }

            Player current = player1;

            while (true)
            {
                board.Display();

                Console.WriteLine();

                Console.WriteLine(current.Name + "'s Turn");

                int pos;

                if (current == player2 && player2IsComputer)
                {
                    // Computer makes a move
                    pos = computer.GetMove(board);
                    board.UpdateCell(pos, current.Symbol);
                    Console.WriteLine("Computer chose position " + (pos + 1));
                    System.Threading.Thread.Sleep(1000);
                }
                else
                {
                    // Human player makes a move
                    while (true)
                    {
                        Console.Write("Choose (1-9): ");

                        if (int.TryParse(Console.ReadLine(), out pos))
                        {
                            if (pos >= 1 && pos <= 9)
                            {
                                if (board.UpdateCell(pos - 1, current.Symbol))
                                    break;
                            }
                        }

                        Console.WriteLine("Invalid Move");
                    }
                }

                if(board.CheckWinner(current.Symbol))
                {
                    board.Display();

                    Console.WriteLine();

                    Console.WriteLine(current.Name+" Wins");

                    break;
                }

                if(board.IsDraw())
                {
                    board.Display();

                    Console.WriteLine();

                    Console.WriteLine("Match Draw");

                    break;
                }

                current=current==player1?player2:player1;
            }
        }
    }
}