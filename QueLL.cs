using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6._3
{
    class Customer
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public Customer (string name, string phoneNumber)
        {
            Name = name;
            PhoneNumber = phoneNumber;
        }
    }

    internal class Node
    {
        public Customer Data { get; set; }
        public Node next;
        public Node (string name, string phoneNumber)
        {
            this.Data = new Customer("Customer name:" + name, "Phone number:" + phoneNumber);
            this.next = null;
        }
    }
    internal class QueLL
    {
        Node front;
        Node rear;
        int size;
        public QueLL()
        {
            front = rear = null;
            size = 0;
        }
        public bool IsEmpty()
        {
            return size == 0;
        }
        public void Enqueue(string name, string phoneNumber)
        {
            Node newNode = new Node(name, phoneNumber);
            if (IsEmpty())
            {
                front = newNode;
                rear = newNode;
            }
            else
            {
                rear.next = newNode;
                rear = newNode;
            }
            size++;
        }
        public string Dequeue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Queue is empty");
                return null;
            }
            string customerInfo = front.Data.Name + ", " + front.Data.PhoneNumber;
            front = front.next;
            size--;
            if (size == 0)
            {
                rear = null;
            }
            return customerInfo;
        }
    }
}
