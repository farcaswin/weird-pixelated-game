using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Enemy
    {
        public Point Position {  get; private set; }
        private readonly List<Point> _path;
        private int _index;

        public Enemy(IEnumerable<Point> points)
        {
            _path = points?.ToList() ?? throw new ArgumentNullException(nameof(points));
            if (_path.Count == 0)
                throw new ArgumentException("Path must contain at least one point.", nameof(points));

            _index = 0;
            Position = _path[_index];
        }

        public void MoveNext()
        {
            _index = (_index + 1) % _path.Count;
            Position = _path[_index];
        }
    }
}
