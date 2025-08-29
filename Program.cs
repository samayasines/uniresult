using System;
using System.Collections.Generic;
using System.Linq;

namespace uni_system
{
    internal class Program
    {
        public class student
        {
            public string name { get; set; }
            public int age { get; set; }
            public string id { get; set; }
            public int year { get; set; }
            public double grade { get; set; }
            public student(string name, int age, string id, int year, double grade)
            {
                this.name = name;
                this.age = age;
                this.id = id;
                this.year = year;
                this.grade = grade;

            }
            public void display()
            {
                Console.WriteLine($" name:{name} \n age:{age} \n id:{id} \n year:{year} \n grade:{grade}");
            }
        }

        public class node
        {
            public student data;
            public node next;
            public node(student data)
            {
                this.data = data;
                this.next = null;
            }
        }

        public class linkedlist
        {
            public Stack<student> studentStack = new Stack<student>();

            public node head;
            public linkedlist()
            {
                head = null;
            }

            public void insert(student data)
            {
                node newnode = new node(data);
                if (head == null)
                    head = newnode;
                else
                {
                    node temp = head;
                    while (temp.next != null)
                        temp = temp.next;
                    temp.next = newnode;
                }


                studentStack.Push(data);
            }



            public void display()
            {
                node temp = head;
                while (temp != null)
                {
                    temp.data.display();

                    temp = temp.next;
                }
            }

            /* 
             ****** ده كان بيقارن ال  ref ل ال  object*******
               public void delete(student data)  
                  {
                      node curr = head;
                      node prev = null;
                      if (curr != null && curr.data == data)
                      {
                          head = curr.next;
                          return;
                      }
                      while (curr != null && curr.data != data)
                      {
                          prev = curr;
                          curr = curr.next;
                      }
                      if (curr == null) return;
                      prev.next = curr.next;
                  }*/



            public void delete(string id)
            {
                Stack<student> tempStack = new Stack<student>();

                while (studentStack.Count > 0)
                {
                    student top = studentStack.Pop();
                    if (top.id == id)
                        break;
                    tempStack.Push(top);
                }

                while (tempStack.Count > 0)
                    studentStack.Push(tempStack.Pop());
            }
            public void deleteFromList(string id)
            {
                node curr = head;
                node prev = null;

                while (curr != null)
                {
                    if (curr.data.id == id)
                    {
                        if (prev == null)
                            head = curr.next;
                        else
                            prev.next = curr.next;
                        break;
                    }
                    prev = curr;
                    curr = curr.next;
                }
            }
            student s;
            public void sorttop10()
            {
                List<double> grades1 = new List<double>();
                List<double> grades2 = new List<double>();
                List<double> grades3 = new List<double>();
                List<double> grades4 = new List<double>();
                node temp = head;
                while (temp != null)
                {
                    if (temp.data.year == 1)
                    {
                        grades1.Add(temp.data.grade);
                    }
                    else if (temp.data.year == 2)
                    {
                        grades2.Add(temp.data.grade);
                    }
                    else if (temp.data.year == 3)
                    {
                        grades3.Add(temp.data.grade);
                    }
                    else if (temp.data.year == 4)
                    {
                        grades4.Add(temp.data.grade);
                    }

                    temp = temp.next;
                }


                grades1 = grades1.OrderByDescending(x => x).ToList();

                grades2 = grades2.OrderByDescending(x => x).ToList();

                grades3 = grades3.OrderByDescending(x => x).ToList();
                grades4 = grades4.OrderByDescending(x => x).ToList();
                Console.WriteLine("Top 10 - Year 1:");
                foreach (var g in grades1.Take(10))
                    Console.WriteLine(g);

                Console.WriteLine("Top 10 - Year 2:");
                foreach (var g in grades2.Take(10))
                {
                    Console.WriteLine(g);
                }

                Console.WriteLine("Top 10 - Year 3:");
                foreach (var g in grades3.Take(10))
                {
                    Console.WriteLine(g);
                }

                Console.WriteLine("Top 10 - Year 4:");
                foreach (var g in grades4.Take(10))
                {
                    Console.WriteLine(g);
                }
            }










            /*  public void search(string name)
              {
                  node curr = head;
                  while (curr != null)
                  {
                      if (curr.data == name)
                      {
                          Console.WriteLine("Found");
                          return;
                      }
                      curr = curr.next;
                  }
                  Console.WriteLine("Not Found");
              }*/




            public class NODE2
            {
                public int ITEM;
                public NODE2 left, right;

                public NODE2(int item)
                {
                    ITEM = item;
                    left = null;
                    right = null;

                }
            }

            class binarysearchtree
            {
                public NODE2 root;
                public binarysearchtree()
                {
                    root = null;
                }

                public NODE2 Insert(NODE2 node, int grade)
                {
                    if (node == null) return new NODE2(grade);

                    if (grade < node.ITEM)
                        node.left = Insert(node.left, grade);
                    else
                        node.right = Insert(node.right, grade);

                    return node;

                }


                public bool Search(NODE2 root, int grade)
                {
                    if (root == null)
                        return false;
                    if (root.ITEM == grade)
                        return true;
                    else if (grade < root.ITEM)
                        return Search(root.left, grade);
                    else
                        return Search(root.right, grade);



                }
                public NODE2 Delete(NODE2 root, int grade)
                {
                    if (root == null)
                        return root;

                    if (grade < root.ITEM)
                    {
                        root.left = Delete(root.left, grade);
                    }
                    else if (grade > root.ITEM)
                    {
                        root.right = Delete(root.right, grade);
                    }
                    else
                    {
                        if (root.left == null)
                            return root.right;
                        else if (root.right == null)
                            return root.left;

                        NODE2 temp = FindMin(root.right);

                        root.ITEM = temp.ITEM;

                        root.right = Delete(root.right, temp.ITEM);
                    }

                    return root;
                }

                private NODE2 FindMin(NODE2 node)
                {
                    NODE2 current = node;
                    while (current.left != null)
                    {
                        current = current.left;
                    }

                    return current;
                }

                static void Main(string[] args)
                {
                    linkedlist list = new linkedlist();
                    list.insert(new student("sama", 19, "10000", 2, 90.5));
                    list.insert(new student("nada", 23, "100002", 4, 85.09));
                    list.insert(new student("yaseen", 19, "100009", 2, 80.0));
                    list.insert(new student("shahd", 19, "10007", 2, 84.0));
                    list.insert(new student("engi", 20, "24556", 3, 96.0));
                    list.insert(new student("nora", 20, "9990", 2, 87.0));
                    list.insert(new student("asmaa", 19, "78899", 2, 78.0));
                    list.insert(new student("fatm", 19, "765443", 1, 89.0));
                    list.insert(new student("doha", 22, "967890", 4, 93.0));
                    list.insert(new student("dina", 23, "10098", 2, 86.0));
                    list.insert(new student("talia", 20, "11999", 3, 94.0));
                    list.insert(new student("mona", 21, "66688", 1, 84.0));
                    Console.WriteLine("All Students:");
                    list.display();
                    list.deleteFromList("3");
                    list.delete("3");
                    list.display();
                    list.sorttop10();

                }


            }
        }
    }
}
