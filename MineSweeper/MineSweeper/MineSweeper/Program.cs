using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper
{
     class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //기본 9*9지뢰
            // 81칸중 10개 지뢰 초급단계
            //Ui 왼쪽 남은지뢰 우측 경과시간
            //가운대 킹받는 스마일 누르면 리셋

            Console.SetBufferSize(80, 20);
            Console.SetWindowSize(80, 20);
            Console.CursorVisible = false;
            //시작
            PlayGame playGame = new PlayGame();
            playGame.StartGame();
            //재시작
            
            
                


        }
    }
}
