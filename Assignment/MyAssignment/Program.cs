// DOTNET Hospital Management System
// A console application for managing hospital operations including patients, doctors, and administrators
// Features include user authentication, appointment booking, and patient-doctor relationship management

using System;
using System.IO;
using System.Collections.Generic;

// Structure to store appointment information between doctors and patients
// Used throughout the application to track and display appointment details
public struct AppointInfo
{
    // Core appointment data fields
    public string DoctorID;      
    public string DoctorName;    
    public string PatientID;    
    public string PatientName;  
    public string Description;   
    
    // Constructor to initialize all appointment fields
    public AppointInfo(string DoctorID, string PatientID, string PatientName, string DoctorName, string Description)
    {
        this.PatientName = PatientName;
        this.DoctorName = DoctorName;
        this.Description = Description;
        this.DoctorID = DoctorID;
        this.PatientID = PatientID;
    }
}
public abstract class User
{
    // Core user properties with protected setters to maintain encapsulation
    public string UserID { get; protected set; }    
    public string UserName { get; protected set; }    
    public string UserAddress { get; protected set; } 
    public string UserEmail { get; protected set; }   
    public string UserPhone { get; protected set; }  

    // Constructor to initialize all user properties
    public User(string id, string name, string address, string email, string phone)
    {
        UserID = id;
        UserName = name;
        UserAddress = address;
        UserEmail = email;
        UserPhone = phone;
    }

    // Abstract method that must be implemented by all derived classes
    // Displays the main menu specific to each user type
    public abstract void ShowMenu();

    // Virtual method that can be overridden by derived classes
    // Default implementation is empty and will be customized by each user type
    public virtual void ShowDetails()
    {
        // Base implementation is empty - to be overridden
    }

    
    // Virtual methods that can be overridden by derived classes if needed
    public virtual void Logout()
    {
        
       
        Console.WriteLine("Press any key to return to login screen...");
        Console.ReadKey();
        // The method returns, and control goes back to Main where the login loop will restart
    }
    
    // Terminates the application with a success code
    public virtual void Exit()
    {
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
        Environment.Exit(0); // Exit with success code
    }

}

// Extension methods for the User class to add functionality without modifying the base class
public static class UserExtensions
{
    // Checks if a user has any appointments in the system
    // Returns true if appointments exist, false otherwise
    public static bool HasAppointments(this User user)
    {
        List<AppointInfo> appointments = Program.FindMatch(user.UserID);
        return appointments.Count > 0;
    }
    
    // Returns a formatted string with user's name and contact information
    // Used for displaying contact details in a consistent format
    public static string GetFullContactInfo(this User user)
    {
        return $"{user.UserName} - {user.UserEmail} - {user.UserPhone}";
    }
}


// Patient class with IDisposable implementation for resource management
public class Patient : User, IDisposable
{
    private bool disposed = false;
    private StreamReader? patientFileReader;
    
    public Patient(string id, string name, string address, string email, string phone)
        : base(id, name, address, email, phone) 
    {
        // Initialize file reader resource
        try {
            patientFileReader = new StreamReader("patients.txt");
        }
        catch (Exception ex) {
            Console.WriteLine($"Error initializing resources: {ex.Message}");
        }
    }
    
    // Standard IDisposable implementation
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    // Dispose pattern implementation to clean up resources
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                if (patientFileReader != null)
                {
                    patientFileReader.Dispose();
                    patientFileReader = null;
                }
                
                Console.WriteLine("Patient resources released, requesting garbage collection...");
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            
            // Free any unmanaged objects here
            
