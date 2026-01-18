using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MineSweeper
{
    public class PlayGame
    {
        public float Time; //경과시간
        public int Find; //찾은지뢰
        public int Mine; //총지뢰
        public const int boxWidth =9;
        public const int boxHeight = 9;
        public bool isSmile;
        public bool[,] isPlayer;
        public int playerX,playerY;
        public int mineX, mineY;
        public bool[,] minePosition;
        public int flagX, flagY;
        public int flagCount;
        public bool[,] flag;
        public int mapX, mapY;
        public int[,] safe;
        public bool[,] isSafe;
        public int IndexX, IndexY;
        public int find;
        public bool isRe;
        int dwTime = Environment.TickCount;
        
        int[] rMineX = new int[10];
        int[] rMineY = new int[10];
        int PlayX;
        int PlayY;
        //MineUI pUI = new MineUI();
        State pState = new State();
        MineUI pUI;
        public PlayGame() 
        {
            SetGameStat();
            pUI = new MineUI(pState);
        }
        public void StartGame()
        {
            for(; ; )
            {
                while (pState.isSmile)
                {
                    if (dwTime + 20 < Environment.TickCount)
                    {
                        dwTime = Environment.TickCount;
                        if (pState.find >= 71)
                        {
                            Console.SetCursorPosition(0, 16);
                            Console.WriteLine("지뢰를 모두 찾았습니다 XD");
                            Console.WriteLine("'R'키를 눌러 다시시작하세요.");
                            Console.WriteLine($"기록은 {pState.Time}초 입니다");
                            if (Console.KeyAvailable) //입력쳌
                            {
                                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                                if (keyInfo.Key == ConsoleKey.R)
                                {
                                    ResetPlayer();
                                    continue;
                                }
                            }
                            //Thread.Sleep(1000);
                        }
                        else
                        {
                            pState.Time += 0.02f;
                            if (Console.KeyAvailable) //입력쳌
                            {
                                MovePlayer();
                            }
                            Console.Clear();
                            pUI.mTime = pState.Time; //시간 생긴
                            pUI.UIDraw(pState);
                            //pUI.InfoMine(pState); 치트
                        }
                    }
                }
                while (!pState.isSmile)
                {
                    //Console.Clear();
                    //pUI.mIsSmile = pState.isSmile;
                    //pUI.UIDraw(pState);
                    //pUI.InfoMine(pState);
                    Console.SetCursorPosition(0, 16);
                    Console.WriteLine("지뢰를 밟았습니다 T.T.");
                    Console.WriteLine("'R'키를 눌러 다시시작하세요.");
                    if (Console.KeyAvailable) //입력쳌
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                        if (keyInfo.Key == ConsoleKey.R)
                        {
                            ResetPlayer();
                            continue;
                        }
                    }
                    //Thread.Sleep(1000);

                }

            }
            
                

        }
        public void UpdateState()
        {

        }
        public void SetPlayerPosition(int x, int y)
        {
            pState.isPlayer[x,y] = true;
            pState.playerX = x;
            pState.playerY = y;
        }
        public void ResetPlayer()
        {
               SetGameStat();
               isRe = true;
        }
       
        public void MovePlayer()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            switch (keyInfo.Key)
            {
                case ConsoleKey.W:
                    if (pState.playerY > 5)
                        pState.playerY -= 1;
                    break;
                case ConsoleKey.S:
                    if (pState.playerY < 13)
                        pState.playerY += 1;
                    break;
                case ConsoleKey.A:
                    if (pState.playerX > 2)
                        pState.playerX -= 2;
                    break;
                case ConsoleKey.D:
                    if (pState.playerX < 16)
                        pState.playerX += 2;
                    break;
                case ConsoleKey.Spacebar:
                    //깃발설치
                        SetPlayerIndexPos();
                        pState.flagX = PlayX;  //인덱스화
                        pState.flagY = PlayY;  //인덱스화
                        flagY = PlayY;
                        flagX = PlayX;
                        SetFlag(flagX, flagY); //위치계산
                    break;
                case ConsoleKey.Enter:
                    //밟아보기
                    StepMine();
                    break;
            }
        }
        public void SetPlayerPos()
        {
            PlayY = pState.playerY - 5;

            if (pState.playerX <= 1) PlayX = 1;
            else if (pState.playerX <= 3) PlayX = 3;
            else if (pState.playerX <= 5) PlayX = 5;
            else if (pState.playerX <= 7) PlayX = 7;
            else if (pState.playerX <= 9) PlayX = 9;
            else if (pState.playerX <= 11) PlayX = 11;
            else if (pState.playerX <= 13) PlayX = 13;
            else if (pState.playerX <= 15) PlayX = 15;
            else if (pState.playerX <= 17) PlayX = 17;
            else PlayX = pState.playerX;
        }
        public void SetPlayerIndexPos()
        {
            PlayY = pState.playerY-5;

            if (pState.playerX <= 1) PlayX = 0;
            else if (pState.playerX <= 3) PlayX = 1;
            else if (pState.playerX <= 5) PlayX = 2;
            else if (pState.playerX <= 7) PlayX = 3;
            else if (pState.playerX <= 9) PlayX = 4;
            else if (pState.playerX <= 11) PlayX = 5;
            else if (pState.playerX <= 13) PlayX = 6;
            else if (pState.playerX <= 15) PlayX = 7;
            else if (pState.playerX <= 17) PlayX = 8;
            else PlayX = pState.playerX;

        }
        public void SetIndexPos()
        {
            IndexY = pState.playerY-5;
            if(pState.playerX <= 1) IndexX = 0;
            else if(pState.playerX <= 3) IndexX = 1;
            else if(pState.playerX <=5)  IndexX= 2;
            else if(pState.playerX <=7)  IndexX= 3;
            else if(pState.playerX <=9)  IndexX= 4;
            else if(pState.playerX <=11) IndexX = 5;
            else if(pState.playerX <=13) IndexX = 6;
            else if(pState.playerX <=15) IndexX = 7;
            else if(pState.playerX <=17) IndexX = 8;
            //else IndexX = pState.playerX;
        }
      
        public void StepMine()
        {
            SetPlayerIndexPos();
            if (pState.flag[PlayX, PlayY]) //깃발밟기방지
            {
                return;
            }
            if (pState.isSafe[PlayX, PlayY])//이미밟은땅밟기 금지
            {
                return;
            }
            if (pState.minePosition[PlayX, PlayY])
            {
                Console.Clear();
                Console.WriteLine("지뢰밟음 게임오버");
                pState.isSmile = false;
                return;
            }
            SetIndexPos();
            StepSafe(IndexX, IndexY);
            pState.safe[IndexX, IndexY] = Safe(IndexX, IndexY);
            pState.find++;
            //SetPlayerIndexPos();
            //for(int i = 0; i < pState.Mine ; i++) //범위를 아무 9나 끼워넣음
            //{
            //    if (pState.mineX[i] == PlayX && pState.mineY[i] == PlayY)
            //    {
            //        Console.Clear();
            //        Console.WriteLine("지뢰밟음 게임오버");
            //        pState.isSmile = false;
            //        return;
            //    }
            //    if (pState.flag[PlayX, PlayY]) //깃발밟기방지
            //    {
            //        return;
            //    }
            //    if (pState.isSafe[PlayX, PlayY])//이미밟은땅밟기 금지
            //    {
            //        return;
            //    }
            //    else
            //    {
            //            SetIndexPos();
            //            StepSafe(IndexX, IndexY);
            //            pState.safe[IndexX, IndexY] = Safe(IndexX, IndexY);
            //            pState.find++;
            //    }
            //}


        }
        public bool StepSafe(int pX,int pY)
        {
            
            return pState.isSafe[pX,pY] = true; //지뢰아님
        }
        public int Safe(int safeX,int safeY)
        {
            int count = 0;
            for (int i=-1; i<2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    
                    if (i == 0 && j == 0)
                    {
                        continue; //같은건 빼고~위에서 처리한거니
                    }
                    int x=safeX +j;
                    int y=safeY +i;
                    if (x < 0 || y < 0 || x >= pState.boxWidth || y >= pState.boxHeight)//빼거나 더한값이 인덱스를
                        //넘어갔을경우 제외 
                    {
                        continue;
                    }
                    if (pState.minePosition[x, y])
                    {
                        count++;
                    }
                }
            }
            return count;
        }
        public void setMine()
        {
            Random rand = new Random();
            
            for (int i = 0; i < pState.Mine; i++)
            {
                pState.mineX[i] = rand.Next(0, 9);
                pState.mineY[i] = rand.Next(0, 9);
                for (int j = 0; j < i; j++)
                {
                    if (pState.mineX[i] == pState.mineX[j] && pState.mineY[i] == pState.mineY[j])
                    {
                        i--; //중복되었으니 다시 뽑기 위해서 i를 감소시킴
                        break;
                    }
                }
            }
            
            for (int i = 0; i < pState.Mine; i++)
            {
                
                pState.minePosition[pState.mineX[i], pState.mineY[i]] = true;
            }
        }
       
        public void SetFlag(int x, int y)
        {
            pState.flagX = x;
            pState.flagY = y;
            if (pState.flagCount < 10) //깃발 최대 10개!
            {
                //깃발 토글
                if (pState.flag[pState.flagX, pState.flagY] == true)
                {
                    pState.flag[pState.flagX, pState.flagY] = !(pState.flag[pState.flagX, pState.flagY]);
                    pState.flagCount--;
                    //깃발제거
                }
                else
                {
                    pState.flag[pState.flagX, pState.flagY] = !(pState.flag[pState.flagX, pState.flagY]);
                    pState.flagCount++;
                    //깃발설치!
                }
            }
            else
            {
                if (pState.flag[pState.flagX, pState.flagY] == true)
                {
                    pState.flag[pState.flagX, pState.flagY] = !(pState.flag[pState.flagX, pState.flagY]);
                    pState.flagCount--;
                    //깃발제거
                }
                //10개 이상이면 못놓음
            }

        }
        
        public void SetGameStat()
        {
            pState.flagCount = 0;
            pState.flag = new bool[boxWidth, boxHeight];
            pState.MapX = 0;
            pState.MapY = 0;
            pState.Time = 0;//초기화
            pState.Mine = 10;
            pState.FindM = 0;
            pState.boxWidth = 9;
            pState.boxHeight = 9;
            pState.isSmile = true;
            pState.isPlayer = new bool[pState.boxWidth, pState.boxHeight];
            pState.mineX = new int[pState.Mine];
            pState.mineY = new int[pState.Mine];
            pState.minePosition = new bool[pState.boxWidth, pState.boxHeight];
            pState.safe = new int[pState.boxWidth, pState.boxHeight];
            pState.isSafe = new bool[pState.boxWidth, pState.boxHeight];
            pState.flagX = 0;
            pState.flagY = 0;
            pState.find = 0;


            SetPlayerPosition(1,5);
            setMine();
        }
    }
}
