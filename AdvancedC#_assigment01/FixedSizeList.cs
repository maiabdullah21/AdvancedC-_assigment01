using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC__assigment01
{
    public class FixedSizeList<T>
    {
        private T[] items;     
        private int count;     
        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be > 0.");
            }

            items = new T[capacity];
            count = 0;
        }

        public void Add(T item)
        {
            if (count >= items.Length)
            {
                throw new InvalidOperationException("List is full :(");
            }

            items[count] = item;
            count++;
        }
        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException("Invalid!! Index is out of the current list size scoop");
            }

            return items[index];
        }


        public int Count => count;
        public int Capacity => items.Length;
    }


}
