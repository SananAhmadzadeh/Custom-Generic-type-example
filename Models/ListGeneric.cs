using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using GenericExample.MyExceptions;

namespace GenericExample.Models
{
    //List classını Custom yazmaq (Generic olacaq) .
    // Capacity----, Count++++++, Indexer++++ List-in Add()+++++ Find()---- FindAll()-- Remove()++++ RemoveAll(), Foreach()++++ metodları da olacaq.
    public class ListGeneric<T>
    {
        public T[] values;
        private int _count;
        public ListGeneric(int capacity = 4)
        {
            values = new T[capacity];
            _count = 0;
        }

        public void Add(T item)
        {

            if (_count == values.Length)
            {
                Grow();
            }

            values[_count] = item;

            _count++;
        }

        private void Grow()
        {
            int newCapacity = values.Length * 2;
            T[] newArray = new T[newCapacity];

            for (int i = 0; i < values.Length; i++)
            {
                newArray[i] = values[i];
            }

            values = newArray;

        }


        public int Count()
        {
            return _count;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException();
                return values[index];
            }
        }


        public void ForEach()
        {
            foreach (T value in values)
            {
                Console.WriteLine(value);
            }
        }

        public T[] Remove(T[] arr, T value)
        {
            int index = Array.IndexOf(arr, value);

            if (index < 0)
            {
                throw new RemoveValueIsNotFoundException("Silinecek olan deyer tapilmadi"); //oz yaratdigimiz exception
            }


            T[] newArray = new T[arr.Length - 1];

            for (int i = 0; i < newArray.Length; i++)
            {
                if (i == index)
                {
                    continue;
                }

                newArray[i] = arr[i];

            }
            return newArray;
        }
        public T[] RemoveAll(T[] arr, T value)
        {
            int index = Array.IndexOf(arr, value);

            if (index < 0)
            {
                throw new RemoveValueIsNotFoundException("Silinecek olan deyer tapilmadi");
            }


            T[] newArray = new T[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Equals(value))
                {
                    continue;
                }
                Array.Resize(ref newArray, newArray.Length + 1);
                newArray[newArray.Length - 1] = arr[i];
            }
            return newArray;
        }

        public T Find(Predicate<T> predicate, T[] arr)
        {

            for (int i = 0; i < arr.Length; i++)
            {

                if (predicate(arr[i]))
                {
                    return arr[i];
                }
            }
            return default(T);
        }
        public T[] FindAll(Predicate<T> predicate, T[] arr)
        {
            T[] newArr = new T[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (predicate(arr[i]))
                {
                    Array.Resize(ref newArr, newArr.Length + 1);
                    newArr[newArr.Length - 1] = arr[i];
                }
            }
            return newArr;
        }

    }
}

