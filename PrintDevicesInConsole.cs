using System;
using System.Collections.Generic;

public class PrintDevicesInConsole
{
    private List<string> devices = new List<string> {"Gain", "xxxxc", "Dely", "xxxx", "Polr", ".xxx", "Inpt" };

    public void PrintDevices()
    {
        const int columns = 5;
        for (int i = 0; i < devices.Count; i++)
        {
            if (i % columns == 0 && i != 0)
                Console.WriteLine();
                
            Console.Write($"[{devices[i],-20}]");
        }
        Console.WriteLine();
    }
}