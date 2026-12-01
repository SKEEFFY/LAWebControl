using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;
using Microsoft.Extensions.DependencyInjection;


class Program
{
    static async Task Main(string[] args)
    {
        /*List<DeviceOptions> amps = new ();
       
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

        foreach (var name in registry.Names)
        {
            Console.WriteLine($"--- {name} ---");
            foreach (var ch in await registry.Get(name).GetAllAsync())
            Console.WriteLine($"Ch{ch.Index}: mute={ch.Mute}, gain={ch.Gain} dB");
        }*/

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

    /*
        static void Main(string[] args)
    {
        // Simulate device value getters - replace these with actual method calls
        Func<int, double> GetDelay = (int deviceId) => deviceId * 0.1;  // Returns double
        Func<int, bool> GetPolar = (int deviceId) => deviceId % 2 == 0;   // Returns bool
        Func<int, string> GetInpt = (int deviceId) => { 
            char[] channels = {'A', 'B', 'C', 'D'};
            return channels[deviceId % 4].ToString(); 
        };   // Returns string "A", "B", "C", or "D"

        // Set culture to ensure dot as decimal separator
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        // Display 5 columns with device information in the specified format
        // First row: Device addresses
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            int deviceId = 100 + deviceIndex;
            System.Console.Write($"[         .{deviceId}         ]");
        }
        System.Console.WriteLine();
        
        // Second row: Gain headers
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            System.Console.Write($"[         Gain         ]");
        }
        System.Console.WriteLine();
        
        // Third row: Gain values (formatted)
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            int deviceId = 100 + deviceIndex;
            double gainValue = deviceId * 0.5; // Simulate gain value
            string formattedGain = gainValue.ToString("F3", CultureInfo.InvariantCulture).PadLeft(8);
            System.Console.Write($"[         {formattedGain}         ]");
        }
        System.Console.WriteLine();
        
        // Fourth row: Dely headers
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            System.Console.Write($"[         Dely         ]");
        }
        System.Console.WriteLine();
        
        // Fifth row: Delay values (xxxx - double)
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            int deviceId = 100 + deviceIndex;
            double delayValue = GetDelay(deviceId);
            string formattedDelay = delayValue.ToString("F3", CultureInfo.InvariantCulture).PadLeft(8);
            System.Console.Write($"[         {formattedDelay}         ]");
        }
        System.Console.WriteLine();
        
        // Sixth row: Polr headers
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            System.Console.Write($"[         Polr         ]");
        }
        System.Console.WriteLine();
        
        // Seventh row: Polarization values (xxxx - bool)
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            int deviceId = 100 + deviceIndex;
            bool polarValue = GetPolar(deviceId);
            string formattedPolar = polarValue.ToString().PadLeft(8);
            System.Console.Write($"[         {formattedPolar}         ]");
        }
        System.Console.WriteLine();
        
        // Eighth row: Inpt headers
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            System.Console.Write($"[         Inpt         ]");
        }
        System.Console.WriteLine();
        
        // Ninth row: Input values (xxxx - string)
        for(int deviceIndex = 0; deviceIndex < 5; deviceIndex++)
        {
            int deviceId = 100 + deviceIndex;
            string inputValue = GetInpt(deviceId);
            System.Console.Write($"[         {inputValue}         ]");
        }
        System.Console.WriteLine();
    }
    */
}
