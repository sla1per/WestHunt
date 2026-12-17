using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WestHunt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //статы и начальная позиция
            Console.OutputEncoding = Encoding.Unicode;
            int playerHealth = 100, maxHealth = 100, gold = 0,
                posX = 3, posY = 5;

            // считывание и обработка данных (урон)
            int enemyDamage;
            Console.Write("Введите урон противника: ");
            int.TryParse(Console.ReadLine(), out enemyDamage);
            playerHealth -= enemyDamage;
            if (playerHealth < 0)
            {
                playerHealth = 0;
            }
            Console.SetCursorPosition(0, 3);


            //переменные для поля
            int mapWidth = 4, mapHeight = 4, playerInputPosition = 19,
                hudCursorPosition = 17;
            int mapPosX = 0, mapPosY = 0;


            //-----------------------------------------------------------------------------{
            // размер символьного массива
            int fieldWidth = mapWidth * 6 + 4;
            int fieldHeight = mapHeight * 3 + 2;

            char[,] field = new char[fieldHeight, fieldWidth];

            // заполнение пробелами
            for (int y = 0; y < fieldHeight; y++)
            {
                for (int x = 0; x < fieldWidth; x++)
                {
                    field[y, x] = ' ';
                }
            }

            // отрисовка линий гексагонов
            void DrawLine(int x1, int y1, int x2, int y2)
            {
                int dx = Math.Abs(x2 - x1);
                int dy = Math.Abs(y2 - y1);

                int sx = x1 < x2 ? 1 : -1;
                int sy = y1 < y2 ? 1 : -1;

                int err = dx - dy;

                while (true)
                {
                    field[y1, x1] = '#';

                    if (x1 == x2 && y1 == y2)
                        break;

                    int e2 = 2 * err;

                    if (e2 > -dy)
                    {
                        err -= dy;
                        x1 += sx;
                    }

                    if (e2 < dx)
                    {
                        err += dx;
                        y1 += sy;
                    }
                }
            }

            // вершины гексагона
            int[,] corners =
            {
                { 3, 0 },
                { 6, 1 },
                { 6, 3 },
                { 3, 4 },
                { 0, 3 },
                { 0, 1 }
            };

            // создание поля
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    int offsetX = x * 6 + (y % 2) * 3;
                    int offsetY = y * 3;

                    // соединение вершин
                    for (int i = 0; i < 6; i++)
                    {
                        int next = (i + 1) % 6;

                        DrawLine(
                            offsetX + corners[i, 0],
                            offsetY + corners[i, 1],
                            offsetX + corners[next, 0],
                            offsetY + corners[next, 1]
                        );
                    }
                }
            }

            // вывод поля
            for (int y = 0; y < fieldHeight; y++)
            {
                for (int x = 0; x < fieldWidth; x++)
                {
                    Console.Write(field[y, x]);
                }

                Console.WriteLine();
            }
            //--------------------------------------------------------------}


            // вывод персонажа
            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(posX, posY);
            Console.Write("H");
            Console.ResetColor();
            Console.SetCursorPosition(0, hudCursorPosition);

            // вывод строки состояния
            Console.WriteLine($"♥️[{playerHealth}/{maxHealth}] ${gold,-5}");

            // передвижение игрока
            while (true)
            {
                Console.SetCursorPosition(0, playerInputPosition);
                var key = Console.ReadKey(true);
                Console.Write("Двинуться: " + key.Key + "     ");


                int nextX = mapPosX;
                int nextY = mapPosY;

                switch (key.Key)
                {
                    case ConsoleKey.A: // влево
                        nextX--;
                        break;

                    case ConsoleKey.S: // вправо
                        nextX++;
                        break;

                    case ConsoleKey.Q: // вверх-влево
                        if (mapPosY % 2 == 0)
                            nextX--;
                        nextY--;
                        break;

                    case ConsoleKey.W: // вверх-вправо
                        if (mapPosY % 2 == 1)
                            nextX++;
                        nextY--;
                        break;

                    case ConsoleKey.Z: // вниз-влево
                        if (mapPosY % 2 == 0)
                            nextX--;
                        nextY++;
                        break;

                    case ConsoleKey.X: // вниз-вправо
                        if (mapPosY % 2 == 1)
                            nextX++;
                        nextY++;
                        break;

                    default:
                        continue;
                }

                // проверка границ поля
                if (nextX < 0 || nextX >= mapWidth ||
                    nextY < 0 || nextY >= mapHeight)
                {
                    continue;
                }

                // стираем старого персонажа
                Console.SetCursorPosition(posX, posY);
                Console.Write(" ");

                // обновляем положение игрока
                mapPosX = nextX;
                mapPosY = nextY;

                // перевод координат клетки в координаты консоли
                posX = mapPosX * 6 + (mapPosY % 2) * 3 + 3;
                posY = mapPosY * 3 + 5;

                // рисуем персонажа
                Console.ForegroundColor = ConsoleColor.Green;
                Console.SetCursorPosition(posX, posY);
                Console.Write("H");
                Console.ResetColor();
            }
        }
    }
}
