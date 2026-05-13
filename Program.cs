namespace Assignment_6._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            QueLL myQue = new QueLL();
            myQue.Enqueue("John Doe", "123-456-7890");
            myQue.Enqueue("Jane Smith", "987-654-3210");
            Console.WriteLine($"Dequeued: {myQue.Dequeue()}");
            Console.WriteLine($"Dequeued: {myQue.Dequeue()}");
        }
    }
}
