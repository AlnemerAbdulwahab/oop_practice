# OOP Practice - Computer System Simulation

A C# console application demonstrating Object-Oriented Programming principles through a computer system simulation. This project showcases class communication, encapsulation, constructors, methods, and state management by modeling a computer with user accounts and applications.

## Project Overview

This application simulates a computer system where multiple classes interact with each other to create a realistic representation of computer operations. The project focuses on applying OOP concepts learned in class, including how classes communicate and work together to achieve complex functionality.

## Features

- **Computer Class**: Represents a computer system with hardware specifications
- **Account Class**: Manages user accounts with authentication
- **Program Class**: Represents installable and runnable applications
- **Class Communication**: Demonstrates how objects interact with each other
- **State Management**: Tracks computer power state, logged-in users, and running programs
- **User Authentication**: Login/logout functionality with password verification
- **Program Management**: Install, run, and close applications
- **Account Types**: Admin and regular user accounts with different permissions
- **Battery Simulation**: Track battery levels

## OOP Concepts Demonstrated

### 1. Classes and Objects
- **Computer**: Main class managing the entire system
- **Account**: User account with private password field
- **Program**: Application with running state

### 2. Encapsulation
- Private fields (`password`, `loggedInAccount`, `batteryLevel`)
- Public properties with controlled access
- Private methods for internal operations

### 3. Constructors
- Parameterized constructors for all classes
- Default admin account creation in Computer constructor
- Automatic initialization of lists and default values

### 4. Class Communication
- Computer stores and manages Account objects
- Computer creates and controls Program objects
- Account verifies passwords for Computer
- Program reports running state to Computer

### 5. Methods
- State-changing methods (PowerOn, Login, InstallProgram)
- Query methods (ListAccounts, CheckBattery, DisplayInfo)
- Validation methods (VerifyPassword)

### 6. Properties
- Auto-implemented properties (`Brand`, `Model`, `Username`)
- Properties with private setters (`IsOn`, `IsRunning`)
- Fully encapsulated properties with backing fields

## System Flow

```
Computer Created → Power On → Create Accounts → Login → Install Programs → Run Programs → Logout → Power Off
```

## Class Relationships

```
Computer
├── Has multiple Account objects
│   └── Each Account manages its own password
├── Has multiple Program objects (installed)
│   └── Each Program manages its own running state
└── Tracks one logged-in Account at a time
```

## Installation & Setup

### Prerequisites
- .NET 6.0 SDK or higher

### Steps

1. **Clone the repository**
```bash
git clone <repository-url>
cd oop_practice
```

2. **Navigate to the project folder**
```bash
cd oop_practice
```

3. **Run the application**
```bash
dotnet run
```

## Project Structure

```
oop_practice/                  # Repository root
├── README.md                  # Project documentation
└── oop_practice/              # .NET Console project
    ├── Program.cs             # Main code (all classes)
    ├── oop_practice.csproj    # Project configuration
    ├── bin/                   # Compiled binaries (auto-generated)
    └── obj/                   # Build files (auto-generated)
```

## Code Structure

### Account Class
```csharp
public class Account
{
    public string Username { get; set; }
    private string password;  // Encapsulated
    public string AccountType { get; set; }
    
    public bool VerifyPassword(string inputPassword)
    public void ChangePassword(string oldPassword, string newPassword)
    public void DisplayAccountInfo()
}
```

### Program Class
```csharp
public class Program
{
    public string Name { get; set; }
    public string Version { get; set; }
    public bool IsRunning { get; private set; }
    
    public void Run()
    public void Close()
}
```

### Computer Class
```csharp
public class Computer
{
    // Hardware properties
    public string Brand { get; set; }
    public int RAM { get; set; }
    
    // Class communication
    private List<Account> accounts;
    private List<Program> installedPrograms;
    
    // System methods
    public void PowerOn()
    public void Login(string username, string password)
    public void InstallProgram(string name, string version, int sizeInMB)
    public void RunProgram(string programName)
}
```

## Usage Example

The program automatically demonstrates all functionality:

1. **Computer Creation**: ASUS TUF with 16GB RAM, 512GB storage
2. **Account Management**: 
   - Admin account (pre-created)
   - Abdulwahab (user account)
   - Abdulmalik (user account)
3. **Program Operations**:
   - Install Chrome, Visual Studio, Spotify
   - Run and close programs
4. **Access Control**:
   - Admin can view all accounts
   - Users cannot view account list
5. **State Tracking**:
   - Battery level monitoring
   - Running programs tracking
   - Current user display

## Key Learning Points

### Class Communication Examples

#### Computer → Account Communication
```csharp
// Computer calls Account's method to verify password
if (!account.VerifyPassword(password))
{
    Console.WriteLine("Login failed!");
}
```

#### Computer → Program Communication
```csharp
// Computer tells Program to run using its method
program.Run();
runningPrograms.Add(program);
```

#### Object Composition
- Computer **has** Accounts (composition)
- Computer **has** Programs (composition)
- Demonstrates "has-a" relationship

### Encapsulation Benefits
- Password is private in Account class
- Only Account can verify its own password
- Computer cannot directly access password
- Maintains data security and integrity

### State Management
- Computer tracks whether it's on/off
- Programs track running state
- Accounts track active status
- All states are validated before operations

## Sample Output

```
=== Computer OOP with Class Communication ===

========== Computer Info ==========
Brand: ASUS
Model: TUF
RAM: 16 GB
Storage: 512 GB
OS: Windows 11
Status: OFF
...

Powering on ASUS TUF...
Booting Windows 11...
Computer is now ON!

--- Creating Accounts ---
Account 'Abdulwahab' created successfully!
Account 'Abdulmalik' created successfully!

--- Admin Login ---
Welcome Admin! You are now logged in.
Account Type: Admin

=== User Accounts ===
--- Account: Admin ---
Type: Admin
...
```

## Technical Concepts Applied

### 1. Object-Oriented Design
- Each class has a single, clear responsibility
- Classes interact through well-defined methods
- Encapsulation protects internal state

### 2. Defensive Programming
- Validate state before operations (computer must be on)
- Check permissions before sensitive operations
- Prevent duplicate accounts and programs

### 3. User Experience
- Clear console messages for all operations
- Informative error messages
- Logical operation flow

### 4. Data Structures
- Lists to manage collections of objects
- Object references for relationships
- Null checks for optional references

## Future Enhancements

- File system simulation
- Network connectivity features
- Hardware upgrade capabilities
- Sleep/hibernate modes
- Multiple user sessions
- Program dependencies
- Disk space management
- Memory usage tracking

## About

This project was created as part of the Tuwaiq Academy Software Development Bootcamp as a hands-on exercise following lessons on Object-Oriented Programming. The objective was to apply OOP principles including classes, constructors, methods, properties, encapsulation, and class communication.

The code was AI-generated as a learning tool. The primary objective was to study and understand the code structure, analyze how classes communicate and interact with each other, comprehend OOP principles like encapsulation and composition, and gain the ability to modify and enhance the computer simulation independently through hands-on practice.
