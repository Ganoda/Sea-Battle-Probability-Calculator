using System;
using System.Collections.Generic;
using System.Linq;

public enum CellState
{
    Empty,
    Miss,
    Hit,
    Dead
}

public struct Coordinate
{
    public int X { get; set; }
    public int Y { get; set; }

    public Coordinate(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"{(char)('A' + X)}{Y + 1}";
    }
}

public class Ship
{
    public int Length { get; set; }
    public Ship(int length)
    {
        Length = length;
    }

    public static List<Ship> GetDefaultFleet()
    {
        var fleet = new List<Ship>();
        fleet.Add(new Ship(4));
        for (int i = 0; i < 2; i++) fleet.Add(new Ship(3));
        for (int i = 0; i < 3; i++) fleet.Add(new Ship(2));
        for (int i = 0; i < 4; i++) fleet.Add(new Ship(1));

        return fleet;
    }
}

public class GameField
{
    public int X { get; } = 10;
    public int Y { get; } = 10;

    public CellState[,] Grid { get; set; }

    public GameField()
    {
        Grid = new CellState[X, Y];
    }

    public void UpdateCell(int x, int y, CellState newState)
    {
        Grid[y, x] = newState;
    }
}

public class ProbabilityMap
{
    public static double[,] CalculateDensityMap(GameField field, List<Ship> remainingShips)
    {
        double[,] densityMap = new double[10, 10];

        foreach (var ship in remainingShips)
        {
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    if (CanPlaceShip(field, ship, y, x, true))
                    {
                        for (int i = 0; i < ship.Length; i++)
                        {
                            densityMap[y, x + i]++;
                        }
                    }
                    if(CanPlaceShip(field, ship, y, x, false) && ship.Length != 1)
                    {
                        for (int i = 0; i < ship.Length; i++)
                        {
                            densityMap[y + i, x]++;
                        }
                    }
                }
            }
        }
        return densityMap;
    }
    
    public static bool CanPlaceShip(GameField field, Ship ship, int y, int x, bool isHorizontal)
    {
        if (isHorizontal)
        {
            if (x + ship.Length > 10) return false;
            else
            {
                for (int i = 0; i < ship.Length; i++)
                {
                    CellState state = field.Grid[y, x + i];
                    if (state == CellState.Miss || state == CellState.Dead) return false;
                }
            }
        }
        else
        {
            if (y + ship.Length > 10) return false;
            else
            {
                for (int i = 0; i < ship.Length; i++)
                {
                    CellState state = field.Grid[y + i, x];
                    if (state == CellState.Miss || state == CellState.Dead) return false;
                }
            }
        }
        return true;
    }
}

