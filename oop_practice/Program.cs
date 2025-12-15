using System;
using System.Collections.Generic;

namespace OOPPractice
{
    // Account class - represents a user account
    public class Account
    {
        public string Username { get; set; }
        private string password;
        public string AccountType { get; set; } // Admin or User
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        // Constructor
        public Account(string username, string password, string accountType)
        {
            Username = username;
            this.password = password;
            AccountType = accountType;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }

        // Method to verify password
        public bool VerifyPassword(string inputPassword)
        {
            return password == inputPassword;
        }

        // Method to change password
        public void ChangePassword(string oldPassword, string newPassword)
        {
            if (VerifyPassword(oldPassword))
            {
                password = newPassword;
                Console.WriteLine("Password changed successfully!");
            }
            else
            {
                Console.WriteLine("Incorrect old password!");
            }
        }

        // Method to display account info
        public void DisplayAccountInfo()
        {
            Console.WriteLine($"\n--- Account: {Username} ---");
            Console.WriteLine($"Type: {AccountType}");
            Console.WriteLine($"Created: {CreatedDate.ToShortDateString()}");
            Console.WriteLine($"Status: {(IsActive ? "Active" : "Inactive")}");
        }
    }

    // Program class - represents an application
    public class Program
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public int SizeInMB { get; set; }
        public bool IsRunning { get; private set; }

        // Constructor
        public Program(string name, string version, int sizeInMB)
        {
            Name = name;
            Version = version;
            SizeInMB = sizeInMB;
            IsRunning = false;
        }

        // Method to run the program
        public void Run()
        {
            if (IsRunning)
            {
                Console.WriteLine($"{Name} is already running!");
            }
            else
            {
                IsRunning = true;
                Console.WriteLine($"Starting {Name} v{Version}...");
                Console.WriteLine($"{Name} is now running!");
            }
        }

