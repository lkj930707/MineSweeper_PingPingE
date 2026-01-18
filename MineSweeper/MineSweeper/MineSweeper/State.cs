using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper
{
    public class State
    {
        public float Time; //경과시간
        public int FindM; //찾은지뢰
        public int Mine; //총지뢰
        public int boxWidth; 
        public int boxHeight;
        public bool isSmile;
        public bool[,] isPlayer;
        public int playerX, playerY;
        public int[] mineX, mineY;
        public bool[,] minePosition;
        public int flagX, flagY;
        public int flagCount;
        public bool isflag;
        public bool[,] flag;
        public int MapX, MapY;
        public int rMineX, rMineY;
        public int[,] safe;
        public bool[,] isSafe;
        public int find;
        
        public State() 
        {

        }
    }
}
