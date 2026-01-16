using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentSystem
{
    public class Node<T> where T : IComparable<T>
    {
        public T Data { get; set; }
        public Node<T> LeftNode { get; set; }
        public Node<T> RightNode { get; set; }
    }

}
