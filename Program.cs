using System.Runtime.CompilerServices;
using System.Security.Authentication.ExtendedProtection;

class Program
{
    static async Task Main(string[] args)
    {
        /*System.Console.WriteLine("Enter ip");
        string ip = Console.ReadLine();
        System.Console.WriteLine("Enter username");
        string user = Console.ReadLine();
        System.Console.WriteLine("Enter password");
        string password = Console.ReadLine();
        System.Console.WriteLine("Enter channel number 1-4");
        int channel = int.Parse(Console.ReadLine());

        using Mute mute = new Mute(ip, user, password, channel);*/
        using Mute mute2 = new Mute("172.16.0.113", "admin", "rest", 4); // последний кол-во каналов

        Console.WriteLine($"Ch1 mute: {await mute2.GetMuteAsync(1)}");
        Console.WriteLine($"Ch1 gain: {await mute2.GetGainAsync(1)} dB");

        await mute2.SetGainAsync(1, 0.0);   // сначала gain
        await mute2.SetMuteAsync(1, false);  // потом размьют
        await mute2.SetMuteAsync(2, true);  // потом размьют
        await mute2.SetMuteAsync(3, false);  // потом размьют
        await mute2.SetMuteAsync(4, false);  // потом размьют

        //await mute2.SetMuteAllAsync(true);   // мьют всех выходов
    }
}