        // Method to close the program
        public void Close()
        {
            if (!IsRunning)
            {
                Console.WriteLine($"{Name} is not running!");
            }
            else
            {
                IsRunning = false;
                Console.WriteLine($"Closing {Name}...");
                Console.WriteLine($"{Name} closed successfully!");
            }
        }
    }

    // Main Computer class
    public class Computer
    {
        // Properties
        public string Brand { get; set; }
        public string Model { get; set; }
        public int RAM { get; set; }
        public int Storage { get; set; }
        public string OS { get; set; }
        public bool IsOn { get; private set; }

        // Class communication: Computer has Accounts and Programs
        private List<Account> accounts;
        private Account loggedInAccount;
        private List<Program> installedPrograms;
        private List<Program> runningPrograms;
        private int batteryLevel;

        // Constructor
        public Computer(string brand, string model, int ram, int storage, string os)
        {
            Brand = brand;
            Model = model;
            RAM = ram;
            Storage = storage;
            OS = os;
            IsOn = false;
            accounts = new List<Account>();
            loggedInAccount = null;
            installedPrograms = new List<Program>();
            runningPrograms = new List<Program>();
            batteryLevel = 100;

            // Create default admin account
            CreateAccount("Admin", "admin123", "Admin");
        }

        // Method: Power On
        public void PowerOn()
        {
            if (IsOn)
            {
                Console.WriteLine("Computer is already on!");
            }
            else
            {
                IsOn = true;
                Console.WriteLine($"\nPowering on {Brand} {Model}...");
                Console.WriteLine($"Booting {OS}...");
                Console.WriteLine("Computer is now ON!");
            }
        }

        // Method: Power Off
        public void PowerOff()
        {
            if (!IsOn)
            {
                Console.WriteLine("Computer is already off!");
            }
            else
            {
                // Close all running programs before shutdown
                foreach (var program in runningPrograms)
                {
                    program.Close();
                }
                runningPrograms.Clear();

                if (loggedInAccount != null)
                {
                    Logout();
                }
                IsOn = false;
                Console.WriteLine("\nShutting down...");
                Console.WriteLine("Computer is now OFF!");
            }
        }

        // Method: Create Account (Account class communication)
        public void CreateAccount(string username, string password, string accountType)
        {
            if (!IsOn)
            {
                Console.WriteLine("Cannot create account. Computer is off!");
                return;
            }

            // Check if username already exists
            foreach (var acc in accounts)
            {
                if (acc.Username == username)
                {
                    Console.WriteLine($"Account '{username}' already exists!");
                    return;
                }
            }

            // Create new Account object (Class communication)
            Account newAccount = new Account(username, password, accountType);
            accounts.Add(newAccount);
            Console.WriteLine($"Account '{username}' created successfully!");
        }

        // Method: Login (uses Account class)
        public void Login(string username, string password)
        {
            if (!IsOn)
            {
                Console.WriteLine("Cannot login. Please turn on the computer first!");
                return;
            }

            if (loggedInAccount != null)
            {
                Console.WriteLine($"User '{loggedInAccount.Username}' is already logged in!");
                return;
            }

            // Find account (Class communication with Account)
            Account account = null;
            foreach (var acc in accounts)
            {
                if (acc.Username == username)
                {
                    account = acc;
                    break;
                }
            }

            if (account == null)
            {
                Console.WriteLine("Login failed! Account not found.");
                return;
            }

            // Verify password using Account's method (Class communication)
            if (!account.VerifyPassword(password))
            {
                Console.WriteLine("Login failed! Incorrect password.");
                return;
            }

            if (!account.IsActive)
            {
                Console.WriteLine("Login failed! Account is inactive.");
                return;
            }

            loggedInAccount = account;
            Console.WriteLine($"\nWelcome {loggedInAccount.Username}! You are now logged in.");
            Console.WriteLine($"Account Type: {loggedInAccount.AccountType}");
        }

        // Method: Logout
        public void Logout()
        {
            if (loggedInAccount == null)
            {
                Console.WriteLine("No user is currently logged in!");
            }
            else
            {
                // Close all running programs
                foreach (var program in runningPrograms)
                {
                    program.Close();
                }
                runningPrograms.Clear();

                Console.WriteLine($"\nLogging out {loggedInAccount.Username}...");
                loggedInAccount = null;
                Console.WriteLine("Logged out successfully!");
            }
        }

        // Method: Install Program (Program class communication)
        public void InstallProgram(string name, string version, int sizeInMB)
        {
            if (!IsOn)
            {
                Console.WriteLine("Cannot install program. Computer is off!");
                return;
            }

            if (loggedInAccount == null)
            {
                Console.WriteLine("Please login first to install programs!");
                return;
            }

            // Check if program already installed
            foreach (var prog in installedPrograms)
            {
                if (prog.Name == name)
                {
                    Console.WriteLine($"{name} is already installed!");
                    return;
                }
            }

            // Create new Program object (Class communication)
            Program newProgram = new Program(name, version, sizeInMB);
            installedPrograms.Add(newProgram);
            Console.WriteLine($"\nInstalling {name} v{version} ({sizeInMB}MB)...");
            Console.WriteLine($"{name} installed successfully!");
        }

        // Method: Run Program (uses Program class)
        public void RunProgram(string programName)
        {
            if (!IsOn)
            {
                Console.WriteLine("Cannot run program. Computer is off!");
                return;
            }

            if (loggedInAccount == null)
            {
                Console.WriteLine("Please login first!");
                return;
            }

            // Find program (Class communication with Program)
            Program program = null;
            foreach (var prog in installedPrograms)
            {
                if (prog.Name == programName)
                {
                    program = prog;
                    break;
                }
            }

            if (program == null)
            {
                Console.WriteLine($"{programName} is not installed!");
                return;
            }

            // Run the program using Program's method (Class communication)
            program.Run();

            if (!runningPrograms.Contains(program))
            {
                runningPrograms.Add(program);
            }
        }

        // Method: Close Program (uses Program class)
        public void CloseProgram(string programName)
        {
            if (!IsOn)
            {
                Console.WriteLine("Computer is off!");
                return;
            }

            // Find running program
            Program program = null;
            foreach (var prog in runningPrograms)
            {
                if (prog.Name == programName)
                {
                    program = prog;
                    break;
                }
            }

            if (program == null)
            {
                Console.WriteLine($"{programName} is not running!");
                return;
            }

            // Close program using Program's method (Class communication)
            program.Close();
            runningPrograms.Remove(program);
        }

        // Method: List Accounts
        public void ListAccounts()
        {
            if (!IsOn)
            {
                Console.WriteLine("Computer is off!");
                return;
            }

            if (loggedInAccount == null || loggedInAccount.AccountType != "Admin")
            {
                Console.WriteLine("Only Admin can view all accounts!");
                return;
            }

            Console.WriteLine("\n=== User Accounts ===");
            foreach (var account in accounts)
            {
                account.DisplayAccountInfo(); // Using Account's method
            }
            Console.WriteLine("=====================\n");
        }

        // Method: List Installed Programs
        public void ListInstalledPrograms()
        {
            if (!IsOn)
            {
                Console.WriteLine("Computer is off!");
                return;
            }

            Console.WriteLine("\n=== Installed Programs ===");
            if (installedPrograms.Count == 0)
            {
                Console.WriteLine("No programs installed.");
            }
            else
            {
                foreach (var program in installedPrograms)
                {
                    Console.WriteLine($"- {program.Name} v{program.Version} ({program.SizeInMB}MB) - {(program.IsRunning ? "Running" : "Not Running")}");
                }
            }
            Console.WriteLine("==========================\n");
        }

        // Method: List Running Programs
        public void ListRunningPrograms()
        {
            if (!IsOn)
            {
                Console.WriteLine("Computer is off!");
                return;
            }

            Console.WriteLine("\n=== Running Programs ===");
            if (runningPrograms.Count == 0)
            {
                Console.WriteLine("No programs running.");
            }
            else
            {
                foreach (var program in runningPrograms)
                {
                    Console.WriteLine($"- {program.Name} v{program.Version}");
                }
            }
            Console.WriteLine("========================\n");
        }

        // Method: Check Battery
        public void CheckBattery()
        {
            Console.WriteLine($"\nBattery Level: {batteryLevel}%");
            if (batteryLevel < 20)
            {
                Console.WriteLine("Warning: Low battery!");
            }
        }

        // Method: Display Computer Info
        public void DisplayInfo()
        {
            Console.WriteLine("\n========== Computer Info ==========");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"RAM: {RAM} GB");
            Console.WriteLine($"Storage: {Storage} GB");
            Console.WriteLine($"OS: {OS}");
            Console.WriteLine($"Status: {(IsOn ? "ON" : "OFF")}");
            Console.WriteLine($"Current User: {(loggedInAccount?.Username ?? "None")}");
            Console.WriteLine($"User Type: {(loggedInAccount?.AccountType ?? "N/A")}");
            Console.WriteLine($"Battery: {batteryLevel}%");
            Console.WriteLine($"Accounts: {accounts.Count}");
            Console.WriteLine($"Installed Programs: {installedPrograms.Count}");
            Console.WriteLine($"Running Programs: {runningPrograms.Count}");
            Console.WriteLine("===================================\n");
        }
    }

    // Main Program
    class MainProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Computer OOP with Class Communication ===\n");

            // Create computer
            Computer myLaptop = new Computer("ASUS", "TUF", 16, 512, "Windows 11");

            myLaptop.DisplayInfo();

            myLaptop.PowerOn();

            // Create accounts (Computer communicates with Account class)
            Console.WriteLine("\n--- Creating Accounts ---");
            myLaptop.CreateAccount("Abdulwahab", "abdulwahab2000", "User");
            myLaptop.CreateAccount("Abdulmalik", "aalnemer", "User");

            // Login with admin
            Console.WriteLine("\n--- Admin Login ---");
            myLaptop.Login("Admin", "admin123");

            // List all accounts (only admin can do this)
            myLaptop.ListAccounts();

            // Install programs (Computer communicates with Program class)
            Console.WriteLine("\n--- Installing Programs ---");
            myLaptop.InstallProgram("Chrome", "120.0", 200);
            myLaptop.InstallProgram("Visual Studio", "2024", 5000);
            myLaptop.InstallProgram("Spotify", "1.2.3", 150);

            myLaptop.ListInstalledPrograms();

            // Run programs (Computer uses Program class methods)
            Console.WriteLine("\n--- Running Programs ---");
            myLaptop.RunProgram("Chrome");
            myLaptop.RunProgram("Spotify");

            myLaptop.ListRunningPrograms();

            // Close a program
            Console.WriteLine("\n--- Closing Program ---");
            myLaptop.CloseProgram("Spotify");

            myLaptop.ListRunningPrograms();

            // Logout admin
            myLaptop.Logout();

            // Login as regular user
            Console.WriteLine("\n--- User Login ---");
            myLaptop.Login("Abdulwahab", "abdulwahab2000");

            // Try to view accounts (should fail - not admin)
            myLaptop.ListAccounts();

            // Run program as user
            myLaptop.RunProgram("Visual Studio");

            myLaptop.ListRunningPrograms();

            myLaptop.CheckBattery();

            myLaptop.DisplayInfo();

            // Power off
            myLaptop.PowerOff();

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
