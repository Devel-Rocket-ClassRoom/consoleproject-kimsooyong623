// See https://aka.ms/new-console-template for more information

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static ConsoleTest.DungeonGame;
using System.Text.Json;

namespace ConsoleTest
{

    public class DungeonGame
    {
        public struct GameData
        {
            string stageName;
            int stageCount;
            //public GameData(string name, int count);

            //List<GameData> stage = new List<GameData>();
            //GameData data = new GameData("intro",1);
            //stages.Add(data);
        }
        public void PlayGame(Map map, int count)
        {
            int PC, PR;
            var p = map.FindPlayer();
            PR = p.Item1;
            PC = p.Item2;
            Monster mon = new Monster();



            while (true)
            {
                if (count == 0) break;

                Console.Write("이동 w a s d: ");
                char cmd = char.Parse(Console.ReadLine());

                switch (cmd)
                {
                    case 'a':
                        map.map[PR, PC] = ' ';
                        PC = PC - 1;
                        map.map[PR, PC] = 'P';
                        break;
                    case 'w':
                        map.map[PR, PC] = ' ';
                        PR = PR + 1;
                        map.map[PR, PC] = 'P';
                        break;
                    case 's':
                        map.map[PR, PC] = ' ';
                        PR = PR - 1;
                        map.map[PR, PC] = 'P';
                        break;
                    case 'd':
                        map.map[PR, PC] = ' ';
                        PC = PC + 1;
                        map.map[PR, PC] = 'P';
                        break;
                }
                map.map[PR, PC] = 'P';





            }
        }
    }





    // 1. DungeonGame 클래스 디자인
    // 2. 기존에 만든 텍스트 기반 던전게임 코드를 DungeonGame 클래스로 이동
    // 3. 기존 Main() 에서 구현한 내용을 DungeonGame 클래스의 함수 PlayGame()으로 이동
    // 4. 기존 모든 관련 함수를 DungeomGame 클래스 내부로 이동
    // 5. Main() 에서 DungeonGame을 new로 하나 만들고 PlayGame() 호출
    // 6. 기존 게임과 동일하게 작동할 것.
    public abstract class Character
    {
        protected char name;
        protected int hp = 100;
        public abstract void Attack();
        public virtual void Move()
        {
            Console.WriteLine("걸어가다");
        }
        public virtual void IsDead()
        {
            Console.WriteLine("죽음 hp 0");
        }


    }

    public class Monster : Character
    {
        public override void Attack()
        {
            Console.WriteLine("몬스터의 공격");
            hp = -25;
        }
        public override void Move()
        {
            base.Move();
            Console.WriteLine("몬스터 이동함");
        }
        public override void IsDead()
        {
            base.IsDead();
        }
        //private void patrol()


    }



    public class Player : Character
    {

        public override void Attack()
        {
            Console.WriteLine("플레이어의 공격");
        }
        public virtual void Move()
        {
            base.Move();
            Console.WriteLine(" 플레이어 이동 ");
        }
        //private void Rush() { }
        public override void IsDead()
        {
            base.IsDead();
        }
    }
    public class Map
    {
        public char[,] map = {
                            { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
                            { '#','P',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
                            { '#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','M','#'},
                            { '#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},

                };
        public void PrintMap(char[,] map) //[PrintMap] 맵을 찍어내는 함수. 
        { // 여기서 void를 뺴고 bool을 넣으면 이 지도가 맞는지 확인 하는 구조가 됨. 
            int row = map.GetLength(0);
            int col = map.GetLength(1);

            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < col; c++)
                {
                    Console.Write(map[r, c]);
                }
                Console.WriteLine();
            }

        }
        public void CreateMap(int rkfh, int tpfh)
        {
            map = new char[tpfh, rkfh];
            Random random = new Random();
            int randomX = random.Next(1, rkfh - 2);
            int randomY = random.Next(1, tpfh - 2);
            int count = random.Next(1, 3);
            for (int i = 0; i < tpfh; i++)
            {
                for (int j = 0; j < rkfh; j++)
                {
                    if (i == 0 || i == tpfh - 1 || j == 0 || j == rkfh - 1)
                    {
                        map[i, j] = '#';
                    }
                    else
                    {
                        map[i, j] = ' ';

                    }
                }
            }
            map[1, 1] = 'P';

            for (int k = 0; k < count; k++)
            {
                map[randomY, randomX] = 'M';
                Monster mon = new Monster();
            }
        }
        public (int, int) FindPlayer()
        {
            for (int r = 0; r < map.GetLength(0); r++)
            {
                for (int c = 0; c < map.GetLength(1); c++)
                {
                    if (map[r, c] == 'P')
                    {
                        return (r, c);
                    }
                }
            }
            return (-1, -1);

        }
        static void Main(string[] args)
        {
            //Map map = new Map();
            //DungeonGame game = new DungeonGame();
            //game.PlayGame(map, 10);
            Map map = new Map();
            string folderPath = "./GameData";
            string filePath = Path.Combine(folderPath, "data.json");

            if(!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string result = JsonSerializer.Serialize(m
                , new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, result );

            Console.WriteLine("Json으로 변환된 문자열: \n" + result);
            Console.ReadLine();

            string s = File.ReadAllText(filePath);
            Monster mm = JsonSerializer.Deserialize<Monster>(s);
                
            

        }
    }
}




















