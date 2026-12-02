using System.Diagnostics;

namespace Publisher
{
    internal class Publisher
    {
        private static string[,] location = {
        {
            @"E:\WEB\justinbentley.dev\justinbentley.dev",
            @"justinbentley.dev.csproj",
            "IISProfile1"
        },{
            @"E:\WEB\jbn.ai\jbn.ai",
            @"jbn.ai.csproj",
            "IISProfile2"
        } 
        };

        public static async Task<int> Main()
        {
            int input = 255;
            string ?readLine;
            bool running = true;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Publisher: \n");

            while (running) {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Select Site or q to quit: \n");

                for (int i = 0; i < location.GetLength(0); i++)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{i + 1}.");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($" {location[i, 0]}");
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                readLine = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                if (int.TryParse(readLine, out int number))
                {
                    input = number - 1;
                    if (input < location.GetLength(0) && input >= 0) {
                        await Publish(input); 
                    } else { 
                        RewriteRed(readLine); 
                    };
                } else
                {
                    if (readLine == "Q" || readLine == "q") { 
                        running = false; 
                    } else { 
                        RewriteRed(readLine); 
                    };
                }
            }
            return 0;
        }
        public static void RewriteRed(string? readLine)
        {
            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(readLine);
        }
        public static async Task<int> Publish(int input)
        {
            int exitCode = 1;

            try
            {
                if (!Directory.Exists(location[input, 0]))
                    throw new DirectoryNotFoundException(location[input, 0]);

                Console.WriteLine($"Publishing {location[input, 0]}...\n");

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    WorkingDirectory = location[input, 0],
                    UseShellExecute = false
                };
                string[] arguments =
                [
                    "publish",
                    $"{location[input, 1]}",
                    "-c", "Release",
                    //"-f", "net10.0",
                    "-r", "win-x64",
                    "--self-contained", "false",
                    $"-p:PublishProfile={location[input, 2]}",
                    "-p:UseMSDeployExe=true",
                    "-p:IsGetPasswordEnabled=true",
                    "--verbosity", "minimal"
                ];
                foreach (string argument in arguments)
                    startInfo.ArgumentList.Add(argument);

                using var process = Process.Start(startInfo)
                    ?? throw new InvalidOperationException(
                        "Could not start dotnet.");

                await process.WaitForExitAsync();
                exitCode = process.ExitCode;

                if (exitCode == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"\nPublish success");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($" -> ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{Path.GetFileName(location[input, 0])}\n");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nPublish FAILED (exit code {exitCode}).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR: {ex.Message}");
            }
            return exitCode;
        }
    }
}