            disposed = true;
        }
    }
    
    // Finalizer that calls Dispose when object is garbage collected
    ~Patient()
    {
        Dispose(false);
    }

    // Main menu for patient users with options for viewing and managing appointments
    public override void ShowMenu()
    {
        bool running = true;
        while (running)
        {
            Program.DisplayHeader("Patient Menu", "Welcome to DOTNET Hospital Management System" + UserName);

            Console.WriteLine("Please choose an option: ");
            Console.WriteLine("1. List patient details");
            Console.WriteLine("2. List my doctor details");
            Console.WriteLine("3. List all appointments");
            Console.WriteLine("4. Book appointment");
            Console.WriteLine("5. Run Garbage Collection Demo");
            Console.WriteLine("6. Exit to login");
            Console.WriteLine("7. Exit System");

            string choice = Console.ReadLine() ?? " ";
            switch (choice)
            {
                case "1":
                    ShowDetails();
                    break;
                case "2":
                    ShowDoctorDetails();
                    break;
                case "3":
                    ShowAppointments();
                    break;
                case "4":
                    BookAppointment();
                    break;
                case "5":
                    // Run the garbage collection demonstration separately
                    Program.DisplayHeader("Garbage Collection Demo");
                    DemonstrateGarbageCollection();
                    Console.WriteLine("Press any key to return to menu...");
                    Console.ReadKey();
                    break;
                case "6":
                    Logout();
                    running = false;
                    break;
                case "7":
                    Exit();
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Displays patient's personal information and demonstrates garbage collection
    public override void ShowDetails()
    {
        Program.DisplayHeader("My Details");

        Console.WriteLine(UserName + "'s Details");

        Console.WriteLine("Patient ID: " + UserID);
        Console.WriteLine("Full Name: " + UserName);
        Console.WriteLine("Address: " + UserAddress);
        Console.WriteLine("Email: " + UserEmail);
        Console.WriteLine("Phone " + UserPhone);
        
       
        
        Console.ReadKey();
    }
    
    // Educational method showing memory allocation and garbage collection in action
    public void DemonstrateGarbageCollection()
    {
        Console.WriteLine("\n--- Garbage Collection Demonstration ---");
        
        Console.WriteLine($"Memory before allocation: {GC.GetTotalMemory(false):N0} bytes");
        
        Console.WriteLine("Allocating memory...");
        byte[] largeArray = new byte[10000000]; // 10MB array
        
        Console.WriteLine($"Memory after allocation: {GC.GetTotalMemory(false):N0} bytes");
        
        largeArray = null; // Make eligible for garbage collection
        
        // Force garbage collection
        Console.WriteLine("Forcing garbage collection...");
        GC.Collect();
        GC.WaitForPendingFinalizers();
        
        // Display memory after garbage collection
        Console.WriteLine($"Memory after collection: {GC.GetTotalMemory(true):N0} bytes");
        Console.WriteLine("--- End of Demonstration ---\n");
    }

    // Displays information about the patient's assigned doctor
    public void ShowDoctorDetails()
    {
        List<AppointInfo> appointments = Program.FindMatch(UserID);

        if (appointments.Count > 0)
        {
            Doctor myDoctor = Program.GetDoctor(appointments[0].DoctorID);

            if (myDoctor != null)
            {
                myDoctor.DisplayUserTable("My Doctor");
            }
            else
            {
                Console.WriteLine("Doctor information not found.");
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("No doctor assigned.");
            Console.ReadKey();
        }
    }

// Displays all appointments for the current patient in a formatted table
public void ShowAppointments()
{
    Program.DisplayHeader("My Appointments");
    List<AppointInfo> appointments = Program.FindMatch(UserID);

    if (appointments.Count == 0)
    {
        Console.WriteLine("No appointments found.");
    }
    else
    {
        Console.WriteLine("Appointments for " + UserName);
        
        Console.WriteLine("┌─────────────────┬─────────────────────────┬──────────────────────────────────┐");
        Console.WriteLine("│      Doctor     │         Patient         │           Description            │");
        Console.WriteLine("├─────────────────┼─────────────────────────┼──────────────────────────────────┤");
        
        foreach (AppointInfo appt in appointments)
        {
            Console.WriteLine($"│{appt.DoctorName,-17}│{appt.PatientName,-25}│{appt.Description,-34}│");
        }
        
        Console.WriteLine("└─────────────────┴─────────────────────────┴──────────────────────────────────┘");
    }
    Console.ReadKey();
}

// Allows patients to book appointments with doctors
public void BookAppointment()
{
    Program.DisplayHeader("Book Appointment");
    
    List<AppointInfo> appointments = Program.FindMatch(UserID);
    
    if (appointments.Count == 0)
    {
        // No previous appointments - let user choose a doctor
        Console.WriteLine("You are not registered with any doctor! Please choose which doctor you would like to register with:");
        string[] lines = File.ReadAllLines("doctors.txt");
        int i = 1;

        foreach (string line in lines)
        {
            string[] parts = line.Split(',');
            Console.WriteLine($"{i} {parts[1]} | {parts[2]} | {parts[3]} | {parts[4]}");
            i++;
        }

        Console.WriteLine("Please choose a doctor: ");
        string input = Console.ReadLine() ?? " ";
        
        if (int.TryParse(input, out int choiceDoctor))
        {
            if (choiceDoctor >= 1 && choiceDoctor <= lines.Length)
            {
                string selectedLine = lines[choiceDoctor - 1];
                string[] doctorParts = selectedLine.Split(',');

                string doctorName = doctorParts[1];
                string doctorID = doctorParts[0];

                Console.WriteLine($"You are booking a new appointment with {doctorName}");
                Console.Write("Description of the appointment: ");
                string descriptionAppoint = Console.ReadLine() ?? " ";
                
                string newAppointment = $"{doctorID},{doctorName},{UserID},{UserName},{descriptionAppoint}";
                File.AppendAllText("appointments.txt", newAppointment + "\n");

                Console.WriteLine("The appointment has been booked successfully");
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
        else
        {
            Console.WriteLine("Invalid input!");
        }
    }
    else
    {
        // Already has appointments - use the same doctor
        string doctorID = appointments[0].DoctorID;
        string doctorName = appointments[0].DoctorName;
        
        Console.WriteLine($"You are booking a new appointment with your doctor: {doctorName}");
        Console.Write("Description of the appointment: ");
        string descriptionAppoint = Console.ReadLine() ?? " ";
        
        string newAppointment = $"{doctorID},{doctorName},{UserID},{UserName},{descriptionAppoint}";
        File.AppendAllText("appointments.txt",  "\n"+ newAppointment);

        Console.WriteLine("The appointment has been booked successfully");
    }
    
    Console.ReadKey();
}


}

// Doctor class for managing doctor-specific functionality
public class Doctor : User
{
    // Constructor initializes doctor with basic information
    public Doctor(string id, string name, string address, string email, string phone)
        : base(id, name, address, email, phone) { }
        
    // Main menu for doctor users with options for viewing patients and appointments
    public override void ShowMenu()
    {
        bool running = true;
        while (running)
        {
            Program.DisplayHeader("Doctor Menu", "Welcome to DOTNET Hospital Management System" + UserName);

            Console.WriteLine("Please choose an option: ");
            Console.WriteLine("1. List doctor details");
            Console.WriteLine("2. List patients");
            Console.WriteLine("3. List appointments");
            Console.WriteLine("4. Check particular patient");
            Console.WriteLine("5. List appointments with patient");
            Console.WriteLine("6. Exit to login");
            Console.WriteLine("7. Exit System");

            string choice = Console.ReadLine() ?? " ";
            switch (choice)
            {
                case "1":
                    ShowDetails();
                    break;
                case "2":
                    ListPatients();
                    break;
                case "3":
                    ListAppointments();
                    break;
                case "4":
                    CheckPatient();
                    break;
                case "5":
                    ListPatientAppointments();
                    break;
                case "6":
                    Logout();
                    running = false;
                    break;
                case "7":
                    Exit();
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    break;
            }

        }
    }

    // Displays doctor's personal information using the table display extension method
    public override void ShowDetails()
    {
        this.DisplayUserTable("My Details");
    }

// Lists all patients assigned to this doctor
public void ListPatients()
{
    Program.DisplayHeader("My Patients");
    List<AppointInfo> appointments = Program.FindMatchByDoctor(UserID);

    if (appointments.Count == 0)
    {
        Console.WriteLine("No patients found.");
    }
    else
    {
        Console.WriteLine("Patients assigned to " + UserName);
        
        // Draw top border
        Console.WriteLine("┌──────────────────┬─────────────────────────┬─────────────────────────┬─────────────┬──────────────────────────┐");
        
        // Draw header
        Console.WriteLine("│     Patient      │         Doctor          │      Email Address      │    Phone    │         Address          │");
        
        // Draw separator
        Console.WriteLine("├──────────────────┼─────────────────────────┼─────────────────────────┼─────────────┼──────────────────────────┤");
        
        // Draw data rows
        for (int i = 0; i < appointments.Count; i++)
        {
            Patient myPatient = Program.GetPatient(appointments[i].PatientID);
            Console.WriteLine($"│{myPatient.UserName,-18}│{UserName,-25}│{myPatient.UserEmail,-25}│{myPatient.UserPhone,-13}│{myPatient.UserAddress,-26}│");
        }
        
        // Draw bottom border
        Console.WriteLine("└──────────────────┴─────────────────────────┴─────────────────────────┴─────────────┴──────────────────────────┘");
    }
    Console.ReadKey();
}

public void ListAppointments()
{
    Program.DisplayHeader("All Appointments");
    List<AppointInfo> appointments = Program.FindMatchByDoctor(UserID);

    if (appointments.Count == 0)
    {
        Console.WriteLine("No appointments found.");
    }
    else
    {
       
        Console.WriteLine("┌─────────────────────────┬─────────────────────────┬────────────────────────────────────┐");
        
       
        Console.WriteLine("│         Doctor          │        Patient          │            Description             │");
        
        
        Console.WriteLine("├─────────────────────────┼─────────────────────────┼────────────────────────────────────┤");
        
       
        foreach (AppointInfo appt in appointments)
        {
            Console.WriteLine($"│{appt.DoctorName,-25}│{appt.PatientName,-25}│{appt.Description,-36}│");
        }
        
       
        Console.WriteLine("└─────────────────────────┴─────────────────────────┴────────────────────────────────────┘");
    }
    Console.ReadKey();
}

public void CheckPatient()
{
    while (true)
    {
        Program.DisplayHeader("Check Patient Details");
        Console.Write("Enter the ID of the patient to check: ");
        string patientID = Console.ReadLine() ?? "";

        Patient patient = Program.GetPatient(patientID);
        if (patient != null)
        {
            Console.WriteLine("┌─────────────────────┬─────────────────────┬───────────────────┬──────────────┬────────────────────────────┐");
            Console.WriteLine("│       Patient       │       Doctor        │   Email Address   │    Phone     │          Address           │");
            Console.WriteLine("├─────────────────────┼─────────────────────┼───────────────────┼──────────────┼────────────────────────────┤");
            Console.WriteLine($"│ {patient.UserName,-19}│ {UserName,-19}│ {patient.UserEmail,-17}│ {patient.UserPhone,-12}│ {patient.UserAddress,-26}│");
            Console.WriteLine("└─────────────────────┴─────────────────────┴───────────────────┴──────────────┴────────────────────────────┘");
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            break; // Exit the loop when patient is found and displayed
        }
        else
        {
            Console.WriteLine("Patient not found.");
            Console.Write("Do you want to try again? (y/n): ");
            string? retry = Console.ReadLine();

            if (retry?.ToLower() == "y")
            {
                Console.Clear();
                continue; // Go back to the beginning of the loop
            }
            else
            {
                break; // Exit the loop if user doesn't want to retry
            }
        }
    }
}

public void ListPatientAppointments()
{
    while (true)
    {
        Program.DisplayHeader("Appointments with");
        Console.Write("Enter the ID of the patient you would like to view appointments for: ");
        string patientID = Console.ReadLine() ?? "";

        List<AppointInfo> appointments = Program.FindMatch(patientID);
        if (appointments.Count == 0)
        {
            Console.WriteLine("No appointments found for this patient.");
            Console.Write("Do you want to try again? (y/n): ");
            string? retry = Console.ReadLine();

            if (retry?.ToLower() == "y")
            {
                Console.Clear();
                continue; // Go back to the beginning of the loop
            }
            else
            {
                break; // Exit the loop if user doesn't want to retry
            }
        }
        else
        {
            Console.WriteLine("┌─────────────────────┬─────────────────────┬────────────────────────────────┐");
            Console.WriteLine("│       Doctor        │       Patient       │          Description           │");
            Console.WriteLine("├─────────────────────┼─────────────────────┼────────────────────────────────┤");
            
            foreach (AppointInfo appt in appointments)
            {
                Console.WriteLine($"│ {appt.DoctorName,-19}│ {appt.PatientName,-19}│ {appt.Description,-30}│");
            }
            
            Console.WriteLine("└─────────────────────┴─────────────────────┴────────────────────────────────┘");
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            break; // Exit the loop when appointments are found and displayed
        }
    }
}

}

// Administrator class for system management functionality
public class Administrator : User
{
    // Constructor initializes administrator with basic information
    public Administrator(string id, string name, string address, string email, string phone)
        : base(id, name, address, email, phone) { }

    // Main menu for administrator with system management options
    public override void ShowMenu()
    {
        bool running = true;
        while (running)
        {
            Program.DisplayHeader("Administrator Menu", "Welcome to DOTNET Hospital Management System" + UserName);

            Console.WriteLine("Please choose an option: ");
            Console.WriteLine("1. List all doctors");
            Console.WriteLine("2. Check doctor details");
            Console.WriteLine("3. List all patients");
            Console.WriteLine("4. Check patient details");
            Console.WriteLine("5. Add doctor");
            Console.WriteLine("6. Add patient");
            Console.WriteLine("7. Exit to login");
            Console.WriteLine("8. Exit System");

        string choice = Console.ReadLine() ?? "";
            switch (choice)
            {
                case "1":
                    ListDoctors();
                    break;
                case "2":
                    ListDoctorDetail();
                    break;
                case "3":
                    ListPatients();
                    break;
                case "4":
                    ListPatientDetail();
                    break;
                case "5":
                    AddDoctor();
                    break;
                case "6":
                    AddPatient();
                    break;
                case "7":
                    Logout();
                    running = false;
                    break;
                case "8":
                    Exit();
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    Console.ReadKey();
                    break;
            }

        }
    }

public void ListDoctors()
{
    Program.DisplayHeader("All Doctors", "All doctors registered to the DOTNET Hospital System");

    string[] lines = File.ReadAllLines("doctors.txt");


    Console.WriteLine("┌─────────────────────────┬─────────────────────────────────┬─────────────┬────────────────────────────┐");

   
    Console.WriteLine("│         Name            │         Email Address           │    Phone    │          Address           │");

  
    Console.WriteLine("├─────────────────────────┼─────────────────────────────────┼─────────────┼────────────────────────────┤");

    foreach (string line in lines)
    {
        string[] parts = line.Split(',');
        Console.WriteLine($"│{parts[1],-25}│{parts[3],-33}│{parts[4],-13}│{parts[2],-28}│");
    }

  
    Console.WriteLine("└─────────────────────────┴─────────────────────────────────┴─────────────┴────────────────────────────┘");

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

public void ListDoctorDetail()
{
    bool keepTrying = true;
    
    while (keepTrying)
    {
        Program.DisplayHeader("Doctor Details", "Please enter the ID of the doctor who's details you are checking. Or press n to return to menu");

        Console.Write("Enter Doctor ID: ");
        string doctorID = Console.ReadLine() ?? "";
        
        // Check if user wants to go back
        if (doctorID.ToLower() == "n")
        {
            keepTrying = false;
            continue;
        }
        
        Console.WriteLine("Details for " + doctorID);
        Doctor doctor = Program.GetDoctor(doctorID);
        
        if (doctor != null)
        {
            // Display doctor details
            Console.WriteLine("┌─────────────────────┬───────────────────────┬──────────────┬────────────────────────────┐");
            Console.WriteLine("│       Name          │     Email Address     │    Phone     │          Address           │");
            Console.WriteLine("├─────────────────────┼───────────────────────┼──────────────┼────────────────────────────┤");
            Console.WriteLine($"│{doctor.UserName,-21}│{doctor.UserEmail,-23}│{doctor.UserPhone,-14}│{doctor.UserAddress,-28}│");
            Console.WriteLine("└─────────────────────┴───────────────────────┴──────────────┴────────────────────────────┘");
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            keepTrying = false; // Exit after successful display
        }
        else
        {
            Console.WriteLine("Doctor not found.");
            Console.Write("Do you want to try again? (y/n): ");
            string? retry = Console.ReadLine();

            if (retry?.ToLower() != "y")
            {
                keepTrying = false;
            }
            // If they choose 'y', the loop continues and asks for ID again
        }
    }
}

   public void ListPatients()
{
    Program.DisplayHeader("All Patients", "All patients registered to the DOTNET Hospital Management System");

    string[] lines = File.ReadAllLines("patients.txt");

    
    Console.WriteLine("─────────────────────┬─────────────────────┬─────────────────────────────────┬──────────────┬────────────────────────────┐");

    Console.WriteLine("       Patient       │       Doctor        │         Email Address           │    Phone     │          Address           │");

    
    Console.WriteLine("─────────────────────┼─────────────────────┼─────────────────────────────────┼──────────────┼────────────────────────────┤");

    foreach (string line in lines)
    {
        string[] parts = line.Split(',');
        List<AppointInfo> patientAppointments = Program.FindMatch(parts[0]);
        // Get doctor name from first appointment, or show "No Doctor" if none
        string doctorName = patientAppointments.Count > 0 ? patientAppointments[0].DoctorName : "No Doctor";
        Console.WriteLine($"│{parts[1],-21}│{doctorName,-21}│{parts[3],-33}│{parts[4],-14}│{parts[2],-28}│");
    }

  
    Console.WriteLine("─────────────────────┴─────────────────────┴─────────────────────────────────┴──────────────┴────────────────────────────┘");

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

public void ListPatientDetail()
{
    bool keepTrying = true;
    
    while (keepTrying)
    {
        Program.DisplayHeader("Patient Details", "Please enter the ID of the patient who's details you are checking. Or press n to return to menu");

        Console.Write("Enter Patient ID: ");
        string patientID = Console.ReadLine() ?? "";
        
        // Check if user wants to go back
        if (patientID.ToLower() == "n")
        {
            keepTrying = false;
            continue;
        }
        
        Console.WriteLine("Details for " + patientID);
        Patient patient = Program.GetPatient(patientID);
        
        if (patient != null)
        {
            // Display patient details
            Console.WriteLine("┌──────────────────┬─────────────────────────┬─────────────────────────────────┬─────────────┬──────────────────────────┐");
            Console.WriteLine("│     Patient      │         Doctor          │         Email Address           │    Phone    │         Address          │");
            Console.WriteLine("├──────────────────┼─────────────────────────┼─────────────────────────────────┼─────────────┼──────────────────────────┤");
            Console.WriteLine($"│{patient.UserName,-18}│{UserName,-25}│{patient.UserEmail,-33}│{patient.UserPhone,-13}│{patient.UserAddress,-26}│");
            Console.WriteLine("└──────────────────┴─────────────────────────┴─────────────────────────────────┴─────────────┴──────────────────────────┘");
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            keepTrying = false; // Exit after successful display
        }
        else
        {
            Console.WriteLine("Patient not found.");
            Console.Write("Do you want to try again? (y/n): ");
            string? retry = Console.ReadLine();

            if (retry?.ToLower() != "y")
            {
                keepTrying = false;
            }
            // If they choose 'y', the loop continues and asks for ID again
        }
    }
}
// Add GetValidInput as a private method in my class for common use
private string GetValidInput(string prompt)
{
    string input;
    do
    {
        Console.Write(prompt);
        input = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    } while (string.IsNullOrWhiteSpace(input));
    return input;
}

// Updated AddDoctor method 
public void AddDoctor()
{
    Program.DisplayHeader("Add Doctor", "Registering a new doctor with the DOTNET Hospital Management System");
    string doctorID = Program.GenerateUniqueID("doctors.txt");

    string firstName = GetValidInput("First Name: ");
    string lastName = GetValidInput("Last Name: ");
    string email = GetValidInput("Email: ");
    string phone = GetValidInput("Phone: ");
    string streetNumber = GetValidInput("Street Number: ");
    string street = GetValidInput("Street: ");
    string city = GetValidInput("City: ");
    string state = GetValidInput("State: ");

    string fullName = $"Dr. {firstName} {lastName}";
    string fullAddress = $"{streetNumber} {street}, {city}, {state}";

    string defaultPass = "doctor123";

    try
    {
        string doctorAdd = $"{doctorID},{fullName},{fullAddress},{email},{phone}";
        File.AppendAllText("doctors.txt", doctorAdd + "\n");
        
        string credentialAdd = $"{doctorID},{defaultPass},doctor";
        File.AppendAllText("credentials.txt", credentialAdd + "\n");

        Console.WriteLine($"\n{fullName} has been successfully added to the system!");
        Console.WriteLine($"Doctor ID: {doctorID}");
        Console.WriteLine($"Default Password: {defaultPass}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error adding doctor: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// AddPatient method using the same validation
public void AddPatient()
{
    Program.DisplayHeader("Add Patient", "Registering a new patient with the DOTNET Hospital Management System");
    string patientID = Program.GenerateUniqueID("patients.txt");

    string firstName = GetValidInput("First Name: ");
    string lastName = GetValidInput("Last Name: ");
    string email = GetValidInput("Email: ");
    string phone = GetValidInput("Phone: ");
    string streetNumber = GetValidInput("Street Number: ");
    string street = GetValidInput("Street: ");
    string city = GetValidInput("City: ");
    string state = GetValidInput("State: ");

    string fullName = $"{firstName} {lastName}";
    string fullAddress = $"{streetNumber} {street}, {city}, {state}";

    string defaultPass = "patient123";

    try
    {
        string patientAdd = $"{patientID},{fullName},{fullAddress},{email},{phone}";
        File.AppendAllText("patients.txt", patientAdd + "\n");
        
        string credentialAdd = $"{patientID},{defaultPass},patient";
        File.AppendAllText("credentials.txt", credentialAdd + "\n");

        Console.WriteLine($"\n{fullName} has been successfully added to the system!");
        Console.WriteLine($"Patient ID: {patientID}");
        Console.WriteLine($"Default Password: {defaultPass}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error adding patient: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

    


}


public static class UserDisplayExtensions
{
    // Common method for displaying user info in standard 4-column table
    public static void DisplayUserTable(this User user, string headerTitle = "User Details")
    {
        Program.DisplayHeader(headerTitle);
        
        Console.WriteLine("┌───────────────────────────┬─────────────────────────────────┬──────────────┬──────────────────────────────┐");
        Console.WriteLine("│           Name            │         Email Address           │    Phone     │           Address            │");
        Console.WriteLine("├───────────────────────────┼─────────────────────────────────┼──────────────┼──────────────────────────────┤");
        Console.WriteLine($"│ {user.UserName,-25} │ {user.UserEmail,-31} │ {user.UserPhone,-12} │ {user.UserAddress,-28} │");
        Console.WriteLine("└───────────────────────────┴─────────────────────────────────┴──────────────┴──────────────────────────────┘");
        
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
// Main program class containing application entry point and utility methods
class Program
{
    // Application entry point - handles login and user session management
    static void Main()
    {
        bool exitSystem = false;
        
        while (!exitSystem)
        {
            bool loginSuccessful = false;
            while (!loginSuccessful)
            {
                DisplayHeader("Login");

                Console.Write("ID: ");
                string? UserID = Console.ReadLine();

                Console.Write("Password: ");
                string? UserPassW = ReadMaskedPassword();

                if (UserID == null || UserPassW == null)
                {
                    Console.WriteLine("Invalid input!");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                var (isValid, userType) = CheckCredentials(UserID, UserPassW);

                if (isValid)
                {
                    Console.WriteLine("Login Successful!");
                    loginSuccessful = true;

                    if (userType == "P")
                    {
                        // Using the using statement to ensure proper disposal
                        using (Patient currentPatient = GetPatient(UserID))
                        {
                            if (currentPatient != null)
                            {
                                currentPatient.ShowMenu();
                                // After ShowMenu returns, we'll go back to the login screen
                                // unless the Exit method was called which terminates the program
                                
                                // The using statement will automatically call Dispose() when this block exits
                                // which triggers our garbage collection example
                            }
                        }
                        
                        // At this point, the Patient object has been disposed and resources freed
                        Console.WriteLine("Patient session completed and resources cleaned up.");
                    }
                    else if (userType == "D")
                    {
                        Doctor currentDoctor = GetDoctor(UserID);
                        if (currentDoctor != null)
                        {
                            currentDoctor.ShowMenu();
                            
                        }
                    }
                    else if (userType == "A")
                    {
                        Administrator currentAdmin = GetAdmin(UserID);
                        if (currentAdmin != null)
                        {
                            currentAdmin.ShowMenu();
                            
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Credentials! Access denied.");
                    Console.Write("Do you want to try again? (y/n): ");
                    string? retry = Console.ReadLine();

                    if (retry?.ToLower() == "y")
                    {
                        Console.Clear();
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("See you next time!");
                        exitSystem = true;
                        break;
                    }
                }
            }
        }
    }


    // Securely reads a password from console while masking input with asterisks
    static string ReadMaskedPassword()
    {
        string Password = "";
        ConsoleKeyInfo key;

        do
        {
            key = Console.ReadKey(true); //hide the input
            if (key.Key != ConsoleKey.Enter)
            {
                Password += key.KeyChar;
                Console.Write("*"); // Show asterisk
            }
        }

        while (key.Key != ConsoleKey.Enter);

        Console.WriteLine(); // New line after password
        return Password;
    }



    // Validates user credentials and returns user type if valid
    // Returns a tuple with (isValid, userType) where userType is P, D, or A
    static (bool isValid, string userType) CheckCredentials(string UserID, string UserPassW)
    {
        try
        {
            string[] lines = File.ReadAllLines("credentials.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length == 3)
                {
                    string ID = parts[0].Trim();
                    string Password = parts[1].Trim();
                    string identity = parts[2].Trim();

                    if (UserID == ID && UserPassW == Password)
                    {
                        string userType;
                        if (identity == "doctor")
                        {
                            userType = "D";
                        }
                        else if (identity == "patient") 
                        {
                            userType = "P";
                        }
                        else
                        {
                            userType = "A";
                        }
                        return (true, userType);
                    }
                }
            }

            return (false, "");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: credentials.txt file not found!");
            return (false, "");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
            return (false, "");
        }
    }

    // Retrieves all appointments for a specific patient from appointments.txt
    public static List<AppointInfo> FindMatch(string UserID)
    {
        string[] lines = File.ReadAllLines("appointments.txt");

        List<AppointInfo> appointments = new List<AppointInfo>();

        foreach (string line in lines)
        {
            string[] parts = line.Split(',');

            if (parts.Length >= 5 && parts[2] == UserID)
            {
                AppointInfo appointment = new AppointInfo(parts[0], parts[2], parts[3], parts[1], parts[4]);
                appointments.Add(appointment);
            }
        }

        return appointments;

    }

    // Retrieves all appointments for a specific doctor from appointments.txt
    public static List<AppointInfo> FindMatchByDoctor(string doctorID)
    {
        string[] lines = File.ReadAllLines("appointments.txt");
        List<AppointInfo> appointments = new List<AppointInfo>();

        foreach (string line in lines)
        {
            string[] parts = line.Split(',');

            if (parts.Length >= 5 && parts[0] == doctorID)
            {
                AppointInfo appointment = new AppointInfo(parts[0], parts[2], parts[3], parts[1], parts[4]);
                appointments.Add(appointment);
            }
        }

        return appointments;
    }
    // Displays a consistent header with the application name and a title
    public static void DisplayHeader(string Title)
    {
        Console.Clear();
        Console.WriteLine(" DOTNET Hospital Management System");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine(Title);
        Console.WriteLine("_______________________________________");

    }
    // Displays a consistent header with the application name, title and subtitle
    public static void DisplayHeader(string Title, string subtitle)
    {
        Console.Clear();
        Console.WriteLine(" DOTNET Hospital Management System");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine(Title);
        Console.WriteLine("_______________________________________");
        Console.WriteLine(subtitle);
        Console.WriteLine(" ");

    }

    // Get Patient information
    public static Patient GetPatient(string userID)
    {
        try
        {
            string[] lines = File.ReadAllLines("patients.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length >= 5 && parts[0].Trim() == userID)
                {
                    return new Patient(
                        parts[0].Trim(), // UserID
                        parts[1].Trim(), // UserName  
                        parts[2].Trim(), // UserAddress
                        parts[3].Trim(), // UserEmail
                        parts[4].Trim()  // UserPhone
                    );
                }
            }

            return null; // Not found
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
            return null;
        }
    }

    public static Doctor GetDoctor(string userID)
    {

        try
        {
            string[] lines = File.ReadAllLines("doctors.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length >= 5 && parts[0].Trim() == userID)
                {
                    return new Doctor(
                        parts[0].Trim(), // UserID
                        parts[1].Trim(), // UserName  
                        parts[2].Trim(), // UserAddress
                        parts[3].Trim(), // UserEmail
                        parts[4].Trim()  // UserPhone
                    );
                }
            }

            return null; // Not found
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
            return null;
        }
        // Similar implementation but reads "doctors.txt" and returns Doctor object
    }

    static Administrator GetAdmin(string userID)
    {

        try
        {
            string[] lines = File.ReadAllLines("administrators.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length >= 5 && parts[0].Trim() == userID)
                {
                    return new Administrator(
                        parts[0].Trim(), // UserID
                        parts[1].Trim(), // UserName  
                        parts[2].Trim(), // UserAddress
                        parts[3].Trim(), // UserEmail
                        parts[4].Trim()  // UserPhone
                    );
                }
            }

            return null; // Not found
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
            return null;
        }

    }
        
    //to generate random id for admin to add user
public static string GenerateUniqueID(string fileName)
{
    Random random = new Random();
    string newID;
    
    do
    {
        // Generate a 5-digit ID 
        newID = random.Next(20000, 99999).ToString();
    }
    while (IDExists(newID, fileName)); //while false, execute do, while true, stop while loop
    
    return newID;
}

static bool IDExists(string id, string fileName)
{
    try
    {
        if (!File.Exists(fileName)) return false;
        
        string[] lines = File.ReadAllLines(fileName);
        foreach (string line in lines)
        {
            string[] parts = line.Split(',');
            if (parts.Length > 0 && parts[0].Trim() == id)
            {
                return true;
            }
        }
        return false;
    }
    catch //skipped when try no errors
    {
        return false;
    }
}




    }



