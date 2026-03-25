using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmizationDatastruct
{
    public class Queue
    {
        Item? head;
        Item? tail;
        Item? actual;

        public Queue()
        {
            Init();
        }

        public void Init() 
        {
            head = null;
            tail = null;
            actual = null;
        }

        public bool IsEmpty()
        {
            return head == null && tail == null && actual == null;
        }

        public int? Get()
        {
            if (!IsEmpty() || actual == null)
            {
                return null;
            }

            return actual.val;
        }

        public void ToLeft()
        {
            if (!IsEmpty())
            {
                if (actual == head)
                {
                    actual = tail;
                }

                actual = actual.prev;
            }
        }

        public void ToRight()
        {
            if (!IsEmpty())
            {
                if (actual == tail)
                {
                    actual = head;
                }

                actual = actual.next;
            }
        }

        public void InsertLeft(int input)
        {
            Item insertedItem = new Item(input);

            if (!IsEmpty())
            {
                if (actual == head)
                {
                    actual.prev = insertedItem;
                    insertedItem.next = actual;
                    head = insertedItem;
                }
                else
                {
                    Item previousLeftItem = actual.prev;

                    insertedItem.prev = previousLeftItem;
                    insertedItem.next = actual;

                    previousLeftItem.next = insertedItem;
                    actual.prev = insertedItem;
                }
            }
            else
            {
                head = actual = tail = insertedItem;
            }
        }

        public void InsertRight(int input)
        {
            Item insertedItem = new Item(input);

            if (!IsEmpty())
            {
                if (actual == tail)
                {
                    actual.next = insertedItem;
                    tail = insertedItem;
                }
                else
                {
                    Item previousRightItem = actual.next;

                    insertedItem.next = previousRightItem;
                    insertedItem.prev = actual;

                    previousRightItem.prev = insertedItem;
                    actual.next = insertedItem;
                }
            }
            else
            {
                head = actual = tail = insertedItem;
            }
        }

        public void InsertHead (int input)
        {
            Item insertedItem = new Item(input);

            if (!IsEmpty())
            {
                head.prev = insertedItem;
                insertedItem.next = head;
                head = insertedItem;
            }
            else
            {
                head = actual = tail = insertedItem;
            }
        }

        public void InsertTail(int input)
        {
            Item insertedItem = new Item(input);

            if (!IsEmpty())
            {
                tail.next = insertedItem;
                insertedItem.prev = tail;
                tail = insertedItem;
            }
            else
            {
                head = actual = tail = insertedItem;
            }
        }

        public void Remove()
        {
            if (!IsEmpty())
            {
                if (head == tail)
                {
                    Init();
                }
                else if (actual == head)
                {
                    RemoveHead();
                }
                else if (actual == tail)
                {
                    RemoveTail();
                }
                else
                {
                    Item next = actual.next;
                    Item prev = actual.prev;

                    actual = prev;

                    prev.next = next;
                    next.prev = prev;
                }
            }
        }

        public void RemoveHead()
        {
            if (!IsEmpty())
            {
                if (head == tail)
                {
                    Init();
                }
                else
                {
                    actual = actual == head ? head.next : actual;
                    Item next = head.next;
                    head = next;
                    actual = next;
                    next.prev = null;
                }
            }
        }

        public void RemoveTail()
        {
            if (!IsEmpty())
            {
                if (head == tail)
                {
                    Init();
                }
                else
                {
                    actual = actual == tail ? tail.prev : actual;
                    Item prev = tail.prev;
                    tail = prev;
                    actual = prev;
                    prev.next = null;
                }
            }
        }

        public void ToHead()
        {
            if (!IsEmpty())
            {
                actual = head;
            }
        }

        public void ToTail()
        {
            if (!IsEmpty())
            {
                actual = tail;
            }
        }

        public void WriteAll ()
        {
            Item item = head;
            Console.Write(head.val + " ");

            while (item.next != null)
            {
                item = item.next;
                Console.Write(item.val + " ");
            }
        }
    }

    public class Item
    {
        public Item? next;
        public Item? prev;
        public int val;

        public Item(int value) 
        {
            val = value;
        }
    }
}
