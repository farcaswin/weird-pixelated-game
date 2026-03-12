using Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Map
    {
        public Tile[,] Data { get; private set; }
        public List<Room> Rooms { get; private set; }
        public Dictionary<Point, string> Items { get; private set; }

        public int Width => Data.GetLength(0);
        public int Height => Data.GetLength(1);

        public Map(IList<Room> rooms, IDictionary<Point, string> items)
        {
            Rooms = new List<Room>(rooms);
            Items = new Dictionary<Point, string>(items);

            if (rooms.Count == 0)
            {
                Data = new Tile[0, 0];
                return;
            }
            
            int max_x = rooms.Max(r => r.BottomRight.X);
            int max_y = rooms.Max(r => r.BottomRight.Y);
            // int min_x = rooms.Min(r => r.TopLeft.X);
            // int min_y = rooms.Min(r => r.TopLeft.Y);
            
            Data = new Tile[max_x + 1, max_y + 1];

            for (int x = 0; x < max_x; x++)
            {
                for (int y = 0; y < max_y; y++)
                {
                    Data[x, y] = Tile.Floor;
                }
            }

            foreach (var r in rooms)
            {
                for (int x = r.TopLeft.X; x <= r.BottomRight.X; x++)
                {
                    Data[x, r.TopLeft.Y] = Tile.Wall;
                    Data[x, r.BottomRight.Y] = Tile.Wall;
                }
                for (int y = r.TopLeft.Y; y <= r.BottomRight.Y; y++)
                {
                    Data[r.TopLeft.X, y] = Tile.Wall;
                    Data[r.BottomRight.X, y] = Tile.Wall;
                }
                Data[r.Door.X, r.Door.Y] = Tile.Door;
            }
        }

        public List<string> Search(Point position)
        {
            foreach (var r in Rooms)
            {
                if (position.X >= r.TopLeft.X && position.X <= r.BottomRight.X && position.Y >= r.TopLeft.Y &&
                    position.Y <= r.BottomRight.Y)
                {
                    List<string> itemsNames = new List<string>();
                    foreach (var item in Items)
                    {
                        if (item.Key.X >= r.TopLeft.X && item.Key.X <= r.BottomRight.X && item.Key.Y >= r.TopLeft.Y &&
                            item.Key.Y <= r.BottomRight.Y)
                        {
                            itemsNames.Add(item.Value);
                        }
                    }

                    if (itemsNames.Count != 0)
                    {
                        return itemsNames;
                    }
                }
            }
            
            return [];
        }

        public string Interact(Point position)
        {
            // begin task 3
            foreach (var item in Items)
            {
                if (position.X == item.Key.X && position.Y == item.Key.Y)
                {
                    return item.Value;
                }
            }
            
            return string.Empty;
            // end task 3
        }

        public bool InBounds(Point point)
        {
            return point.X>=0 && point.Y>=0 &&
                point.X < Data.GetLength(0) &&
                point.Y < Data.GetLength(1);
        }
    }
}
