using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceMissionApp
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // ==========================================
                // 1. READ USER INPUT
                // ==========================================
                Console.Write("Map rows: ");
                int rows = int.Parse(Console.ReadLine());

                Console.Write("Map columns: ");
                int cols = int.Parse(Console.ReadLine());

                // Инициализираме обекта на космическата мрежа (OOP)
                SpaceGrid grid = new SpaceGrid(rows, cols);

                Console.WriteLine("Cosmic map:");
                for (int r = 0; r < rows; r++)
                {
                    string line = Console.ReadLine();
                    string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    grid.LoadRow(r, parts);
                }

                // ==========================================
                // 2. LOGIC (Pathfinding & Sorting)
                // ==========================================
                List<Astronaut> astronauts = grid.FindAstronauts();
                Position stationPos = grid.FindSpaceStation();

                if (stationPos == null)
                {
                    Console.WriteLine("Error: Space Station 'F' not found on the map!");
                    return;
                }

                // Всеки астронавт намира пътя си независимо чрез алгоритъма на Дейкстра
                foreach (var astronaut in astronauts)
                {
                    astronaut.FindShortestPath(grid, stationPos);
                }

                // Сортиране според изискванията: 
                // Първо провалите (lost in space), след това успелите по брой стъпки (възходящо)
                var sortedAstronauts = astronauts.OrderBy(a => a.IsSuccess).ThenBy(a => a.TotalCost).ToList();

                // ==========================================
                // 3. PRINT OUTPUT
                // ==========================================
                Console.WriteLine(); // Празен ред преди резултатите

                foreach (var astronaut in sortedAstronauts)
                {
                    if (!astronaut.IsSuccess)
                    {
                        Console.WriteLine($"Mission failed - Astronaut {astronaut.Name} lost in space!");
                    }
                    else
                    {
                        Console.WriteLine($"Astronaut {astronaut.Name} - Shortest path: {astronaut.TotalCost} steps");
                        grid.PrintMapWithRoute(astronaut.Path);
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }

    // Клас, представляващ координати на картата (OOP)
    public class Position
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public Position(int r, int c) { Row = r; Col = c; }
        public override string ToString() => $"{Row},{Col}";
    }

    // Клас, капсулиращ данните и поведението на астронавта (OOP)
    public class Astronaut
    {
        public string Name { get; private set; }
        public Position StartPosition { get; private set; }
        public List<Position> Path { get; private set; } = new List<Position>();
        public int TotalCost { get; private set; } = 0;
        public bool IsSuccess { get; private set; } = false;

        public Astronaut(string name, int row, int col)
        {
            Name = name;
            StartPosition = new Position(row, col);
        }

        // Използваме алгоритъм на Дейкстра, за да поддържаме и базовия път, и тежестта на боклука 'D'
        public void FindShortestPath(SpaceGrid grid, Position target)
        {
            int rows = grid.Rows;
            int cols = grid.Cols;
            
            int[,] distance = new int[rows, cols];
            Position[,] parent = new Position[rows, cols];
            bool[,] visited = new bool[rows, cols];

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    distance[r, c] = int.MaxValue;

            distance[StartPosition.Row, StartPosition.Col] = 0;

            while (true)
            {
                // Намиране на клетката с най-малка дистанция до момента
                int minDistance = int.MaxValue;
                Position curr = null;

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        if (!visited[r, c] && distance[r, c] < minDistance)
                        {
                            minDistance = distance[r, c];
                            curr = new Position(r, c);
                        }
                    }
                }

                if (curr == null || minDistance == int.MaxValue) break;
                if (curr.Row == target.Row && curr.Col == target.Col) { IsSuccess = true; break; }

                visited[curr.Row, curr.Col] = true;

                // 4 посоки на движение: долу, горе, дясно, ляво
                int[] dRow = { 1, -1, 0, 0 };
                int[] dCol = { 0, 0, 1, -1 };

                for (int i = 0; i < 4; i++)
                {
                    int nRow = curr.Row + dRow[i];
                    int nCol = curr.Col + dCol[i];

                    if (nRow >= 0 && nRow < rows && nCol >= 0 && nCol < cols)
                    {
                        string cellType = grid.GetCell(nRow, nCol);
                        if (cellType == "X" || visited[nRow, nCol]) continue; // Прескачаме астероиди и посетени

                        // Определяне цената на стъпката (Бонус задачата за космически боклук)
                        int stepCost = (cellType == "D") ? 2 : 1; 
                        int newDist = distance[curr.Row, curr.Col] + stepCost;

                        if (newDist < distance[nRow, nCol])
                        {
                            distance[nRow, nCol] = newDist;
                            parent[nRow, nCol] = curr;
                        }
                    }
                }
            }

            if (IsSuccess)
            {
                TotalCost = distance[target.Row, target.Col];
                // Възстановяване на маршрута отзад напред
                Position curr = parent[target.Row, target.Col];
                while (curr != null && (curr.Row != StartPosition.Row || curr.Col != StartPosition.Col))
                {
                    Path.Add(curr);
                    curr = parent[curr.Row, curr.Col];
                }
            }
        }
    }

    // Клас, управляващ космическата карта (OOP)
    public class SpaceGrid
    {
        public int Rows { get; private set; }
        public int Cols { get; private set; }
        private string[,] matrix;

        public SpaceGrid(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            matrix = new string[rows, cols];
        }

        public void LoadRow(int r, string[] tokens)
        {
            for (int c = 0; c < Cols; c++)
            {
                matrix[r, c] = tokens[c];
            }
        }

        public string GetCell(int r, int c) => matrix[r, c];

        public List<Astronaut> FindAstronauts()
        {
            List<Astronaut> list = new List<Astronaut>();
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (matrix[r, c] == "S1" || matrix[r, c] == "S2" || matrix[r, c] == "S3")
                    {
                        list.Add(new Astronaut(matrix[r, c], r, c));
                    }
                }
            }
            return list;
        }

        public Position FindSpaceStation()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (matrix[r, c] == "F") return new Position(r, c);
            return null;
        }

        public void PrintMapWithRoute(List<Position> route)
        {
            // Превръщаме списъка от позиции в бърз сет за търсене на стрингове
            HashSet<string> routeSet = new HashSet<string>(route.Select(p => p.ToString()));

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    string coords = $"{r},{c}";
                    if (routeSet.Contains(coords))
                    {
                        Console.Write("* ");
                    }
                    else
                    {
                        Console.Write(matrix[r, c] + " ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
