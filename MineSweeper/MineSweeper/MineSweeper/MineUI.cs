using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper
{
    public class MineUI
    {
        public float mTime;
        public static int mWidth;
        public static int mHeight;
        public int mMine;
        public int mFind;
        public bool mIsSmile;
        public bool[,] mIsPlayer;
        public string[][] mMap;
        public int[,] mMinePosition;
        public int mPlayerX, mPlayerY;
        public int[] mMineX, mMineY;
        public int mFlagCount;
        public int mFlagX, mFlagY;
        public bool[,] mFlag;
        public int mMapX, mMapY;
        public int rMineX, rMineY; //마인 실제좌표 저장
        public int[,] mSafe;
        public MineUI()
        {
        }
        public MineUI(State stat)
        {
            mTime = stat.Time;
            mHeight = stat.boxHeight;
            mWidth = stat.boxWidth; ;
            mMine = stat.Mine - stat.FindM;
            mIsPlayer = stat.isPlayer;
            mIsSmile = stat.isSmile;
            mPlayerX = stat.playerX;
            mPlayerY = stat.playerY;
            mMineX = stat.mineX;
            mMineY = stat.mineY;
            mFlagCount = stat.flagCount;
            mMapX = stat.MapX;
            mMapY = stat.MapY;
            mFlag = stat.flag;
            mSafe = stat.safe;
            mFind = stat.find;
            //SetUISta

        }

        public void InfoMine(State state) //마인 위치테스트용
        {
            mMineX = state.mineX;
            mMineY = state.mineY;
            
            for (int i = 0; i < mMine; i++)
            {
                if (mMineX[i] == 0)
                {
                    rMineX = 1;
                }
                else
                {
                    rMineX = (mMineX[i] * 2) + 1;
                }

                rMineY = mMineY[i] + 5;
                Console.SetCursorPosition(rMineX, rMineY);
                Console.Write("💣");
            }
        }

        public void AddFlag()
        {

            Console.SetCursorPosition(mFlagX, mFlagY);
            Console.Write("🚩");
        }


        public void SetUIStat()
        {
            mMap = new string[mHeight][];
            for (int i = 0; i < mHeight; i++)
            {
                mMap[i] = new string[mWidth];
            }
        }
        
        public void UIDraw(State stat)
        {
            mPlayerX = stat.playerX;
            mPlayerY = stat.playerY;
            mMapX = 1;
            mMapY = 5;
            mFlag = stat.flag;
            mFlagCount = stat.flagCount;
            //Ui 예제 
            Console.Write("╔═══════════════════╗");
            Console.Write("이동: WASD");
            Console.WriteLine();
            Console.Write("║╔═════╗     ╔═════╗║");
            Console.Write("체크: SpaceBar");
            Console.WriteLine();
            if (mMine-mFlagCount > 9)
            {
                Console.Write($"║║🚩{mMine-mFlagCount} ║");
            }
            else
            {
                Console.Write($"║║🚩{mMine-mFlagCount}  ║");
            }
            if (stat.isSmile)
                Console.Write(" 😄  ║");
            else
            {
                Console.Write(" 😞  ║");
            }
            if ((int)stat.Time < 10)
            {
                Console.Write($"🕒{(int)stat.Time}  ║║");
            }
            else if ((int)stat.Time > 9 && (int)stat.Time <= 99)
            {
                Console.Write($"🕒{(int)stat.Time} ║║");
            }
            else if ((int)stat.Time < 999)
            {
                Console.Write($"🕒{(int)stat.Time}║║");
            }
            else
            {
                stat.Time = 999;
                Console.Write($"🕒{(int)stat.Time}║║");
            }
            Console.Write("밟기: Enter");
            Console.WriteLine("\n║╚═════╝     ╚═════╝║");
            Console.WriteLine("╠═══════════════════╣");
            Console.Write("║");

            for (int i = 0; i < mHeight; i++)
            {
                Console.WriteLine("║");
                for (int j = 0; j < mWidth; j++)
                {
                    
                    int fx = mMapX + (j * 2);
                    int fy = mMapY + i;
                    
                       
                    
                    
                        if (mFlag[j, i] && !stat.isSafe[j, i]) //플래그+안전지대x일때
                        {
                            Console.SetCursorPosition(fx, fy);
                            Console.Write($"🚩");
                        }
                        else
                        {
                            if (stat.isSafe[j, i])
                            {
                                string safe;
                                switch (stat.safe[j, i])
                                {
                                    case 0: safe = "０"; break;
                                    case 1: safe = "１"; break;
                                    case 2: safe = "２"; break;
                                    case 3: safe = "３"; break;
                                    case 4: safe = "４"; break;
                                    case 5: safe = "５"; break;
                                    default: safe = "❓"; break;
                                }
                                Console.SetCursorPosition(fx, fy);
                                Console.Write($"{safe}");
                            }
                            else
                            {
                                Console.SetCursorPosition(fx, fy);
                                Console.Write($"🔲");
                            }
                        }
                    
                }
                Console.WriteLine(" ║");
            }
            
            Console.Write("║");

            Console.Write("지뢰찾기 Ver.핑핑  ║");
            Console.WriteLine("\n╚═══════════════════╝");
            
            Console.SetCursorPosition(mPlayerX, mPlayerY);
            Console.Write("👢");

        } 
                
            
            



        
    }

}
