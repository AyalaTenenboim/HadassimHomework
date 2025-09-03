using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Part3
{
    class Node
    {
        private int Value;
        private Node Next;
        public Node() { }
        public Node(int Value, Node Next)
        {
            this.Value = Value;
            this.Next = Next;
        }
        public int GetValue()
        {
            return Value;
        }
        public Node GetNext()
        {
            return Next;
        }
        public void SetValue(int value)
        {
            Value = value;
        }
        public void SetNext(Node next)
        {
            Next = next;
        }
    }
}
