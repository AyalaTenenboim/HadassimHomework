using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Part3
{
    class Program
    {
        static void Main(string[] args)
        {
            LinkedList list = new LinkedList();
            Node node = new Node(5, null);
            Node node1 = new Node(10, null);
            Node node2 = new Node(3, null);
            list.Prepend(node1.GetValue());
            list.Prepend(node.GetValue());
            list.Append(node2.GetValue());
            Console.WriteLine("Max: " + list.GetMax().GetValue());
            Console.WriteLine("Min: " + list.GetMin().GetValue());
            Console.WriteLine(list.Pop());
            Console.WriteLine(list.Unqueue());
            Console.WriteLine(list.IsCircular());
            list.Sort();    
        }
    }
}
