
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("[INFO] Running in CMD mode...");
            string inputPath = args[0];
            RunProcess(inputPath);
            Console.WriteLine("[SUCCESS] Completed. Closing...");
            return;
        }

        Console.WriteLine("Run via CMD: app.exe <folderPath>");
    }

    static void RunProcess(string inputPath)
    {
        string exePath = AppDomain.CurrentDomain.BaseDirectory;
        string logs = Path.Combine(exePath, "Logs");
        string final = Path.Combine(exePath, "Final File");

        Directory.CreateDirectory(logs);
        Directory.CreateDirectory(final);

        string logFile = Path.Combine(logs, "log_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");

        using (StreamWriter sw = new StreamWriter(logFile))
        {
            sw.WriteLine("Action,Details");

            foreach (var file in Directory.GetFiles(inputPath, "*.xlsx"))
            {
                Console.WriteLine("[INFO] Found: " + file);
                sw.WriteLine("Found," + file);
            }

            sw.WriteLine("Process,Completed");
        }
    }
}
