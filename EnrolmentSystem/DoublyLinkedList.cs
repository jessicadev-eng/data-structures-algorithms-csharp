using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public  class DoublyLinkedList<T> : ICollection<T>
    {
        public DoublyLinkedListNode<T> Head
        {
            get;
            private set;
        }
        public DoublyLinkedListNode<T> Tail
        {
            get;
            private set;
        }

        public int Count
        {
            get;
            private set;
        }

        public void AddFirst(T value)
        {
            AddFirst(new DoublyLinkedListNode<T>(value));
        }

        public void AddFirst(DoublyLinkedListNode<T> node)
        {
            //Save off the head node so we do not lose it
            DoublyLinkedListNode<T> temp = Head;

            //Point head to the new node
            Head = node;

            //Insert the rest of the list behind the head
            Head.Next = temp;

            if (Count == 0)
            {
                //if the list was empty then HEad and Tail should
                //both point to the new node.
                Tail = Head;
            }
            else
            {
                //Before: Head ---------> 5 <-> 7 -> null
                //After Head -> 3 <-> 5 <->7 -> nu;;
                //temp.Previous was null
                temp.Previous = Head;
            }
            Count++;
        }

        public void AddLast(T value)
        {
            AddLast(new DoublyLinkedListNode<T>(value));
        }

        public void AddLast(DoublyLinkedListNode<T> node)
        {
            //case when no nodes, we add the first node
            //which is both HEad and Tail 

            if (Count == 0)
            {
                Head = node;
            }
            else
            {
                Tail.Next = node;
                node.Previous = Tail;
            }
            Tail = node;
            Count++;
        }

        public void RemoveFirst()
        {
            if (Count != 0)
            {
                //Before: Head -> 3 <->5
                //After:  Head ------5

                //Head ->3 -> null
                //Head ---------> null
                Head = Head.Next;
                Count--;

                if (Count == 0)
                {
                    Tail = null;
                }
                else
                {
                    //5 Previous was 3, now null
                    Head.Previous = null;
                }
            }
        }

        public void RemoveLast()
        {
            if (Count != 0)
            {
                if (Count == 1)
                {
                    Head = null;
                    Tail = null;
                }
                else
                {
                    //Before: Head -->3 --> 5 --> 7
                    //        Tail = 7
                    //After: Head -->3 -->5 -->null
                    //        Tail = 5

                    //Null ouut 5's Next Pointer
                    Tail.Previous.Next = null;
                    Tail = Tail.Previous;
                }
                Count--;
            }
        }

        public void Add(T item)
        {
            AddFirst(item);
        }
        public bool Contains(T item)
        {
            DoublyLinkedListNode<T> current = Head;
            while (current != null)
            {
                //Head -> 3 -> 5 -> 7
                //Value = 5
                if (current.Value.Equals(item))
                {
                    return true;
                }
                current = current.Next;
            }
            return false;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            DoublyLinkedListNode<T> current = Head;
            while (current != null)
            {
                array[arrayIndex++] = current.Value;
                current = current.Next;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        public bool Remove(T item)
        {
            DoublyLinkedListNode<T> previous = null;
            DoublyLinkedListNode<T> current = Head;

            //scenarios
            //1. Empty list, current = null, do nothing and return false
            //2.Single node, then previous == null
            //3. many nodes
            //      a:node to remove is the first node
            //      b:node to remove is in the midlle last node
            while (current != null) //while we have a node to remove
            {
                if (current.Value.Equals(item))
                {
                    //3b: if it is a node in the midlle or end
                    if (previous != null)
                    {
                        //Eg before: Head -> 3 -> 5 -> null
                        //    after: Head -3 -------> null

                        previous.Next = current.Next;
                        //if it was ar the end, update the tail
                        if (current.Next == null)
                        {
                            Tail = previous;
                        }
                        else
                        {
                            //remove 5
                            //before: HEad ->3 <->5 <-> 7 -> null
                            //after: Head -> <->7 -> nuull
                            current.Next.Previous = previous;
                        }
                        Count--;
                    }
                    else
                    {
                        //case 2 or 3a
                        RemoveFirst();
                    }
                    return true; // we have removed a node
                }
                previous = current;
                current = current.Next;
            }
            return false; // no nodes to remove
        }

        public IEnumerator<T> GetEnumerator()
        {
            DoublyLinkedListNode<T> current = Head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }

        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Clear()
        {
            Head = null;
            Tail = null;
            Count = 0;
        }



    }
}
