using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;
using Microsoft.Extensions.DependencyInjection;


class Program
{
    static async Task Main(string[] args)
    {
        List<DeviceOptions> amps = new ();
       
        for(int i = 1; i < 13; i++)
        {
            amps.Add(new DeviceOptions($"{i}", $"172.16.0.10{i}", User: "admin", Password: "rest"));
        }



        var services = new ServiceCollection();
        services.AddSingleton(new DeviceRegistry(amps));

        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<DeviceRegistry>();

        for(int i = 1; i < 13; i++)
        {
            for (int j = 1; j < 5; j++)
            {
                await registry.Get($"{i}").SetMute(j, true);
            }
        }

        /*await registry.Get("main-left").SetGain(1, 0.0);
        await registry.Get("main-left").SetGain(3, 0.0);*/
        
        //var left = registry.Get("main-left");

        /*foreach (var ch in await left.GetAllAsync())
            Console.WriteLine($"Ch{ch.Index}: mute={ch.Mute}, gain={ch.Gain} dB");*/

        foreach (var name in registry.Names)
        {
            Console.WriteLine($"--- {name} ---");
            foreach (var ch in await registry.Get(name).GetAllAsync())
            Console.WriteLine($"Ch{ch.Index}: mute={ch.Mute}, gain={ch.Gain} dB");
        }

        //13 усилителей 4 параметра и 4 строки значений под ними
        //рисуем 5 колонок и 10 строк включаая начальную с адресами
        int numberOfAmp = 100;
        
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         .{numberOfAmp}         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         Gain         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         .xxx         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         Dely         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         xxxx         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         Polr         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         .xxx         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         Inpt         ]");
                numberOfAmp++;
        }
        System.Console.WriteLine("\n");
        for(int j = 0; j < 5; j++)
        {
                System.Console.Write($"[         xxxx         ]");
                numberOfAmp++;
        }
    }
}

/*
for(int i = 0; i < 14; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                
            }
        }
        System.Console.Write($"[         .109         ]");System.Console.Write($"[         .113         ]");System.Console.Write($"[         .113         ]");System.Console.Write($"[         .113         ]");System.Console.WriteLine($"[         .113         ]");
        System.Console.WriteLine($"[         xxxx         ]");System.Console.WriteLine($"[         xxxx         ]");
        System.Console.WriteLine($"[         Gain         ]");
        System.Console.WriteLine($"[         xxxx         ]");
        System.Console.WriteLine($"[         Dely         ]");
        System.Console.WriteLine($"[         xxxx         ]");
        System.Console.WriteLine($"[         Polr         ]");
        System.Console.WriteLine($"[         xxxx         ]");
        System.Console.WriteLine($"[         Inpt         ]");
        System.Console.WriteLine($"[         xxxx         ]");
        */
