using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Part3
{
    class LinkedList 
    {
        private Node head;
        private Node tail;
        private Node Max;
        private Node Min;
        
        public LinkedList()
        {
            head = tail = Max = Min = null;
        }
        //הוספת ערך מספרי כצומת לראש הרשימה
        public void Prepend(int num)
        {
            Node newNode = new Node(num,null);
            if (head == null)
            {
                head = tail = Max = Min = newNode;
                return;
            }
            newNode.SetNext(head);
            head = newNode;
            UpdateMax();
            UpdateMin();
        }
        //הסרת הצומת מסוף הרשימה והחזרת הערך המספרי שבו
        public int Pop()
        {
            Node ptr1 = head;
            Node ptr2 = head.GetNext();
            if (head == null)
            {
                throw new InvalidOperationException("List is empty");
            }
            if (head == tail)
            {
                int val = head.GetValue();
                head = tail = null;
                return val;
            }
            while (ptr2.GetNext() != null)
            {
                ptr1 = ptr1.GetNext();
                ptr2 = ptr2.GetNext();
            }
            ptr1.SetNext(null);
            tail = ptr1;
            UpdateMax();
            UpdateMin();
            return ptr2.GetValue();
        }
        //הוספת ערך מספרי כצומת לסוף הרשימה 
        public void Append(int value)
        {
            Node newNode = new Node(value, null);
            if (head == null)
            {
                head = tail = Max = Min = newNode;
                return;
            }
            tail.SetNext(newNode);
            tail = newNode;
            UpdateMax();
            UpdateMin();
        }
        //הסרת הצומת מראש הרשימה והחזרת הערך המספרי שבו
        public int Unqueue()
        {
            Node node = head;
            head.SetNext(head.GetNext().GetNext());
            UpdateMax();
            UpdateMin();
            return node.GetValue();
        }
        //החזרת כל המספרים ברשימה באמצעות IEnumerable
        public IEnumerable<int> ToList()
        {
            Node ptr = head;
            while (ptr != null)
            {
                yield return ptr.GetValue();
                ptr = ptr.GetNext();
            }
        }

        //אם הרשימה מעגלית או לא
        public bool IsCircular()
        {
            Node slow = head;
            Node fast = head;
            while (fast != null && fast.GetNext() != null)
            {
                slow = slow.GetNext();
                fast = fast.GetNext().GetNext();
                if (slow == fast)
                {
                    return true;
                }
            }
            return false;
        }
        //מיון הרשימה מהקטן לגדול
        public void Sort()
        {
            if (head == null || head.GetNext() == null)
            {
                return;
            }
            bool swapped;
            do
            {
                swapped = false;
                Node current = head;
                while (current.GetNext() != null)
                {
                    if (current.GetValue() > current.GetNext().GetValue())
                    {
                        int temp = current.GetValue();
                        current.SetValue(current.GetNext().GetValue());
                        current.GetNext().SetValue(temp);
                        swapped = true;
                    }
                    current = current.GetNext();
                }
            } while (swapped);
        }

        //פונקציה לעדכון Max
        public void UpdateMax()
        {
            Node searchMax = head;
            Max = head;
            while (searchMax != null)
            {
                if (searchMax.GetValue() > Max.GetValue())
                    Max = searchMax;
                searchMax = searchMax.GetNext();
            }
        }
        //פונקציה לעדכון Min
        public void UpdateMin()
        {
            Node searchMin = head;
            Min = head;
            while (searchMin != null)
            {
                if (searchMin.GetValue() < Min.GetValue())
                    Min = searchMin;
                searchMin = searchMin.GetNext();
            }
        }

        //החזרת הצומת עם הערך המקסימלי
        public Node GetMax()
        {
            return Max;
        }
        //החזרת הצומת עם הערך המינימלי
        public Node GetMin()
        {
            return Min;
        }
    }
}