class Program
{
    private static readonly char[] XLetter = new char[] { 'А', 'Б', 'В', 'Г', 'Д', 'Е', 'Ж', 'З', 'И', 'К' };
    static void Main(string[] args)
    {
        GameField field = new GameField();
        List<Ship> remainingShips = Ship.GetDefaultFleet();

        while (true)
        {
            double[,] densityMap = ProbabilityMap.CalculateDensityMap(field, remainingShips);
            Console.Clear();

            // --- Шаг 1: Создаем нашу палитру ---
            var colorPalette = new ConsoleColor[]
                {
                    ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Blue,
                    ConsoleColor.Magenta, ConsoleColor.Cyan, ConsoleColor.White, ConsoleColor.DarkRed,
                    ConsoleColor.DarkGreen, ConsoleColor.DarkYellow
                };

            // --- Шаг 2: Рисуем заголовки бок о бок ---
            // Заголовок для игрового поля
            Console.Write("    "); // Отступ для цифр сбоку
            for (int i = 0; i < 10; i++)
            {
                Console.ForegroundColor = colorPalette[i % colorPalette.Length]; // Берем цвет из палитры
                Console.Write($" {XLetter[i]} ");
                Console.ResetColor();
            }

            // Отступ и заголовок для карты вероятностей
            Console.Write("     "); // Это отступ между полями
            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < 10; i++)
            {
                Console.ForegroundColor = colorPalette[i % colorPalette.Length]; // Берем цвет из палитры
                Console.Write($" {XLetter[i]} ");
                Console.ResetColor();
            }
            System.Console.WriteLine();


            // --- Шаг 3: Основной цикл одновременной отрисовки ---
            double maxProbability = densityMap.Cast<double>().Max(); // Находим максимум для окраски

            for (int i = 0; i < 10; i++) // i - это номер текущей строки (Y)
            {
                // --- Часть 1: Рисуем i-ю строку ИГРОВОГО ПОЛЯ ---
                Console.ForegroundColor = colorPalette[i % colorPalette.Length];
                Console.Write($"{i + 1}".PadLeft(3) + " "); // Цифры сбоку
                Console.ResetColor();

                for (int j = 0; j < 10; j++) // j - это номер столбца (X)
                {
                    CellState state = field.Grid[i, j];
                    switch (state)
                    {
                        case CellState.Hit:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        case CellState.Dead:
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                    }
                    Console.Write(DrawCell(state));
                    Console.ResetColor();
                }

                // --- Часть 2: Рисуем i-ю строку КАРТЫ ВЕРОЯТНОСТЕЙ ---
                Console.Write("     "); // Отступ между полями

                for (int j = 0; j < 10; j++)
                {
                    double prob = densityMap[i, j];
                    if (prob > 0)
                    {
                        if (prob >= maxProbability && maxProbability > 0)
                            Console.BackgroundColor = ConsoleColor.DarkRed; // Самую вероятную клетку выделяем фоном
                        else if (prob > maxProbability * 0.66)
                            Console.ForegroundColor = ConsoleColor.Red;
                        else if (prob > maxProbability * 0.33)
                            Console.ForegroundColor = ConsoleColor.Yellow;
                        else
                            Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                    }

                    Console.Write(prob.ToString("F0").PadLeft(3));
                    Console.ResetColor();
                }

                Console.WriteLine();
            }

            Console.WriteLine("========================================================================");

            Console.WriteLine("Введите ход: ");
            try
            {
                Coordinate turn = ParseInputToCord(Console.ReadLine());
                Console.WriteLine("Введите результат: ");
                string result = Console.ReadLine();
                string normalizedResult = result.ToLower().Trim();
                CellState tempState = CellState.Empty;
                switch (normalizedResult)
                {
                    // --- Группа "Промах" ---
                    case "1":
                    case "м":
                    case "мимо":
                    case "m":
                    case "miss":
                        tempState = CellState.Miss;
                        break;

                    // --- Группа "Ранил" ---
                    case "2":
                    case "р":
                    case "ранил":
                    case "п":
                    case "попал":
                    case "h":
                    case "hit":

                        tempState = CellState.Hit;
                        break;

                    // --- Группа "Убил" ---
                    case "3":
                    case "у":
                    case "убил":
                    case "к":
                    case "kill":

                        tempState = CellState.Dead;
                        int defeatedShipLength = ProceedKilledShip(field, turn);
                        Ship shipToRemove = remainingShips.FirstOrDefault(ship => ship.Length == defeatedShipLength);
                        if (shipToRemove != null)
                        {
                            remainingShips.Remove(shipToRemove);
                            Console.WriteLine($"Корабль длиной {defeatedShipLength} удален из списка оставшихся.");
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: корабль длиной {defeatedShipLength} не найден в списке.");
                        }
                        break;
                    default:
                        System.Console.WriteLine("Неверный формат. Список того, что можно ввести:\nПромах:\n1; м; мимо; m; miss\nРанил:\n2; р; ранил; п; попал; h; hit; \nУбил:\n3; у; убил; k; kill");
                        break;
                }
                field.UpdateCell(turn.X, turn.Y, tempState);
            }
            catch (System.Exception)
            {
                System.Console.WriteLine("Неверный формат. Введите координаты, например: B7");
            }
        }
    }
    
    /// <summary>
    /// Рисует клетку поля по координате
    /// </summary>
    /// <param name="state">Переменная состояния клетки (CellState)</param>
    /// <returns>Возвращает строку, содержащую символ, предназначенный для отрисовки клетки (" . ", " * ", " X ", " # ")</returns>
    /// <exception cref="ArgumentOutOfRangeException">Такого состояния клетки нет</exception>
    public static string DrawCell(CellState state)
    {
        switch (state)
        {
            case CellState.Empty:
                return " . ";
            case CellState.Miss:
                return " * ";
            case CellState.Hit:
                return " X ";
            case CellState.Dead:
                return " # ";
            default:
                throw new ArgumentOutOfRangeException(nameof(state), state, null);
        }
    }

    /// <summary>
    /// Парсит ввод пользователя в координаты
    /// </summary>
    /// <param name="input">Строка вида "A1", "Б10"</param>
    /// <returns>Координаты на поле</returns>
    /// <exception cref="FormatException">Неверный формат</exception>
    public static Coordinate ParseInputToCord(string input)
    {
        string normalizedInput = input.ToUpper();
        if (normalizedInput.Length < 2 || normalizedInput.Length > 3)
        {
            System.Console.WriteLine("Неверный формат. Введите координаты, например: B7");
            throw new FormatException("Координата должна содержать от двух до трех символов");
        }

        int numberPart = 1;
        char letterPart;

        letterPart = Convert.ToChar(normalizedInput[0]);

        string str = normalizedInput.Substring(1);
        numberPart = int.Parse(str);

        int x = Array.IndexOf(XLetter, letterPart);
        int y = numberPart - 1;

        if (x == -1) throw new FormatException("Буква должна быть от А до К");
        if (y < 0 || y >= 10) throw new FormatException("Номер от 1 до 10");

        return new Coordinate(x, y);
    }

    /// <summary>
    /// При ходе, который добивает корабль, все остальные раненые клетки корабля (X) становятся убитыми (#)
    /// </summary>
    /// <param name="field">Переменная поля (GameField)</param>
    /// <param name="lastHit">Переменная координаты (Coordinate)</param>
    /// <returns>Возвращает длину корабля (нужно для того, чтобы знать, что такого корабля больше нет на поле и считать карту вероятностей для него не нужно)</returns>
    /// <exception cref="FormatException">Неверный формат</exception>
    private static int ProceedKilledShip(GameField field, Coordinate lastHit)
    {
        List<Coordinate> shipParts = new List<Coordinate>();
        shipParts.Add(lastHit);
        for (int x = lastHit.X + 1; x < 10; x++)
        {
            if (field.Grid[lastHit.Y, x] == CellState.Hit)
            {
                shipParts.Add(new Coordinate(x, lastHit.Y));
            }
            else
            {
                break;
            }
        }

        for (int x = lastHit.X - 1; x >= 0; x--)
        {
            if (field.Grid[lastHit.Y, x] == CellState.Hit)
            {
                shipParts.Add(new Coordinate(x, lastHit.Y));
            }
            else
            {
                break;
            }
        }

        if (shipParts.Count == 1)
        {
            for (int y = lastHit.Y + 1; y < 10; y++)
            {
                if (field.Grid[y, lastHit.X] == CellState.Hit)
                {
                    shipParts.Add(new Coordinate(lastHit.X, y));
                }
                else
                {
                    break;
                }
            }

            for (int y = lastHit.Y - 1; y >= 0; y--)
            {
                if (field.Grid[y, lastHit.X] == CellState.Hit)
                {
                    shipParts.Add(new Coordinate(lastHit.X, y));
                }
                else
                {
                    break;
                }
            }
        }
        foreach (var part in shipParts)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int neighborY = part.Y + dy;
                    int neighborX = part.X + dx;

                    if (neighborY >= 0 && neighborY < 10 && neighborX >= 0 && neighborX < 10)
                    {
                        if (field.Grid[neighborY, neighborX] == CellState.Empty)
                        {
                            field.UpdateCell(neighborX, neighborY, CellState.Miss);
                        }
                    }
                }
            }
        }

        foreach (var part in shipParts)
        {
            field.UpdateCell(part.X, part.Y, CellState.Dead);
        }

        return shipParts.Count();

    }
}
