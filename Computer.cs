using System;

namespace TicTacToeGame 
{    class Computer
    {
        Random random = new Random();

        public int GetMove(Board board)
        {
            while (true)
            {
                int move = random.Next(0, 9);

                if (board.cells[move] != 'X' &&
                    board.cells[move] != 'O')
                {
                    return move;
                }
            }
        }
    }
}