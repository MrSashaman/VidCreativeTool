using System;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.IO.Pipelines;
using System.Net.Http;

namespace VidCreativeTool
{
    class Program
    {
        static string DBFilePath { get; set;}
        static void Main(string[] args)
        {
            string FileDBName = "/users";
            string FileDBFolderPath = Path.GetTempPath();
            DBFilePath = FileDBFolderPath + FileDBName;
            

            ColourWriter.Write("Welcome to {G:VidCreativeTool}\n");

            Console.Write("Enter your name: ");
            string userName = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine("Invalid name.");
                return;
            }


            List<User> users = ReadAllFromDB();

            int newId = users.Count == 0
                ? 1
                : users.Max(x => x.Id) + 1;

            users.Add(new User(newId, userName));

            SaveToDB(users);

            Console.WriteLine("Account created successfully.");
            Menu();
        }


        static void SaveToDB(List<User> users)
        {
            string serializedUsers = JsonConvert.SerializeObject(users);
            File.WriteAllText(DBFilePath, serializedUsers);

        }

        static List<User> ReadAllFromDB()
        {
            if (!File.Exists(DBFilePath))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(DBFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<User>();
            }

            return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
        }



        static void DeleteUserFromDB()
        {
            Console.Write("Enter the ID of the user to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                DeleteFromDB(id);
                Console.WriteLine("User deleted successfully.");
            }
            else
            {
                Console.WriteLine("Invalid ID. Please enter a numeric value.");
            }

            Menu();
        }

        static void DeleteFromDB(int id)
        {
            List<User> users = ReadAllFromDB();

            User user = users.FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                users.Remove(user);
                SaveToDB(users);
            }
        }


            static async Task ShowWeather()
            {
                string info = await Weather.WeatherInfo();

                Console.WriteLine("\nПогода:");
                Console.WriteLine(info);
            }
            

        static void Menu()
        {
            while (true)
            {
                Console.WriteLine("1. Change video formats");
                Console.WriteLine("2. Your System Information");
                Console.WriteLine("3. Random Person Information");
                Console.WriteLine("4. All users in DB");
                Console.WriteLine("5. Delete user from DB");
                Console.WriteLine("6. Calculator");
                Console.WriteLine("7. Weather Information");
                Console.WriteLine("8. Exit");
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
                        ViewAllUsers();
                        return;
                    case "5":
                        DeleteUserFromDB();
                        return;
                    
                    case "6":
                        Console.WriteLine("Calculator");
                        Calculator();
                        return;
                    case "7":
                        ShowWeather().Wait();
                        return;
                    case "8":
                        Console.WriteLine("Exiting...");
                        return;
                    case "clear":
                        Console.Clear();
                        ColourWriter.Write("{R:The} {R:console} {R:has} {R:been} {R:cleared!}\n");
                        continue;
                        
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            }
        }






        static void Calculator()
        {
            while (true)
            {
                Console.WriteLine($"Welcome to Calculator!");
                Console.WriteLine("What are you want to do?: ");
                Console.WriteLine("+. Add numbers");
                Console.WriteLine("-. Subtract numbers");
                Console.WriteLine("*. Multiply numbers");
                Console.WriteLine("/. Divide numbers");
                Console.WriteLine("0. Exit");
                Console.WriteLine("Enter your choice:");
                string cchoice = Console.ReadLine();

                switch (cchoice)
                {
                    case "+":              
                        try
                        {
                            Console.WriteLine("Enter first value");
                            int num1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second value");
                            int num2 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("To confirm, press any button");
                            Console.ReadKey();
                            int resultsum = num1 + num2;
                            Console.WriteLine("Answer: " + resultsum);
                        }
                        catch (FormatException)
                        {
                            ColourWriter.Write("You entered an {R:invalid} {R:format.!}");
                            Console.WriteLine(); 
                            Calculator();
                            return;
                        }

                        Calculator();
                        return;

                    case "-":
                        try
                        {
                            Console.WriteLine("Enter first value");
                            int mnum1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second value");
                            int mnum2 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("To confirm, press any button");
                            Console.ReadKey();
                            int resultmin = mnum1 - mnum2;
                            
                            Console.WriteLine("Answer: " + resultmin); 
                        }
                        catch (FormatException)
                        {
                            ColourWriter.Write("You entered an {R:invalid} {R:format.!}");
                            Console.WriteLine(); 
                            Calculator();
                            return;
                        }

                        Calculator();                    
                        return;

                    case "*":
                        try
                        {

                            Console.WriteLine("Enter first value");
                            int unum1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second value");
                            int unum2 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("To confirm, press any button");
                            Console.ReadKey();
                            int resultum = unum1 * unum2;
                            
                            Console.WriteLine("Answer: " + resultum);

                        }
                        catch (FormatException)
                        {
                            ColourWriter.Write("You entered an {R:invalid} {R:format.!}");
                            Console.WriteLine(); 
                            Calculator();
                            return;

                        }

                        Calculator();                    
                        return;       

                    case "/":
                        try
                        {
                            Console.WriteLine("Enter first value");
                            int dnum1 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second value");
                            int dnum2 = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("To confirm, press any button");
                            Console.ReadKey();
                            int resultdel = dnum1 / dnum2;
                            
                            Console.WriteLine("Answer: " + resultdel);

                        }

                        catch (FormatException)
                        {
                            ColourWriter.Write("You entered an {R:invalid} {R:format.!}");
                            Console.WriteLine(); 
                            Calculator();
                            return;

                        }
                        catch (DivideByZeroException)
                        {
                            ColourWriter.Write("{R:NO} {R:ZERO!}");
                            Console.WriteLine(); 
                            Calculator();
                            return;
                        }

                        Calculator();                    
                        return;       

                    case "0":
                        Menu();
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


        static void ViewAllUsers()
        {
            List<User> users = ReadAllFromDB();

            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
            }
            else
            {
                Console.WriteLine("\nUsers in DB:");
                foreach (var user in users)
                {
                    Console.WriteLine($"ID: {user.Id}, Name: {user.Name}");
                }
            }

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

    class User
    {
        public string Name { get; private set; }
        public int Id { get; internal set; }

        public User(int id, string name)
        {
            Name = name;
            Id = id;

        }
    }

}