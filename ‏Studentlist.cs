// Name: محمد محسن فهمي
// Student ID: 225111786

using System;

namespace Cse111Task1
{
    public class StudentList
    {
        public Student? First { get; private set; }
        public Student? Last { get; private set; }
        public int Count { get; private set; }

        public StudentList()
        {
            First = null;
            Last = null;
            Count = 0;
        }

        public void AddFront(int id)
        {
            Student newStudent = new Student(id);

            if (First == null)
            {
                First = newStudent;
                Last = newStudent;
            }
            else
            {
                newStudent.Next = First;
                First = newStudent;
            }

            Count++;
        }

        public void AddEnd(int id)
        {
            Student newStudent = new Student(id);

            if (First == null)
            {
                First = newStudent;
                Last = newStudent;
            }
            else
            {
                Last!.Next = newStudent;
                Last = newStudent;
            }

            Count++;
        }

        public bool Remove(int id)
        {
            if (First == null)
            {
                return false;
            }

            if (First.Id == id)
            {
                First = First.Next;
                Count--;

                if (First == null)
                {
                    Last = null;
                }

                return true;
            }

            Student current = First;
            while (current.Next != null && current.Next.Id != id)
            {
                current = current.Next;
            }

            if (current.Next == null)
            {
                return false;
            }

            if (current.Next == Last)
            {
                Last = current;
            }

            current.Next = current.Next.Next;
            Count--;
            return true;
        }

        public void Reverse()
        {
            if (First == null || First.Next == null)
            {
                return;
            }

            Student? prev = null;
            Student? current = First;
            Student? next = null;

            Last = First;

            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }

            First = prev;
        }

        public void Print()
        {
            Student? current = First;
            while (current != null)
            {
                Console.Write(current.Id);
                if (current.Next != null)
                {
                    Console.Write(" ");
                }
                current = current.Next;
            }
            Console.WriteLine();
        }
    }
}

