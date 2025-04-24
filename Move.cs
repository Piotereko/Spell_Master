using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace potion_master
{
    public class Move
    {
        public Vial Source { get; }
        public Vial Target { get; }
        public int Amount { get; }

        public Move(Vial source, Vial target, int amount)
        {
            Source = source;
            Target = target;
            Amount = amount;
        }

        public void Undo()
        {
            for (int i = 0; i < Amount; i++)
            {
                /*Color color = Target.Pop();
                Source.Push(color);*/
                Color color = Source.Pop();
                Target.Push(color);

            }
        }
    }
}
