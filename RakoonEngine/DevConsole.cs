using FMOD;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;

public static class DevConsole
{
    static readonly ConcurrentQueue<string> pending = new();
    const string Prompt = "DeveloperKonsole > ";

    static readonly Dictionary<string, Action<string[]>> commands = new(StringComparer.OrdinalIgnoreCase);
    public static void Register(string name, Action<string[]> run) => commands[name] = run;

    public static void Start()
    {
#if DEBUG
        if (Console.IsInputRedirected) return; //no interactive console
        new System.Threading.Thread(ReadLoop) { IsBackground = true }.Start(); //wont block exit
        Console.Write(Prompt);
#endif
    }

    static void ReadLoop()
    {
        string? line;
        while((line = Console.ReadLine()) != null) pending.Enqueue(line); //loads up what was typed into the queue on another thread to be executed
    }

    public static void Update()
    {
        while(pending.TryDequeue(out var line))
        {
            try { Execute(line.Trim()); }
            catch (Exception ex) {  Console.WriteLine($"Error: {ex.Message}"); }
            Console.Write(Prompt);
        }
    }

    static void Execute(string line)
    {
        string[] a = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (a.Length == 0) return; //no sense in parsing an empty message

        switch(a[0].ToLowerInvariant())
        {
            case "pos":
                Console.WriteLine($"{Engine.Player.Position}");
                break;

            default:
                if (commands.TryGetValue(a[0], out var run)) run(a[1..]);
                else Console.WriteLine($"Unknown command '{a[0]}'");
                break;

            case "list":
                foreach (var o in ObjectManager.AllObjects)
                    Console.WriteLine($"#{o.Id} {o.GetType().Name} {o.Position}");
                break;

            case "destroy":
                int id = int.Parse(a[1]);
                foreach(var o in ObjectManager.AllObjects)
                {
                    if (o.Id == id && o != Engine.Player) o.Active = false;
                }
                break;

            case "spawn":
                GameObject? obj = ObjectRegistry.Create(a[1]);
                if(obj == null) { Console.WriteLine($"Unkown Object, types are {string.Join(", ", ObjectRegistry.Names)}"); break; }

                obj.Position = new Vector2(
                        float.Parse(a[2], CultureInfo.InvariantCulture),
                        float.Parse(a[3], CultureInfo.InvariantCulture)
                    );

                using(var doc = JsonDocument.Parse("{}"))
                    obj.LoadFromJson(doc.RootElement);

                ObjectManager.AddObject(obj);
                break;

            case "load":
            case "reload": //both are mostly the same :P
                string path = a[0].ToLowerInvariant() == "reload"
                    ? RoomLoader.CurrentRoom
                    : Path.Combine("assets/levels", a[1]);

                if(!File.Exists(Path.Combine(path, "meta.json"))) { Console.WriteLine("No such room"); break; }

                DialogueManager.Active = null;
                RoomLoader.Load(path, null); //resolved, thank you.
                break;

            case "clear":
                Console.Clear();
                break;

            case "cubon":
                Console.WriteLine(
                    "                \n" +
                    "  ###########   \n" +
                    "  #..       #   \n" +
                    "  #..  #  # #   \n" +
                    "  #..  #  # #   \n" +
                    "  #..  #  # #   \n" +
                    "  #..  #  # #   \n" +
                    "  #..  #  # #   \n" +
                    "  #..       #   \n" +
                    " ##..       ##  \n" +
                    "#  #.       #.# \n" +
                    "#  ##########.# \n" +
                    " ##         ##  \n" +
                    "  ###    ###    \n" +
                    "  # .##  # .##  \n" +
                    "  #   #  #   #  \n"
                    );
                break;

            case "memory":
                var p = Process.GetCurrentProcess();
                Console.WriteLine($"managed {GC.GetTotalMemory(false) / 1048576f:F0} MB | " +
                                  $"private {p.PrivateMemorySize64 / 1048576f:F0} MB | " +
                                  $"working {p.WorkingSet64 / 1048576f:F0} MB");
                break;
        }
    }
}