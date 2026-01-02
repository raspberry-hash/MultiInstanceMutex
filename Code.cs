using System;
using System.Threading;

class Program
{
    static void Main()
    {
        const string mutexName = "ROBLOX_singletonMutex";
        Console.WriteLine("Attempting to create mutex: " + mutexName);
        bool created;
        using Mutex mutex = new Mutex(true, mutexName, out created);
        if (!created)
        {
            Console.WriteLine("Another instance is already running. Exiting.");
            Thread.Sleep(2000);
            return;
        } else
        {
            Console.WriteLine("Mutex created successfully. This is the only instance running.");
        }
        Thread.Sleep(Timeout.Infinite);
    }
}
