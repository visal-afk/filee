class Program
{
    static void Main(string[] args)
    {
        while (true)
        {

            Console.WriteLine("1 Create folder ");
            Console.WriteLine("2 Create file ");
            Console.WriteLine("3 Delete folder ");
            Console.WriteLine("4 Delete file ");
            Console.WriteLine("5 View what in file");
            Console.WriteLine("6 Add in file");
            int choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                Console.WriteLine("Enter folder name: ");
                string folderName = Console.ReadLine();
                if (!Directory.Exists(folderName))
                {
                    Directory.CreateDirectory($"C:\\Users\\movsu_vv44\\Desktop\\{folderName}");
                    Console.WriteLine("Folder created successfully.");
                }
                else
                {
                    Console.WriteLine("Folder already exists.");
                }

            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter file name: ");
                string fileName = Console.ReadLine();
                if (!File.Exists(fileName))
                {
                    File.Create($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}");
                    Console.WriteLine("File created successfully.");
                }
                else
                {
                    Console.WriteLine("File already exists.");
                }
            }
            else if (choice == 3)
            {
                Console.WriteLine("Enter folder name to delete: ");
                string folderName = Console.ReadLine();
                if (Directory.Exists($"C:\\Users\\movsu_vv44\\Desktop\\{folderName}"))
                {
                    Directory.Delete($"C:\\Users\\movsu_vv44\\Desktop\\{folderName}");
                    Console.WriteLine("Folder deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Folder does not exist.");
                }
            }
            else if (choice == 4)
            {
                Console.WriteLine("Enter file name to delete: ");
                string fileName = Console.ReadLine();
                if (File.Exists($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}"))
                {
                    File.Delete($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}");
                    Console.WriteLine("File deleted successfully.");
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            else if (choice == 5)
            {
                Console.WriteLine("Enter file name to view: ");
                string fileName = Console.ReadLine();
                if (File.Exists($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}"))
                {
                    string content = File.ReadAllText($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}");
                    Console.WriteLine("File content:");
                    Console.WriteLine(content);
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            else if (choice == 6)
            {
                Console.WriteLine("Enter file name to add content: ");
                string fileName = Console.ReadLine();
                if (File.Exists($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}"))
                {
                    Console.WriteLine("Enter content to add: ");
                    string contentToAdd = Console.ReadLine();
                    File.AppendAllText($"C:\\Users\\movsu_vv44\\Desktop\\{fileName}", contentToAdd + Environment.NewLine);
                    Console.WriteLine("Content added successfully.");
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
}