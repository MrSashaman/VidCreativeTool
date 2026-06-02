using System;
using System.Diagnostics;
using System.IO;


namespace VidCreativeTool
{
    class Program
    {
        static void Main(string[] args)
        {
            string key = "randomkey";

            ColourWriter.Write("Welcome to {G:VidCreativeTool}, a powerful video editing tool that allows you to change video formats and view your system information. Please enter the key to access the creative tools.\n");

            ColourWriter.Write("{B:Loading} {B:creative} {B:tools...}\n");
            Console.WriteLine("Enter your key:");
            string userKey = Console.ReadLine();

            if (userKey == key)
            {
                Console.WriteLine("Access granted! You can now use the creative tools.");
                Menu();
            }
            else
            {
                Console.WriteLine("Access denied! Invalid key.");
            }
        }

        static void Menu()
        {
            while (true)
            {
                Console.WriteLine("1. Change video formats");
                Console.WriteLine("2. Your System Information");
                Console.WriteLine("3. Random Person Information");
                Console.WriteLine("4. Exit");
                Console.WriteLine("Enter your choice:");
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        ChangeVideoFormats();
                        return;
                    case "2":
                        SystemInformation();
                        return;
                    case "3":
                        RandomPersonInformation();
                        return;
                    case "4":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            }
        }



        
       static  List<String> Names = new List<String> { "John Doe", "Jane Smith", "Bob Johnson", "Alice Brown", "Charlie Wilson", "Emily Davis", "Michael Miller", "Sarah Taylor", "David Anderson", "Jessica Thomas"    };
      static   List<String> Occupations = new List<String> { "Software Developer", "Graphic Designer", "Teacher", "Doctor", "Engineer", "Artist", "Writer", "Musician", "Chef", "Photographer" };
        static List<String> Locations = new List<String> { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego", "Dallas", "San Jose" };
        static void RandomPersonInformation()
        {
            Console.WriteLine("\nRandom Person Information:");
            Console.WriteLine(Names[Random.Shared.Next(Names.Count)]);
            Console.WriteLine($"Age: {Random.Shared.Next(16, 95)}");
            Console.WriteLine($"Salary: ${Random.Shared.Next(30000, 150000)}");
            Console.WriteLine($"Occupation: {Occupations[Random.Shared.Next(Occupations.Count)]}");
            Console.WriteLine($"Location: {Locations[Random.Shared.Next(Locations.Count)]}");
            Menu();
        }

        static void SystemInformation()
        {
            Console.WriteLine("\nSystem Information:");
            Console.WriteLine($"Operating System: {Environment.OSVersion}");
            Console.WriteLine($"Machine Name: {Environment.MachineName}");
            Console.WriteLine($"User Name: {Environment.UserName}");
            Console.WriteLine($"Processor Count: {Environment.ProcessorCount}");
            Console.WriteLine($"System Directory: {Environment.SystemDirectory}");
            Console.WriteLine($"Current Directory: {Environment.CurrentDirectory}");
            Console.WriteLine($"CLR Version: {Environment.Version}");

            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string systemFilePath = Path.Combine(documentsPath, "system_info.txt");

            string content = "System Information:\n" +
                             $"Operating System: {Environment.OSVersion}\n" +
                             $"Machine Name: {Environment.MachineName}\n" +
                             $"User Name: {Environment.UserName}\n" +
                             $"Processor Count: {Environment.ProcessorCount}\n" +
                             $"System Directory: {Environment.SystemDirectory}\n" +
                             $"Current Directory: {Environment.CurrentDirectory}\n" +
                             $"CLR Version: {Environment.Version}\n";
                             
            try 
            {
                File.WriteAllText(systemFilePath, content);
                Console.WriteLine("Your system information has been saved to: " + systemFilePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save file: {ex.Message}");
            }

            Menu();
        }

        static void ChangeVideoFormats()
        {
            Console.WriteLine("\nEnter the path of the video you want to change:");
            string videoPath = Console.ReadLine()?.Trim('"');
            
            if (string.IsNullOrEmpty(videoPath))
            {
                Console.WriteLine("Path cannot be empty.");
                ChangeVideoFormats();
                return;
            }

            FileInfo fileInfo = new FileInfo(videoPath);
            if (fileInfo.Exists)
            {
                Console.WriteLine($"FileName: {fileInfo.Name}");
                Console.WriteLine($"Creation Time: {fileInfo.CreationTime}");
                Console.WriteLine($"Size: {fileInfo.Length} bytes");
            }
            else
            {
                Console.WriteLine("File not found! Please try again.");
                ChangeVideoFormats();
                return;
            }

            Console.WriteLine("Enter the desired video format (e.g., mp4, avi, mkv):");
            string newFormat = Console.ReadLine()?.Trim().Replace(".", "");

            string outputDirectory = fileInfo.DirectoryName ?? Environment.CurrentDirectory;
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileInfo.FullName);
            string newFilePath = Path.Combine(outputDirectory, $"{fileNameWithoutExtension}.{newFormat}");

            Console.WriteLine("Starting conversion... Please wait.");

            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg.exe", 
                    Arguments = $"-i \"{fileInfo.FullName}\" -y \"{newFilePath}\"", 
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    if (process != null)
                    {
                        string errors = process.StandardError.ReadToEnd();
                        process.WaitForExit();

                        if (process.ExitCode == 0)
                        {
                            Console.WriteLine($"\nSuccess! Video saved to: {newFilePath}");
                        }
                        else
                        {
                            Console.WriteLine("\nConversion failed. Check if FFmpeg supports this format.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine("Make sure 'ffmpeg.exe' is placed in the same folder as this application.");
            }

            Menu();
        }
    }

}