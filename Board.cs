using System;

namespace TicTacToeGame
{
    class Board
    {
        public char[] cells =
        {
            '1','2','3',
            '4','5','6',
            '7','8','9'
        };

        public void Display()
        {
            Console.Clear();

            Console.WriteLine();

            Console.WriteLine($" {cells[0]} | {cells[1]} | {cells[2]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {cells[3]} | {cells[4]} | {cells[5]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {cells[6]} | {cells[7]} | {cells[8]} ");
        }

        public bool UpdateCell(int position, char symbol)
        {
            if (cells[position] != 'X' && cells[position] != 'O')
            {
                cells[position] = symbol;
                return true;
            }

            return false;
        }

        public bool CheckWinner(char symbol)
{
    int[,] win =
    {
        {0,1,2},
        {3,4,5},
        {6,7,8},
        {0,3,6},
        {1,4,7},
        {2,5,8},
        {0,4,8},
        {2,4,6}
    };

    for(int i=0;i<8;i++)
    {
        if(cells[win[i,0]]==symbol &&
           cells[win[i,1]]==symbol &&
           cells[win[i,2]]==symbol)
            return true;
    }

    return false;
    }

    public bool IsDraw()
    {
    foreach(char c in cells)
    {
        if(c!='X' && c!='O')
            return false;
    }

    return true;
    }
    }
}