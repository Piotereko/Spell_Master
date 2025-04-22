using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potion_master
{
    public class Vial
    {
        private Stack<Color> segments = new Stack<Color>();
        public int MaxCapacity { get; }

        public bool IsEmpty => segments.Count == 0;
        public bool HasSingleColor => segments.Count > 0 && segments.All(s => s == segments.Peek());

        public Vial(int maxCapacity)
        {
            MaxCapacity = maxCapacity;
        }

        public void Push(Color color)
        {
            if (segments.Count < MaxCapacity)
                segments.Push(color);
        }

        public Color Pop()
        {
            return segments.Pop();
        }

        public Color Peek()
        {
            return segments.Peek();
        }

        public IEnumerable<Color> GetSegments() => segments.Reverse();
    }

}
