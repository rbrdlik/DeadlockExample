using System;
using System.Threading;

class Program
{
    static readonly object lockA = new object();
    static readonly object lockB = new object();

    static void Main()
    {
        Thread t1 = new Thread(Thread1Work);
        Thread t2 = new Thread(Thread2Work);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("This will never be written inside the console (because of deadlock).");
    }

    static void Thread1Work()
    {
        lock (lockA)
        {
            Console.WriteLine("Thread 1: locked A");
            Thread.Sleep(100);

            lock (lockB)
            {
                Console.WriteLine("Thread 1: locked B");
            }
        }
    }

    static void Thread2Work()
    {
        lock (lockB)
        {
            Console.WriteLine("Thread 2: locked B");
            Thread.Sleep(100); 

            lock (lockA)
            {
                Console.WriteLine("Thread 2: locked A");
            }
        }
    }
}

