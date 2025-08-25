using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_7_App
{
    internal class BookCollection
    {
        private Book[] collection;

        public BookCollection(Book[] collection)
        {
            this.collection = collection;
        }

        public Book this[int index]
        {
            get
            {
                if (index >= 0 && index < collection.Length)
                {
                    return collection[index];
                }
                else
                {
                    return null;
                }
            }
            set
            {
                if (index >= 0 && index < collection.Length)
                    collection[index] = value;
            }
        }
    }
}
