using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HealthCenterInventory
{
    // Stores one barangay health center: its ID, name and address.
    class Barangay
    {
        private string barangayID;
        private string barangayName;
        private string address;

        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string BarangayName
        {
            get
            {
                return barangayName;
            }
            set
            {
                barangayName = value;
            }
        }
        public string Address
        {
            get
            {
                return address;
            }
            set
            {
                address = value;
            }
        }
    }

    // Stores one account: username, password, full name, role and the barangay the user belongs to.
    class User
    {
        private string username;
        private string password;
        private string fullName;
        private string role;
        private string barangayID;

        public string Username
        {
            get
            {
                return username;
            }
            set
            {
                username = value;
            }
        }
        public string Password
        {
            get
            {
                return password;
            }
            set
            {
                password = value;
            }
        }
        public string FullName
        {
            get
            {
                return fullName;
            }
            set
            {
                fullName = value;
            }
        }
        public string Role
        {
            get
            {
                return role;
            }
            set
            {
                role = value;
            }
        }
        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
    }

    // Abstract base class. Holds the data and checks shared by all medicine types. Each child class must override GetStorage().
    abstract class Medicine
    {
        private string barangayID;
        private string medID;
        private string name;
        private int quantity;
        private int minLevel;
        private DateTime expDate;
        private string category;
        private string supplier;
        private string strength;

        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string MedID
        {
            get
            {
                return medID;
            }
            set
            {
                medID = value;
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public int Quantity
        {
            get
            {
                return quantity;
            }
            set
            {
                quantity = value;
            }
        }
        public int MinLevel
        {
            get
            {
                return minLevel;
            }
            set
            {
                minLevel = value;
            }
        }
        public DateTime ExpDate
        {
            get
            {
                return expDate;
            }
            set
            {
                expDate = value;
            }
        }
        public string Category
        {
            get
            {
                return category;
            }
            set
            {
                category = value;
            }
        }
        public string Supplier
        {
            get
            {
                return supplier;
            }
            set
            {
                supplier = value;
            }
        }

        public string Strength
        {
            get
            {
                return strength;
            }
            set
            {
                strength = value;
            }
        }

        public string GetDetails()
        {
            return $"Strength: {strength}";
        }

        public abstract string GetStorage();
        public bool IsLowStock()
        {
            return quantity <= minLevel;
        }
        public bool IsExpiringSoon()
        {
            TimeSpan daysLeft = expDate - DateTime.Now;
            return daysLeft.TotalDays <= 90 && daysLeft.TotalDays >= 0;
        }
        public bool IsExpired()
        {
            return expDate < DateTime.Now;
        }
        public string GetStatus()
        {
            if (IsExpired())
                return "EXPIRED";
            else if (IsExpiringSoon())
                return "Expiring Soon";
            else if (IsLowStock())
                return "Low Stock";
            else
                return "Good";
        }
    }

    // Child of Medicine for tablets. Overrides GetStorage() with the storage advice for tablets.
    class Tablet : Medicine
    {
        public Tablet()
        {
            Category = "TABLET";
        }

        public override string GetStorage()
        {
            return "Cool, dry place below 30 C. Keep away from sunlight and moisture.";
        }
    }

    // Child of Medicine for liquids. Overrides GetStorage() with the storage advice for liquids.
    class Liquid : Medicine
    {
        public Liquid()
        {
            Category = "LIQUID";
        }

        public override string GetStorage()
        {
            return "Cool place (15-25 C), tightly closed, away from sunlight. Do not freeze.";
        }
    }

    // Child of Medicine for capsules. Overrides GetStorage() with the storage advice for capsules.
    class Capsule : Medicine
    {
        public Capsule()
        {
            Category = "CAPSULE";
        }

        public override string GetStorage()
        {
            return "Cool, dry place below 30 C, tightly closed, away from heat and humidity.";
        }
    }

    // Child of Medicine for ointments. Overrides GetStorage() with the storage advice for ointments.
    class Ointment : Medicine
    {
        public Ointment()
        {
            Category = "OINTMENT";
        }

        public override string GetStorage()
        {
            return "Below 25 C, tube tightly closed, away from heat and sunlight. Do not freeze.";
        }
    }

    // Stores one record of medicine given, stock received or a service done for a patient.
    class Transaction
    {
        private string transID;
        private DateTime date;
        private string barangayID;
        private string type;
        private string medName;
        private int quantity;
        private string patient;
        private string doneBy;

        public string TransID
        {
            get
            {
                return transID;
            }
            set
            {
                transID = value;
            }
        }
        public DateTime Date
        {
            get
            {
                return date;
            }
            set
            {
                date = value;
            }
        }
        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }
        public string MedName
        {
            get
            {
                return medName;
            }
            set
            {
                medName = value;
            }
        }
        public int Quantity
        {
            get
            {
                return quantity;
            }
            set
            {
                quantity = value;
            }
        }
        public string Patient
        {
            get
            {
                return patient;
            }
            set
            {
                patient = value;
            }
        }
        public string DoneBy
        {
            get
            {
                return doneBy;
            }
            set
            {
                doneBy = value;
            }
        }
    }

    // Stores one equipment or service item of a health center, with its units and status.
    class Equipment
    {
        private string barangayID;
        private string equipID;
        private string name;
        private int units;
        private string status;

        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string EquipID
        {
            get
            {
                return equipID;
            }
            set
            {
                equipID = value;
            }
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public int Units
        {
            get
            {
                return units;
            }
            set
            {
                units = value;
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
            }
        }
    }

    // Stores one patient request for medicine, a checkup or equipment, and its status.
    class Request
    {
        private string requestID;
        private DateTime date;
        private string barangayID;
        private string patient;
        private string need;
        private string detail;
        private int quantity;
        private string status;

        public string RequestID
        {
            get
            {
                return requestID;
            }
            set
            {
                requestID = value;
            }
        }
        public DateTime Date
        {
            get
            {
                return date;
            }
            set
            {
                date = value;
            }
        }
        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string Patient
        {
            get
            {
                return patient;
            }
            set
            {
                patient = value;
            }
        }
        public string Need
        {
            get
            {
                return need;
            }
            set
            {
                need = value;
            }
        }
        public string Detail
        {
            get
            {
                return detail;
            }
            set
            {
                detail = value;
            }
        }
        public int Quantity
        {
            get
            {
                return quantity;
            }
            set
            {
                quantity = value;
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
            }
        }
    }

    // Stores one health check result of a patient (weight, height, blood pressure, sugar level, pulse or pregnancy test).
    class HealthRecord
    {
        private string recordID;
        private DateTime date;
        private string barangayID;
        private string patient;
        private string type;
        private string result;
        private string status;
        private string recordedBy;

        public string RecordID
        {
            get
            {
                return recordID;
            }
            set
            {
                recordID = value;
            }
        }
        public DateTime Date
        {
            get
            {
                return date;
            }
            set
            {
                date = value;
            }
        }
        public string BarangayID
        {
            get
            {
                return barangayID;
            }
            set
            {
                barangayID = value;
            }
        }
        public string Patient
        {
            get
            {
                return patient;
            }
            set
            {
                patient = value;
            }
        }
        public string Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }
        public string Result
        {
            get
            {
                return result;
            }
            set
            {
                result = value;
            }
        }
        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
            }
        }
        public string RecordedBy
        {
            get
            {
                return recordedBy;
            }
            set
            {
                recordedBy = value;
            }
        }
    }

    // Main class. Holds all the lists, the file paths and every static method of the program.
    class Program
    {
        // Lists that keep all records in memory while the program runs. They are written to the files by SaveData() and filled by LoadData().
        static List<Barangay> barangayList = new List<Barangay>();
        static List<User> userList = new List<User>();
        static List<Medicine> medicineList = new List<Medicine>();
        static List<Transaction> transactionList = new List<Transaction>();
        static List<Equipment> equipmentList = new List<Equipment>();
        static List<Request> requestList = new List<Request>();
        static List<HealthRecord> healthList = new List<HealthRecord>();

        // Paths of the 7 text files. They are in the same folder as the program.
        static string barangayFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Barangays.txt");
        static string userFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Users.txt");
        static string medFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Medicines.txt");
        static string transFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Transactions.txt");
        static string equipFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Equipment.txt");
        static string requestFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "List of Requests.txt");
        static string healthFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Health Records.txt");

        // Names of the equipment and services every barangay starts with.
        static string[] defaultEquipment = { "Wheelchair", "Blood Pressure Checking", "Sugar Level Checking", "Human Weighing Scale", "Height Scale", "Nebulizer", "Stretcher", "Gloves", "Masks", "Pulse Oximeter", "Doppler (Ultrasound)", "Pregnancy Test" };

        // The user who is logged in now. It is null when nobody is logged in.
        static User currentUser = null;
        // Number of table rows shown on one page.
        static int pageSize = 15;

        // Starts the program: loads the data files, runs first-time setup if there are no users, shows the login menu and saves the data on exit.
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            try
            {
                Console.OutputEncoding = new UTF8Encoding(false);
                Console.Title = "Barangay Health Center Medicine Inventory System";
            }
            catch (Exception)
            {
            }

            LoadData();

            if (userList.Count == 0)
            {
                FirstTimeSetup();
            }

            LoginMenu();

            SaveData();
            WriteSuccess("\nData saved successfully. Goodbye!");
        }

        // Shows the first menu (Login, Register as Patient, Exit) and repeats until the user exits.
        static void LoginMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader("LOGIN");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register as Patient");
                Console.WriteLine("0. Exit");
                string choice = ReadText("\nEnter your choice (0-2): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Login();
                            break;
                        case "2":
                            RegisterPatient();
                            Pause();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                    Pause();
                }

                SaveData();
            }
        }

        // Asks for username and password (3 attempts) and sets currentUser if they are correct.
        static void Login()
        {
            ShowHeader("LOGIN");
            int attempts = 0;
            while (attempts < 3)
            {
                string username = ReadText("Username: ");
                string password = ReadPassword("Password: ");

                User found = FindUser(username);
                if (found != null && found.Password == password)
                {
                    currentUser = found;
                    OpenRoleMenu();
                    currentUser = null;
                    return;
                }

                attempts = attempts + 1;
                WriteError($"Invalid username or password. Attempts left: {3 - attempts}");
            }

            WriteError("Too many failed attempts.");
            Pause();
        }

        // Opens the menu that matches the role of the logged-in user.
        static void OpenRoleMenu()
        {
            if (currentUser.Role == "Municipal/City Health Worker President")
                MunicipalMenu();
            else if (currentUser.Role == "Barangay Health Worker President")
                BarangayPresidentMenu();
            else if (currentUser.Role == "Health Worker")
                WorkerMenu();
            else
                PatientMenu();
        }

        // Lets a new patient create an account and choose a barangay.
        static void RegisterPatient()
        {
            ShowHeader("PATIENT REGISTRATION");
            ViewBarangays();

            string barangayID = ReadText("Enter the Barangay ID where you live: ").ToUpper();
            if (FindBarangay(barangayID) == null)
            {
                WriteError("Barangay not found.");
                return;
            }

            string username = ReadText("Choose a username: ");
            if (username == "")
            {
                Console.WriteLine("Username is required.");
                return;
            }
            if (FindUser(username) != null)
            {
                WriteError("Username already exists.");
                return;
            }

            string password = ReadPassword("Choose a password: ");
            if (password == "")
            {
                Console.WriteLine("Password is required.");
                return;
            }

            string fullName = ReadText("Full name: ");
            if (fullName == "")
            {
                Console.WriteLine("Full name is required.");
                return;
            }

            foreach (User u in userList)
            {
                if (u.Role == "Patient" && u.BarangayID == barangayID && u.FullName.ToLower() == fullName.ToLower())
                {
                    WriteError("You already have an account in this barangay. Only one account is allowed per patient.");
                    return;
                }
            }

            AddUserRecord(username, password, fullName, "Patient", barangayID);
            WriteSuccess($"Patient account created for {GetBarangayName(barangayID)}. You can now login.");
        }

        // Menu of the Municipal/City Health Worker President: barangays, accounts, central inventory, alerts, reports and graphs.
        static void MunicipalMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader("MUNICIPAL/CITY HEALTH WORKER PRESIDENT MENU - ALL BARANGAYS");
                ShowSection("BARANGAYS AND ACCOUNTS");
                Console.WriteLine("1. Add Barangay Health Center");
                Console.WriteLine("2. View All Barangays");
                Console.WriteLine("3. Create Barangay Health Worker President Account");
                Console.WriteLine("4. View All Accounts");
                ShowSection("INVENTORY AND EQUIPMENT");
                Console.WriteLine("5. Centralized Medicine Inventory (All Barangays)");
                Console.WriteLine("6. Equipment and Services List (All Barangays)");
                Console.WriteLine("7. Alerts (Expiring, Expired, Low Stock)");
                ShowSection("REPORTS AND GRAPHS");
                Console.WriteLine("8. Generate Report (Daily, Monthly, Yearly)");
                Console.WriteLine("9. Patient Report (Patients Assisted)");
                Console.WriteLine("10. Bar Graph: Patients Assisted (Monthly, Yearly)");
                Console.WriteLine("11. Bar Graph: Available Medicine Stock");
                Console.WriteLine("0. Logout");
                string choice = ReadText("\nEnter your choice (0-11): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddBarangay();
                            break;
                        case "2":
                            ViewBarangays();
                            break;
                        case "3":
                            CreateBarangayPresident();
                            break;
                        case "4":
                            ViewUsers();
                            break;
                        case "5":
                            ViewInventory(AskBarangayFilter());
                            break;
                        case "6":
                            ViewEquipment(AskBarangayFilter());
                            break;
                        case "7":
                            CheckAlerts(AskBarangayFilter());
                            break;
                        case "8":
                            GenerateReport(AskBarangayFilter(), false);
                            break;
                        case "9":
                            GenerateReport(AskBarangayFilter(), true);
                            break;
                        case "10":
                            ShowPatientGraph(AskBarangayFilter());
                            break;
                        case "11":
                            ShowStockGraph(AskBarangayFilter());
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                }

                SaveData();
                if (choice != "0")
                {
                    Pause();
                }
            }
        }

        // Menu of the Barangay Health Worker President: health worker accounts, patients, inventory, alerts, reports and graphs.
        static void BarangayPresidentMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader($"BARANGAY HEALTH WORKER PRESIDENT MENU - {GetBarangayName(currentUser.BarangayID)}");
                ShowSection("ACCOUNTS");
                Console.WriteLine("1. Create Health Worker Account");
                Console.WriteLine("2. View Health Workers");
                Console.WriteLine("3. View Registered Patients");
                ShowSection("INVENTORY AND EQUIPMENT");
                Console.WriteLine("4. View Medicine Inventory");
                Console.WriteLine("5. View Equipment and Services List");
                Console.WriteLine("6. Alerts (Expiring, Expired, Low Stock)");
                ShowSection("REPORTS AND GRAPHS");
                Console.WriteLine("7. Generate Report (Daily, Monthly, Yearly)");
                Console.WriteLine("8. Patient Report (Patients Assisted)");
                Console.WriteLine("9. Bar Graph: Patients Assisted (Monthly, Yearly)");
                Console.WriteLine("10. Bar Graph: Available Medicine Stock");
                Console.WriteLine("0. Logout");
                string choice = ReadText("\nEnter your choice (0-10): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            CreateWorkerAccount();
                            break;
                        case "2":
                            ViewWorkers();
                            break;
                        case "3":
                            ViewPatients();
                            break;
                        case "4":
                            ViewInventory(currentUser.BarangayID);
                            break;
                        case "5":
                            ViewEquipment(currentUser.BarangayID);
                            break;
                        case "6":
                            CheckAlerts(currentUser.BarangayID);
                            break;
                        case "7":
                            GenerateReport(currentUser.BarangayID, false);
                            break;
                        case "8":
                            GenerateReport(currentUser.BarangayID, true);
                            break;
                        case "9":
                            ShowPatientGraph(currentUser.BarangayID);
                            break;
                        case "10":
                            ShowStockGraph(currentUser.BarangayID);
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                }

                SaveData();
                if (choice != "0")
                {
                    Pause();
                }
            }
        }

        // Menu of the Health Worker: medicine, equipment, patient requests, alerts, reports, graphs, health records and delete medicine.
        static void WorkerMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader($"HEALTH WORKER MENU - {GetBarangayName(currentUser.BarangayID)}");
                ShowSection("MEDICINE MANAGEMENT");
                Console.WriteLine("1. Add New Medicine");
                Console.WriteLine("2. Receive New Stock");
                Console.WriteLine("3. Give Medicine to Patient");
                ShowSection("INVENTORY AND EQUIPMENT");
                Console.WriteLine("4. View Medicine Inventory");
                Console.WriteLine("5. Search Medicine");
                Console.WriteLine("6. Medicine Storage Guide");
                Console.WriteLine("7. Equipment and Services");
                ShowSection("PATIENT SERVICES");
                Console.WriteLine("8. View Patient Requests");
                Console.WriteLine("9. Serve Patient Request");
                ShowSection("ALERTS, REPORTS AND GRAPHS");
                Console.WriteLine("10. Alerts (Expiring, Expired, Low Stock)");
                Console.WriteLine("11. Generate Report (Daily, Monthly, Yearly)");
                Console.WriteLine("12. Patient Report (Patients Assisted)");
                Console.WriteLine("13. Bar Graph: Patients Assisted (Monthly, Yearly)");
                Console.WriteLine("14. Bar Graph: Available Medicine Stock");
                ShowSection("PATIENTS");
                Console.WriteLine("15. View Registered Patients");
                Console.WriteLine("16. Patient Health Records (Weight, Height, Blood Pressure, Sugar Level, Pulse, Pregnancy Test)");
                ShowSection("DELETE RECORDS");
                Console.WriteLine("17. Delete Medicine");
                Console.WriteLine("0. Logout");
                string choice = ReadText("\nEnter your choice (0-17): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddMedicine();
                            break;
                        case "2":
                            ReceiveStock();
                            break;
                        case "3":
                            GiveMedicine();
                            break;
                        case "4":
                            ViewInventory(currentUser.BarangayID);
                            break;
                        case "5":
                            SearchMedicine(currentUser.BarangayID);
                            break;
                        case "6":
                            ViewStorageGuide();
                            break;
                        case "7":
                            EquipmentMenu();
                            break;
                        case "8":
                            ViewRequests();
                            break;
                        case "9":
                            ServeRequest();
                            break;
                        case "10":
                            CheckAlerts(currentUser.BarangayID);
                            break;
                        case "11":
                            GenerateReport(currentUser.BarangayID, false);
                            break;
                        case "12":
                            GenerateReport(currentUser.BarangayID, true);
                            break;
                        case "13":
                            ShowPatientGraph(currentUser.BarangayID);
                            break;
                        case "14":
                            ShowStockGraph(currentUser.BarangayID);
                            break;
                        case "15":
                            ViewPatients();
                            break;
                        case "16":
                            ViewPatientHealthRecords();
                            break;
                        case "17":
                            DeleteMedicine();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                }

                SaveData();
                if (choice != "0" && choice != "7")
                {
                    Pause();
                }
            }
        }

        // Sub-menu of the Health Worker for viewing, adding and updating equipment and assisting a patient.
        static void EquipmentMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader($"EQUIPMENT AND SERVICES MENU - {GetBarangayName(currentUser.BarangayID)}");
                Console.WriteLine("1. View Equipment and Services List");
                Console.WriteLine("2. Add Equipment");
                Console.WriteLine("3. Update Equipment (Units and Status)");
                Console.WriteLine("4. Assist Patient with Equipment or Service (records Weight, Height, Blood Pressure, Sugar Level, Pulse, Pregnancy Test)");
                Console.WriteLine("0. Back");
                string choice = ReadText("\nEnter your choice (0-4): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ViewEquipment(currentUser.BarangayID);
                            break;
                        case "2":
                            AddEquipment();
                            break;
                        case "3":
                            UpdateEquipment();
                            break;
                        case "4":
                            AssistWithEquipment();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                }

                SaveData();
                if (choice != "0")
                {
                    Pause();
                }
            }
        }

        // Menu of the Patient: view medicines, make requests, and see own history and health records.
        static void PatientMenu()
        {
            bool running = true;
            while (running)
            {
                ShowHeader($"PATIENT MENU - {GetBarangayName(currentUser.BarangayID)}");
                ShowSection("MEDICINES AND SERVICES");
                Console.WriteLine("1. View Available Medicines (All Barangays)");
                Console.WriteLine("2. Search Medicine");
                Console.WriteLine("3. Equipment and Services in My Health Center");
                Console.WriteLine("4. What I Need (Medicine, Checkups, Equipment)");
                ShowSection("MY RECORDS");
                Console.WriteLine("5. My Requests");
                Console.WriteLine("6. My History (Medicine and Services)");
                Console.WriteLine("7. My Health Records (Weight, Height, Blood Pressure, Sugar Level, Pulse, Pregnancy Test)");
                Console.WriteLine("0. Logout");
                string choice = ReadText("\nEnter your choice (0-7): ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowCatalog("");
                            break;
                        case "2":
                            ShowCatalog(ReadText("Enter medicine name or category: "));
                            break;
                        case "3":
                            ViewEquipment(currentUser.BarangayID);
                            break;
                        case "4":
                            RequestNeed();
                            break;
                        case "5":
                            ViewMyRequests();
                            break;
                        case "6":
                            ShowMyHistory();
                            break;
                        case "7":
                            ViewMyHealthRecords();
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteError($"Error: {ex.Message}");
                }

                SaveData();
                if (choice != "0")
                {
                    Pause();
                }
            }
        }

        // Creates a new barangay health center and adds it to the barangay list.
        static void AddBarangay()
        {
            ShowHeader("ADD BARANGAY HEALTH CENTER");
            string name = ReadText("Barangay name: ");
            if (name == "")
            {
                Console.WriteLine("Barangay name is required.");
                return;
            }

            foreach (Barangay b in barangayList)
            {
                if (b.BarangayName.ToLower() == name.ToLower())
                {
                    WriteError("This barangay is already registered.");
                    return;
                }
            }

            string address = ReadText("Health center address: ");

            string id = NextBarangayID();
            AddBarangayRecord(id, name, address);
            WriteSuccess($"Barangay added successfully. Barangay ID: {id}");
            Console.WriteLine("No equipment or stock was added. The health workers of this barangay will add them.");
            Console.WriteLine("Next step: create its Barangay Health Worker President account.");
        }

        // Shows all barangays in a table.
        static void ViewBarangays()
        {
            ShowHeader("BARANGAY HEALTH CENTERS");
            string[] headers = { "Barangay ID", "Barangay", "Health Center Address", "Barangay Health Worker President", "Workers", "Patients", "Medicines" };
            int[] widths = { 11, 20, 30, 32, 7, 8, 9 };
            List<string[]> rows = new List<string[]>();

            foreach (Barangay b in barangayList)
            {
                string president = "(none yet)";
                int workers = 0;
                int patients = 0;
                foreach (User u in userList)
                {
                    if (u.BarangayID != b.BarangayID)
                    {
                        continue;
                    }
                    if (u.Role == "Barangay Health Worker President")
                    {
                        president = u.FullName;
                    }
                    else if (u.Role == "Health Worker")
                    {
                        workers = workers + 1;
                    }
                    else if (u.Role == "Patient")
                    {
                        patients = patients + 1;
                    }
                }

                int meds = 0;
                foreach (Medicine m in medicineList)
                {
                    if (m.BarangayID == b.BarangayID)
                    {
                        meds = meds + 1;
                    }
                }

                rows.Add(new string[] { b.BarangayID, b.BarangayName, b.Address, president, workers.ToString(), patients.ToString(), meds.ToString() });
            }

            PrintTable(headers, rows, widths);
        }

        // Creates the Barangay Health Worker President account for a barangay.
        static void CreateBarangayPresident()
        {
            ShowHeader("CREATE BARANGAY HEALTH WORKER PRESIDENT ACCOUNT");
            ViewBarangays();

            string barangayID = ReadText("Barangay ID: ").ToUpper();
            if (FindBarangay(barangayID) == null)
            {
                WriteError("Barangay not found.");
                return;
            }

            foreach (User u in userList)
            {
                if (u.Role == "Barangay Health Worker President" && u.BarangayID == barangayID)
                {
                    WriteError($"{GetBarangayName(barangayID)} already has a Barangay Health Worker President account. Only one account is allowed per barangay.");
                    return;
                }
            }

            CreateAccount("Barangay Health Worker President", barangayID);
        }

        // Creates a Health Worker account for the current barangay.
        static void CreateWorkerAccount()
        {
            ShowHeader("CREATE HEALTH WORKER ACCOUNT");
            Console.WriteLine($"\n--- Create Health Worker Account - {GetBarangayName(currentUser.BarangayID)} ---");
            CreateAccount("Health Worker", currentUser.BarangayID);
        }

        // Asks for the account details, checks that the username is new and adds the user to the list.
        static void CreateAccount(string role, string barangayID)
        {
            string username = ReadText("Username: ");
            if (username == "")
            {
                Console.WriteLine("Username is required.");
                return;
            }
            if (FindUser(username) != null)
            {
                WriteError("Username already exists.");
                return;
            }

            string password = ReadPassword("Password: ");
            if (password == "")
            {
                Console.WriteLine("Password is required.");
                return;
            }

            string fullName = ReadText("Full name: ");
            if (fullName == "")
            {
                Console.WriteLine("Full name is required.");
                return;
            }

            AddUserRecord(username, password, fullName, role, barangayID);
            WriteSuccess($"{role} account created for {GetBarangayName(barangayID)}.");
        }

        // Shows the health workers of a barangay in a table.
        static void ViewWorkers()
        {
            ShowHeader($"HEALTH WORKERS - {GetBarangayName(currentUser.BarangayID)}");
            string[] headers = { "Username", "Full Name" };
            int[] widths = { 20, 26 };
            List<string[]> rows = new List<string[]>();

            foreach (User u in userList)
            {
                if (u.Role == "Health Worker" && u.BarangayID == currentUser.BarangayID)
                {
                    rows.Add(new string[] { u.Username, u.FullName });
                }
            }

            PrintTable(headers, rows, widths);
        }

        // Shows all accounts in a table.
        static void ViewUsers()
        {
            ShowHeader("ALL ACCOUNTS");
            string[] headers = { "Username", "Full Name", "Role", "Barangay" };
            int[] widths = { 20, 22, 38, 20 };
            List<string[]> rows = new List<string[]>();

            foreach (User u in userList)
            {
                rows.Add(new string[] { u.Username, u.FullName, u.Role, GetBarangayName(u.BarangayID) });
            }

            PrintTable(headers, rows, widths);
        }

        // Shows the registered patients in a table.
        static void ViewPatients()
        {
            ShowHeader($"REGISTERED PATIENTS - {GetBarangayName(currentUser.BarangayID)}");
            string[] headers = { "Username", "Full Name" };
            int[] widths = { 16, 26 };
            List<string[]> rows = new List<string[]>();

            foreach (User u in userList)
            {
                if (u.Role == "Patient" && u.BarangayID == currentUser.BarangayID)
                {
                    rows.Add(new string[] { u.Username, u.FullName });
                }
            }

            PrintTable(headers, rows, widths);
        }

        // Adds a new medicine (Tablet, Liquid, Capsule or Ointment) after checking the ID, quantity and expiry date.
        static void AddMedicine()
        {
            ShowHeader("ADD NEW MEDICINE");
            string barangayID = currentUser.BarangayID;

            string id = ReadText("Medicine ID: ");
            if (id == "")
            {
                Console.WriteLine("Medicine ID is required.");
                return;
            }
            if (FindMedicine(barangayID, id) != null)
            {
                WriteError("Medicine ID already exists in this barangay.");
                return;
            }

            string name = ReadText("Name: ");
            if (name == "")
            {
                Console.WriteLine("Medicine name is required.");
                return;
            }

            Console.WriteLine("Category: 1=TABLET, 2=LIQUID, 3=CAPSULE, 4=OINTMENT");
            string cat = ReadText("Category: ");
            Medicine med = null;
            if (cat == "1")
                med = new Tablet();
            else if (cat == "2")
                med = new Liquid();
            else if (cat == "3")
                med = new Capsule();
            else if (cat == "4")
                med = new Ointment();

            if (med == null)
            {
                WriteError("Invalid category.");
                return;
            }

            int qty = ReadInt("Quantity: ");
            int min = ReadInt("Minimum Stock Level: ");
            if (qty < 0 || min < 0)
            {
                WriteError("Values cannot be negative.");
                return;
            }

            DateTime exp = ReadDate("Expiration Date (YYYY-MM-DD): ");
            if (exp.Date < DateTime.Now.Date)
            {
                WriteError("The expiration date has already passed. This medicine cannot be added.");
                return;
            }
            string supplier = ReadText("Supplier: ");
            med.Strength = ReadText("Strength or dosage (example: 500mg): ");
            DateTime receivedDate = ReadPastDate("Date received (YYYY-MM-DD, press Enter for today): ");

            med.BarangayID = barangayID;
            med.MedID = id;
            med.Name = name;
            med.Quantity = qty;
            med.MinLevel = min;
            med.ExpDate = exp;
            med.Supplier = supplier;

            medicineList.Add(med);
            RecordTransaction(barangayID, "RECEIVE", name, qty, "-", receivedDate);
            WriteSuccess("Medicine added successfully!");
            Console.WriteLine($"Proper storage for {med.Category}: {med.GetStorage()}");
        }


        // Adds received stock to an existing medicine and records a RECEIVE transaction.
        static void ReceiveStock()
        {
            ShowHeader("RECEIVE NEW STOCK");
            string id = ReadText("Medicine ID: ");
            Medicine found = FindMedicine(currentUser.BarangayID, id);

            if (found == null)
            {
                WriteError("Medicine not found in this barangay.");
                return;
            }

            int add = ReadInt("Quantity to add: ");
            if (add <= 0)
            {
                WriteError("Quantity must be greater than 0.");
                return;
            }

            DateTime receivedDate = ReadPastDate("Date received (YYYY-MM-DD, press Enter for today): ");

            found.Quantity = found.Quantity + add;
            RecordTransaction(found.BarangayID, "RECEIVE", found.Name, add, "-", receivedDate);
            Console.WriteLine($"Stock updated. New quantity: {found.Quantity}");
        }

        // Gives medicine to a patient: checks stock and expiry, lowers the quantity and records a GIVE transaction.
        static void GiveMedicine()
        {
            ShowHeader("GIVE MEDICINE TO PATIENT");

            string username = ReadText("Patient username: ");
            User patient = FindUser(username);
            if (patient == null || patient.Role != "Patient")
            {
                WriteError("Patient account not found.");
                return;
            }
            if (patient.BarangayID != currentUser.BarangayID)
            {
                WriteError("This patient is registered in a different barangay.");
                return;
            }
            Console.WriteLine($"Patient: {patient.FullName}");

            string id = ReadText("Medicine ID: ");
            Medicine found = FindMedicine(currentUser.BarangayID, id);
            if (found == null)
            {
                WriteError("Medicine not found in this barangay.");
                return;
            }
            if (found.IsExpired())
            {
                WriteError("This medicine is expired and cannot be given.");
                return;
            }

            int give = ReadInt("Quantity to give: ");
            if (give <= 0 || give > found.Quantity)
            {
                WriteError($"Invalid quantity. Available stock: {found.Quantity}");
                return;
            }

            DateTime givenDate = ReadPastDate("Date given (YYYY-MM-DD, press Enter for today): ");

            found.Quantity = found.Quantity - give;
            RecordTransaction(found.BarangayID, "GIVE", found.Name, give, patient.Username, givenDate);
            Console.WriteLine($"Gave {give} {found.Name} to {patient.FullName}. Remaining: {found.Quantity}");

            if (found.IsLowStock())
            {
                Console.WriteLine($"WARNING: {found.Name} is now low on stock!");
            }
        }

        // Deletes a medicine after the user types YES, then saves so the file is updated.
        static void DeleteMedicine()
        {
            ShowHeader("DELETE MEDICINE");
            string id = ReadText("Medicine ID: ");
            Medicine found = FindMedicine(currentUser.BarangayID, id);

            if (found == null)
            {
                WriteError("Medicine not found in this barangay.");
                return;
            }

            Console.WriteLine($"Name     : {found.Name}");
            Console.WriteLine($"Category : {found.Category}");
            Console.WriteLine($"Quantity : {found.Quantity}");
            Console.WriteLine($"Expiry   : {found.ExpDate.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Status   : {found.GetStatus()}");

            string confirm = ReadText("Type YES to delete this medicine permanently: ");
            if (confirm.ToUpper() != "YES")
            {
                Console.WriteLine("Delete cancelled. Nothing was changed.");
                return;
            }

            medicineList.Remove(found);
            SaveData();
            WriteSuccess($"{found.Name} was deleted from the inventory and the file was updated.");
        }

        // Shows the medicine inventory table page by page with status colors and a summary.
        static void ViewInventory(string barangayID)
        {
            if (barangayID == null)
            {
                return;
            }

            ShowHeader($"INVENTORY - {GetBarangayName(barangayID)}");
            string[] headers = { "Barangay", "ID", "Name", "Category", "Details", "Qty", "Min", "Expiry", "Status" };
            int[] widths = { 8, 6, 25, 10, 22, 5, 5, 10, 13 };
            List<string[]> rows = new List<string[]>();

            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }
                rows.Add(new string[] { m.BarangayID, m.MedID, m.Name, m.Category, m.GetDetails(), m.Quantity.ToString(), m.MinLevel.ToString(), m.ExpDate.ToString("yyyy-MM-dd"), m.GetStatus() });
            }

            PrintTable(headers, rows, widths);

            int expiredCount = 0;
            int soonCount = 0;
            int lowCount = 0;
            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }
                if (m.IsExpired())
                    expiredCount++;
                else if (m.IsExpiringSoon())
                    soonCount++;
                if (m.IsLowStock())
                    lowCount++;
            }
            Console.WriteLine($"Summary: Expired {expiredCount} | Expiring Soon {soonCount} | Low Stock {lowCount}");
        }

        // Searches medicines by name or by category.
        static void SearchMedicine(string barangayID)
        {
            ShowHeader("SEARCH MEDICINE");
            Console.WriteLine("1. Search by Name");
            Console.WriteLine("2. Search by Category");
            string opt = ReadText("Enter your choice: ");
            if (opt != "1" && opt != "2")
            {
                WriteError("Invalid option.");
                return;
            }

            string keyword = ReadText("Enter keyword: ").ToLower();
            string[] headers = { "ID", "Name", "Category", "Details", "Qty", "Expiry", "Status" };
            int[] widths = { 6, 22, 10, 22, 5, 10, 13 };
            List<string[]> rows = new List<string[]>();

            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }

                string target;
                if (opt == "1")
                    target = m.Name.ToLower();
                else
                    target = m.Category.ToLower();

                if (target.Contains(keyword))
                {
                    rows.Add(new string[] { m.MedID, m.Name, m.Category, m.GetDetails(), m.Quantity.ToString(), m.ExpDate.ToString("yyyy-MM-dd"), m.GetStatus() });
                }
            }

            Console.WriteLine("\nSearch Results:");
            PrintTable(headers, rows, widths);
        }

        // Shows expired, expiring soon and low stock medicines with a summary.
        static void CheckAlerts(string barangayID)
        {
            if (barangayID == null)
            {
                return;
            }

            ShowHeader($"ALERTS - {GetBarangayName(barangayID)}");
            string[] headers = { "Alert", "Barangay", "ID", "Name", "Qty", "Min", "Expiry" };
            int[] widths = { 14, 8, 6, 22, 5, 5, 10 };
            List<string[]> rows = new List<string[]>();

            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }

                if (m.IsExpired())
                {
                    rows.Add(new string[] { "EXPIRED", m.BarangayID, m.MedID, m.Name, m.Quantity.ToString(), m.MinLevel.ToString(), m.ExpDate.ToString("yyyy-MM-dd") });
                }
                else if (m.IsExpiringSoon())
                {
                    rows.Add(new string[] { "Expiring Soon", m.BarangayID, m.MedID, m.Name, m.Quantity.ToString(), m.MinLevel.ToString(), m.ExpDate.ToString("yyyy-MM-dd") });
                }

                if (m.IsLowStock())
                {
                    rows.Add(new string[] { "Low Stock", m.BarangayID, m.MedID, m.Name, m.Quantity.ToString(), m.MinLevel.ToString(), m.ExpDate.ToString("yyyy-MM-dd") });
                }
            }

            if (rows.Count == 0)
            {
                Console.WriteLine("No alerts at this time. All items are in good condition.");
                return;
            }

            PrintTable(headers, rows, widths);

            int expiredAlerts = 0;
            int soonAlerts = 0;
            int lowAlerts = 0;
            foreach (string[] row in rows)
            {
                if (row[0] == "EXPIRED")
                    expiredAlerts++;
                else if (row[0] == "Expiring Soon")
                    soonAlerts++;
                else
                    lowAlerts++;
            }
            Console.WriteLine($"Summary: Expired {expiredAlerts} | Expiring Soon {soonAlerts} | Low Stock {lowAlerts}");
        }

        // Shows the available medicines (optionally filtered by a keyword) for patients.
        static void ShowCatalog(string keyword)
        {
            ShowHeader("AVAILABLE MEDICINES");
            string[] headers = { "Barangay", "Name", "Category", "Details", "Stock", "Expiry" };
            int[] widths = { 18, 25, 10, 22, 5, 10 };
            List<string[]> rows = new List<string[]>();
            List<string> categories = new List<string>();
            string search = keyword.ToLower();

            foreach (Medicine m in medicineList)
            {
                if (m.IsExpired() || m.Quantity <= 0)
                {
                    continue;
                }

                if (search != "" && !m.Name.ToLower().Contains(search) && !m.Category.ToLower().Contains(search))
                {
                    continue;
                }
                if (!categories.Contains(m.Category))
                {
                    categories.Add(m.Category);
                }
                rows.Add(new string[] { GetBarangayName(m.BarangayID), m.Name, m.Category, m.GetDetails(), m.Quantity.ToString(), m.ExpDate.ToString("yyyy-MM-dd") });
            }

            PrintTable(headers, rows, widths);
        }

        // Shows the medicine and services received by the logged-in patient.
        static void ShowMyHistory()
        {
            ShowHeader("MY HISTORY (MEDICINE AND SERVICES)");
            string[] headers = { "Trans ID", "Date", "Barangay", "Type", "Item", "Qty", "Done By" };
            int[] widths = { 8, 16, 18, 8, 24, 5, 20 };
            List<string[]> rows = new List<string[]>();
            int totalMedicine = 0;
            int totalServices = 0;

            foreach (Transaction t in transactionList)
            {
                if (t.Patient != currentUser.Username)
                {
                    continue;
                }
                if (t.Type == "GIVE")
                {
                    rows.Add(new string[] { t.TransID, t.Date.ToString("yyyy-MM-dd HH:mm"), GetBarangayName(t.BarangayID), "Medicine", t.MedName, t.Quantity.ToString(), t.DoneBy });
                    totalMedicine = totalMedicine + t.Quantity;
                }
                else if (t.Type == "SERVICE")
                {
                    rows.Add(new string[] { t.TransID, t.Date.ToString("yyyy-MM-dd HH:mm"), GetBarangayName(t.BarangayID), "Service", t.MedName, t.Quantity.ToString(), t.DoneBy });
                    totalServices = totalServices + 1;
                }
            }

            PrintTable(headers, rows, widths);
            Console.WriteLine($"Total medicines received : {totalMedicine}");
            Console.WriteLine($"Total services used      : {totalServices}");
        }


        // Asks for a barangay ID, or Enter for all barangays, and returns the choice.
        static string AskBarangayFilter()
        {
            string id = ReadText("Barangay ID (press Enter for all barangays): ").ToUpper();
            if (id == "")
            {
                return "ALL";
            }
            if (FindBarangay(id) == null)
            {
                WriteError("Barangay not found.");
                return null;
            }
            return id;
        }

        // Asks for a daily, monthly or yearly report and shows it.
        static void GenerateReport(string barangayID, bool patientReport)
        {
            if (barangayID == null)
            {
                return;
            }

            string title = patientReport ? "PATIENT REPORT" : "REPORT";
            ShowHeader($"{title} - {GetBarangayName(barangayID)}");
            Console.WriteLine("1. Daily Report");
            Console.WriteLine("2. Monthly Report");
            Console.WriteLine("3. Yearly Report");
            string choice = ReadText("Enter your choice: ");

            string format;
            string label;
            string period;
            if (choice == "1")
            {
                format = "yyyy-MM-dd";
                label = "date (YYYY-MM-DD)";
                period = "Daily";
            }
            else if (choice == "2")
            {
                format = "yyyy-MM";
                label = "month (YYYY-MM)";
                period = "Monthly";
            }
            else if (choice == "3")
            {
                format = "yyyy";
                label = "year (YYYY)";
                period = "Yearly";
            }
            else
            {
                WriteError("Invalid choice.");
                return;
            }

            string key = ReadText($"Enter {label} (press Enter for current): ");
            if (key == "")
            {
                key = DateTime.Now.ToString(format, CultureInfo.InvariantCulture);
            }
            if (key.Length != format.Length)
            {
                WriteError("Invalid format.");
                return;
            }

            if (patientReport)
            {
                ShowPatientReport(barangayID, period, format, key);
            }
            else
            {
                ShowReport(barangayID, period, format, key);
            }
        }

        // Shows the patients assisted in the chosen period.
        static void ShowPatientReport(string barangayID, string period, string format, string key)
        {
            Console.WriteLine($"\n--- {period} Patient Report for {key} - {GetBarangayName(barangayID)} ---");

            List<Transaction> assisted = new List<Transaction>();
            foreach (Transaction t in transactionList)
            {
                if (t.Type != "GIVE" && t.Type != "SERVICE")
                {
                    continue;
                }
                if (barangayID != "ALL" && t.BarangayID != barangayID)
                {
                    continue;
                }
                if (t.Date.ToString(format, CultureInfo.InvariantCulture) != key)
                {
                    continue;
                }
                assisted.Add(t);
            }

            Console.WriteLine("\nPatients Assisted (Medicine Given and Services Used)");
            string[] headers = { "Trans ID", "Date", "Barangay", "Patient", "Type", "Item", "Qty", "Done By" };
            int[] widths = { 8, 16, 8, 18, 8, 24, 5, 20 };
            List<string[]> rows = new List<string[]>();
            foreach (Transaction t in assisted)
            {
                User patient = FindUser(t.Patient);
                string patientName = patient == null ? t.Patient : patient.FullName;
                string kind = t.Type == "GIVE" ? "Medicine" : "Service";
                rows.Add(new string[] { t.TransID, t.Date.ToString("yyyy-MM-dd HH:mm"), t.BarangayID, patientName, kind, t.MedName, t.Quantity.ToString(), t.DoneBy });
            }
            PrintTable(headers, rows, widths);

            Console.WriteLine("\nSummary Per Patient");
            string[] sumHeaders = { "Barangay", "Patient", "Medicine Qty", "Services Used", "Times Assisted" };
            int[] sumWidths = { 8, 18, 12, 13, 14 };
            List<string[]> sumRows = new List<string[]>();
            int patientsServed = 0;
            int totalMedicine = 0;
            int totalServices = 0;
            foreach (User u in userList)
            {
                if (u.Role != "Patient")
                {
                    continue;
                }
                if (barangayID != "ALL" && u.BarangayID != barangayID)
                {
                    continue;
                }

                int times = 0;
                int medicineQty = 0;
                int services = 0;
                foreach (Transaction t in assisted)
                {
                    if (t.Patient != u.Username)
                    {
                        continue;
                    }
                    times = times + 1;
                    if (t.Type == "GIVE")
                    {
                        medicineQty = medicineQty + t.Quantity;
                    }
                    else
                    {
                        services = services + 1;
                    }
                }

                if (times > 0)
                {
                    patientsServed = patientsServed + 1;
                }
                totalMedicine = totalMedicine + medicineQty;
                totalServices = totalServices + services;
                sumRows.Add(new string[] { u.BarangayID, u.FullName, medicineQty.ToString(), services.ToString(), times.ToString() });
            }
            PrintTable(sumHeaders, sumRows, sumWidths);

            Console.WriteLine($"\nTotal patients assisted : {patientsServed}");
            Console.WriteLine($"Total times assisted    : {assisted.Count}");
            Console.WriteLine($"Total medicine given    : {totalMedicine}");
            Console.WriteLine($"Total services used     : {totalServices}");
        }


        // Shows the received, given and service totals and the transactions of the chosen period.
        static void ShowReport(string barangayID, string period, string format, string key)
        {
            Console.WriteLine($"\n--- {period} Report for {key} - {GetBarangayName(barangayID)} ---");

            List<Transaction> found = new List<Transaction>();
            int totalReceived = 0;
            int totalGiven = 0;
            int totalServices = 0;

            foreach (Transaction t in transactionList)
            {
                if (barangayID != "ALL" && t.BarangayID != barangayID)
                {
                    continue;
                }
                if (t.Date.ToString(format, CultureInfo.InvariantCulture) != key)
                {
                    continue;
                }

                found.Add(t);
                if (t.Type == "RECEIVE")
                {
                    totalReceived = totalReceived + t.Quantity;
                }
                else if (t.Type == "GIVE")
                {
                    totalGiven = totalGiven + t.Quantity;
                }
                else if (t.Type == "SERVICE")
                {
                    totalServices = totalServices + 1;
                }
            }

            Console.WriteLine("\nMedicine and Service Transactions");
            string[] headers = { "Trans ID", "Date", "Barangay", "Type", "Medicine", "Qty", "Patient", "Done By" };
            int[] widths = { 8, 16, 8, 8, 22, 5, 12, 20 };
            List<string[]> rows = new List<string[]>();
            foreach (Transaction t in found)
            {
                rows.Add(new string[] { t.TransID, t.Date.ToString("yyyy-MM-dd HH:mm"), t.BarangayID, t.Type, t.MedName, t.Quantity.ToString(), t.Patient, t.DoneBy });
            }
            PrintTable(headers, rows, widths);

            Console.WriteLine("\nSummary Per Medicine");
            string[] medHeaders = { "Barangay", "Medicine", "Received", "Given" };
            int[] medWidths = { 8, 22, 8, 8 };
            List<string[]> medRows = new List<string[]>();
            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }

                int received = 0;
                int given = 0;
                foreach (Transaction t in found)
                {
                    if (t.BarangayID == m.BarangayID && t.MedName == m.Name)
                    {
                        if (t.Type == "RECEIVE")
                            received = received + t.Quantity;
                        else if (t.Type == "GIVE")
                            given = given + t.Quantity;
                    }
                }

                if (received > 0 || given > 0)
                {
                    medRows.Add(new string[] { m.BarangayID, m.Name, received.ToString(), given.ToString() });
                }
            }
            PrintTable(medHeaders, medRows, medWidths);

            Console.WriteLine("\nSummary Per Equipment or Service");
            string[] servHeaders = { "Barangay", "Equipment or Service", "Times Used" };
            int[] servWidths = { 8, 26, 10 };
            List<string[]> servRows = new List<string[]>();
            foreach (Equipment e in equipmentList)
            {
                if (barangayID != "ALL" && e.BarangayID != barangayID)
                {
                    continue;
                }

                int used = 0;
                foreach (Transaction t in found)
                {
                    if (t.Type == "SERVICE" && t.BarangayID == e.BarangayID && t.MedName == e.Name)
                    {
                        used = used + 1;
                    }
                }

                if (used > 0)
                {
                    servRows.Add(new string[] { e.BarangayID, e.Name, used.ToString() });
                }
            }
            PrintTable(servHeaders, servRows, servWidths);

            if (barangayID == "ALL")
            {
                Console.WriteLine("\nSummary Per Barangay");
                string[] brgyHeaders = { "Barangay ID", "Barangay", "Transactions", "Received", "Given" };
                int[] brgyWidths = { 11, 18, 12, 8, 8 };
                List<string[]> brgyRows = new List<string[]>();
                foreach (Barangay b in barangayList)
                {
                    int count = 0;
                    int received = 0;
                    int given = 0;
                    foreach (Transaction t in found)
                    {
                        if (t.BarangayID != b.BarangayID)
                        {
                            continue;
                        }
                        count = count + 1;
                        if (t.Type == "RECEIVE")
                            received = received + t.Quantity;
                        else if (t.Type == "GIVE")
                            given = given + t.Quantity;
                    }
                    brgyRows.Add(new string[] { b.BarangayID, b.BarangayName, count.ToString(), received.ToString(), given.ToString() });
                }
                PrintTable(brgyHeaders, brgyRows, brgyWidths);
            }

            Console.WriteLine($"\nTotal transactions : {found.Count}");
            Console.WriteLine($"Total received     : {totalReceived}");
            Console.WriteLine($"Total given        : {totalGiven}");
            Console.WriteLine($"Total services used: {totalServices}");
        }

        // Shows the proper storage of each medicine category (from GetStorage()).
        static void ViewStorageGuide()
        {
            ShowHeader("PROPER STORAGE OF MEDICINES");
            string[] headers = { "Category", "Proper Storage" };
            int[] widths = { 10, 80 };
            List<string[]> rows = new List<string[]>();
            Medicine[] kinds = { new Tablet(), new Liquid(), new Capsule(), new Ointment() };

            foreach (Medicine m in kinds)
            {
                rows.Add(new string[] { m.Category, m.GetStorage() });
            }

            PrintTable(headers, rows, widths);
            Console.WriteLine("Always follow the storage instructions written on the medicine label.");
        }

        // Shows the equipment and services list of a barangay.
        static void ViewEquipment(string barangayID)
        {
            if (barangayID == null)
            {
                return;
            }

            ShowHeader($"EQUIPMENT AND SERVICES - {GetBarangayName(barangayID)}");
            string[] headers = { "Barangay", "ID", "Equipment or Service", "Units", "Status" };
            int[] widths = { 8, 6, 26, 5, 13 };
            List<string[]> rows = new List<string[]>();

            foreach (Equipment e in equipmentList)
            {
                if (barangayID != "ALL" && e.BarangayID != barangayID)
                {
                    continue;
                }
                rows.Add(new string[] { e.BarangayID, e.EquipID, e.Name, e.Units.ToString(), e.Status });
            }

            PrintTable(headers, rows, widths);
            Console.WriteLine("Note: equipment is for patient use only. It is not dispensed.");
        }

        // Adds a new equipment or service to a barangay.
        static void AddEquipment()
        {
            ShowHeader("ADD EQUIPMENT");
            Console.WriteLine($"Examples: {string.Join(", ", defaultEquipment)}");
            string name = ReadText("Equipment or service name: ");
            if (name == "")
            {
                Console.WriteLine("Name is required.");
                return;
            }
            if (FindEquipmentByName(currentUser.BarangayID, name) != null)
            {
                WriteError("This equipment or service already exists in this barangay.");
                return;
            }

            int units = ReadInt("Number of units: ");
            if (units < 0)
            {
                WriteError("Units cannot be negative.");
                return;
            }

            int count = 0;
            foreach (Equipment e in equipmentList)
            {
                if (e.BarangayID == currentUser.BarangayID)
                {
                    count = count + 1;
                }
            }

            string id = $"E{count + 1:000}";
            AddEquipmentRecord(currentUser.BarangayID, id, name, units, "Available");
            WriteSuccess($"Equipment added. ID: {id}");
        }

        // Changes the units and the status (Available or Not Available) of an equipment.
        static void UpdateEquipment()
        {
            ShowHeader("UPDATE EQUIPMENT");
            ViewEquipment(currentUser.BarangayID);

            string id = ReadText("Equipment ID: ").ToUpper();
            Equipment found = FindEquipment(currentUser.BarangayID, id);
            if (found == null)
            {
                WriteError("Equipment not found in this barangay.");
                return;
            }

            int units = ReadInt("Number of units: ");
            if (units < 0)
            {
                WriteError("Units cannot be negative.");
                return;
            }

            string status = ReadText("Status (1=Available, 2=Not Available): ");
            if (status != "1" && status != "2")
            {
                WriteError("Invalid status.");
                return;
            }

            found.Units = units;
            found.Status = status == "1" ? "Available" : "Not Available";
            Console.WriteLine($"{found.Name} updated. Units: {found.Units}, Status: {found.Status}");
        }

        // Records that a patient used an equipment or service, and saves the health result if there is one.
        static void AssistWithEquipment()
        {
            ShowHeader("ASSIST PATIENT WITH EQUIPMENT OR SERVICE");

            string username = ReadText("Patient username: ");
            User patient = FindUser(username);
            if (patient == null || patient.Role != "Patient")
            {
                WriteError("Patient account not found.");
                return;
            }
            if (patient.BarangayID != currentUser.BarangayID)
            {
                WriteError("This patient is registered in a different barangay.");
                return;
            }
            Console.WriteLine($"Patient: {patient.FullName}");

            string id = ReadText("Equipment ID: ").ToUpper();
            Equipment found = FindEquipment(currentUser.BarangayID, id);
            if (found == null)
            {
                WriteError("Equipment not found in this barangay.");
                return;
            }

            if (found.Status != "Available" || found.Units <= 0)
            {
                WriteError($"{found.Name} is not available right now.");
                return;
            }

            DateTime usedDate = ReadPastDate("Date of service (YYYY-MM-DD, press Enter for today): ");
            if (RecordServiceUse(patient, found, usedDate))
            {
                RecordHealthResult(patient, found, usedDate);
            }
        }

        // Lowers the available units for the service used and records a SERVICE transaction.
        static bool RecordServiceUse(User patient, Equipment equip, DateTime date)
        {
            if (equip.Status != "Available" || equip.Units <= 0)
            {
                WriteError($"{equip.Name} is not available right now.");
                return false;
            }

            RecordTransaction(equip.BarangayID, "SERVICE", equip.Name, 1, patient.Username, date);
            WriteSuccess($"{patient.FullName} used {equip.Name}. Recorded successfully.");
            return true;
        }

        // Lets a patient request medicine, a checkup or equipment.
        static void RequestNeed()
        {
            ShowHeader("WHAT I NEED");
            Console.WriteLine("1. Medicine");
            Console.WriteLine("2. Blood Pressure Check");
            Console.WriteLine("3. Sugar Level Check");
            Console.WriteLine("4. Weight Check");
            Console.WriteLine("5. Height Check");
            Console.WriteLine("6. Wheelchair");
            Console.WriteLine("7. Nebulizer");
            Console.WriteLine("8. Stretcher");
            Console.WriteLine("9. Pulse Check");
            Console.WriteLine("10. Ultrasound (Doppler)");
            Console.WriteLine("11. Pregnancy Test");
            string choice = ReadText("Enter your choice (0 to cancel): ");

            string need = "";
            string detail = "-";
            int qty = 1;

            if (choice == "0")
            {
                return;
            }
            else if (choice == "1")
            {
                need = "Medicine";
                string medName = ReadText("Medicine name: ");
                Medicine med = FindMedicineByName(currentUser.BarangayID, medName);
                if (med == null)
                {
                    WriteError("This medicine is not available in your health center.");
                    return;
                }
                if (med.IsExpired() || med.Quantity <= 0)
                {
                    Console.WriteLine("This medicine has no usable stock right now.");
                    return;
                }

                qty = ReadInt("Quantity needed: ");
                if (qty <= 0 || qty > med.Quantity)
                {
                    WriteError($"Invalid quantity. Available stock: {med.Quantity}");
                    return;
                }
                detail = med.Name;
            }
            else if (choice == "2")
                need = defaultEquipment[1];
            else if (choice == "3")
                need = defaultEquipment[2];
            else if (choice == "4")
                need = defaultEquipment[3];
            else if (choice == "5")
                need = defaultEquipment[4];
            else if (choice == "6")
                need = defaultEquipment[0];
            else if (choice == "7")
                need = defaultEquipment[5];
            else if (choice == "8")
                need = defaultEquipment[6];
            else if (choice == "9")
                need = defaultEquipment[9];
            else if (choice == "10")
                need = defaultEquipment[10];
            else if (choice == "11")
                need = defaultEquipment[11];
            else
            {
                WriteError("Invalid choice.");
                return;
            }

            if (need != "Medicine")
            {
                Equipment equip = FindEquipmentByName(currentUser.BarangayID, need);
                if (equip == null || equip.Status != "Available" || equip.Units <= 0)
                {
                    WriteError($"{need} is not available in your health center right now.");
                    return;
                }
            }

            DateTime requestDate = ReadPastDate("Date of request (YYYY-MM-DD, press Enter for today): ");

            string id = NextRequestID();
            AddRequestRecord(id, requestDate, currentUser.BarangayID, currentUser.Username, need, detail, qty, "Pending");
            WriteSuccess($"Request sent. Request ID: {id}. Please go to your health center.");
        }

        // Shows the requests of the logged-in patient.
        static void ViewMyRequests()
        {
            ShowHeader("MY REQUESTS");
            string[] headers = { "Request ID", "Date", "Need", "Detail", "Qty", "Status" };
            int[] widths = { 10, 16, 24, 18, 5, 8 };
            List<string[]> rows = new List<string[]>();

            foreach (Request r in requestList)
            {
                if (r.Patient == currentUser.Username)
                {
                    rows.Add(new string[] { r.RequestID, r.Date.ToString("yyyy-MM-dd HH:mm"), r.Need, r.Detail, r.Quantity.ToString(), r.Status });
                }
            }

            PrintTable(headers, rows, widths);
        }

        // Shows the patient requests of a barangay.
        static void ViewRequests()
        {
            ShowHeader($"PATIENT REQUESTS - {GetBarangayName(currentUser.BarangayID)}");
            string[] headers = { "Request ID", "Date", "Patient", "Need", "Detail", "Qty", "Status" };
            int[] widths = { 10, 16, 18, 24, 18, 5, 8 };
            List<string[]> rows = new List<string[]>();

            foreach (Request r in requestList)
            {
                if (r.BarangayID != currentUser.BarangayID)
                {
                    continue;
                }
                User patient = FindUser(r.Patient);
                string patientName = patient == null ? r.Patient : patient.FullName;
                rows.Add(new string[] { r.RequestID, r.Date.ToString("yyyy-MM-dd HH:mm"), patientName, r.Need, r.Detail, r.Quantity.ToString(), r.Status });
            }

            PrintTable(headers, rows, widths);
        }

        // Serves a pending patient request (gives the medicine or records the service) and marks it Done.
        static void ServeRequest()
        {
            ShowHeader("SERVE PATIENT REQUEST");
            ViewRequests();

            string id = ReadText("Request ID: ").ToUpper();
            Request found = FindRequest(id);
            if (found == null || found.BarangayID != currentUser.BarangayID)
            {
                WriteError("Request not found in this barangay.");
                return;
            }
            if (found.Status != "Pending")
            {
                WriteError("This request was already served.");
                return;
            }

            User patient = FindUser(found.Patient);
            if (patient == null)
            {
                WriteError("The patient account no longer exists.");
                return;
            }

            DateTime servedDate = ReadPastDate("Date served (YYYY-MM-DD, press Enter for today): ");
            if (servedDate.Date < found.Date.Date)
            {
                WriteError("The date served cannot be earlier than the date of the request.");
                return;
            }

            if (found.Need == "Medicine")
            {
                Medicine med = FindMedicineByName(currentUser.BarangayID, found.Detail);
                if (med == null)
                {
                    WriteError("The medicine is no longer in the inventory.");
                    return;
                }
                if (med.IsExpired())
                {
                    WriteError("This medicine is expired and cannot be given.");
                    return;
                }
                if (found.Quantity > med.Quantity)
                {
                    WriteError($"Not enough stock. Available stock: {med.Quantity}");
                    return;
                }

                med.Quantity = med.Quantity - found.Quantity;
                RecordTransaction(med.BarangayID, "GIVE", med.Name, found.Quantity, patient.Username, servedDate);
                Console.WriteLine($"Gave {found.Quantity} {med.Name} to {patient.FullName}. Remaining: {med.Quantity}");

                if (med.IsLowStock())
                {
                    Console.WriteLine($"WARNING: {med.Name} is now low on stock!");
                }
            }
            else
            {
                Equipment equip = FindEquipmentByName(currentUser.BarangayID, found.Need);
                if (equip == null)
                {
                    WriteError("This equipment or service is not in the list of your health center.");
                    return;
                }
                if (!RecordServiceUse(patient, equip, servedDate))
                {
                    return;
                }
                RecordHealthResult(patient, equip, servedDate);
            }

            found.Status = "Done";
            Console.WriteLine($"Request {found.RequestID} is done.");
        }

        // Asks for monthly or yearly view and draws the patients assisted bar graph.
        static void ShowPatientGraph(string barangayID)
        {
            if (barangayID == null)
            {
                return;
            }

            ShowHeader($"PATIENTS ASSISTED GRAPH - {GetBarangayName(barangayID)}");
            Console.WriteLine("1. Monthly (choose a year)");
            Console.WriteLine("2. Yearly (all years)");
            string choice = ReadText("Enter your choice: ");

            List<string> labels = new List<string>();
            List<int> values = new List<int>();

            if (choice == "1")
            {
                string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
                int year;
                string typed = ReadText("Enter year (YYYY, press Enter for current): ");
                if (typed == "")
                {
                    year = DateTime.Now.Year;
                }
                else if (!int.TryParse(typed, out year) || typed.Length != 4)
                {
                    WriteError("Invalid year.");
                    return;
                }

                for (int m = 1; m <= 12; m++)
                {
                    labels.Add(months[m - 1]);
                    values.Add(CountPatientsAssisted(barangayID, year, m));
                }
                DrawBarGraph($"Patients Assisted Per Month in {year}", "Month", labels, values);
            }
            else if (choice == "2")
            {
                List<int> years = new List<int>();
                foreach (Transaction t in transactionList)
                {
                    if (t.Type != "GIVE" && t.Type != "SERVICE")
                    {
                        continue;
                    }
                    if (barangayID != "ALL" && t.BarangayID != barangayID)
                    {
                        continue;
                    }
                    if (!years.Contains(t.Date.Year))
                    {
                        years.Add(t.Date.Year);
                    }
                }
                years.Sort();

                foreach (int y in years)
                {
                    labels.Add(y.ToString());
                    values.Add(CountPatientsAssisted(barangayID, y, 0));
                }
                DrawBarGraph("Patients Assisted Per Year", "Year", labels, values);
            }
            else
            {
                WriteError("Invalid choice.");
            }
        }

        // Counts the different patients assisted in a year (and month, if given).
        static int CountPatientsAssisted(string barangayID, int year, int month)
        {
            List<string> patients = new List<string>();

            foreach (Transaction t in transactionList)
            {
                if (t.Type != "GIVE" && t.Type != "SERVICE")
                {
                    continue;
                }
                if (barangayID != "ALL" && t.BarangayID != barangayID)
                {
                    continue;
                }
                if (t.Date.Year != year)
                {
                    continue;
                }
                if (month != 0 && t.Date.Month != month)
                {
                    continue;
                }
                if (!patients.Contains(t.Patient))
                {
                    patients.Add(t.Patient);
                }
            }

            return patients.Count;
        }

        // Draws the patients assisted bar graph with green blocks and a scale.
        static void DrawBarGraph(string title, string xTitle, List<string> labels, List<int> values)
        {
            int max = 0;
            int total = 0;
            foreach (int v in values)
            {
                if (v > max)
                {
                    max = v;
                }
                total = total + v;
            }

            Console.WriteLine($"\n{title}");
            if (max == 0)
            {
                Console.WriteLine("No patients were assisted in this period.");
                return;
            }

            int step = (max + 14) / 15;
            int rowsCount = (max + step - 1) / step;
            int cell = 3;
            int labelWidth = xTitle.Length;

            Console.WriteLine($"\n{xTitle}");
            for (int i = 0; i < values.Count; i++)
            {
                Console.Write($"{labels[i].PadRight(labelWidth)} \u2502");
                int levels = (values[i] + step - 1) / step;
                for (int level = 1; level <= levels; level++)
                {
                    WriteBar(cell);
                }
                Console.WriteLine($" {values[i]}");
                Console.WriteLine($"{new string(' ', labelWidth)} \u2502");
            }

            Console.WriteLine($"{new string(' ', labelWidth)} \u2514{new string('\u2500', cell * rowsCount)}");

            Console.Write($"{new string(' ', labelWidth)}  ");
            for (int level = 1; level <= rowsCount; level++)
            {
                Console.Write((level * step).ToString().PadLeft(cell));
            }
            Console.WriteLine("   <- Number of Patients");

            Console.WriteLine($"\nTotal: {total}");
            Console.WriteLine($"Each bar is the number of different patients assisted (medicine or services). Scale: 1 block = {step}.");
        }

        // Returns the health check type (Weight, Height, Blood Pressure and so on) of an equipment name.
        static string GetHealthType(string equipName)
        {
            string name = equipName.ToLower();
            if (name == defaultEquipment[3].ToLower())
                return "Weight";
            if (name == defaultEquipment[4].ToLower())
                return "Height";
            if (name == defaultEquipment[1].ToLower())
                return "Blood Pressure";
            if (name == defaultEquipment[2].ToLower())
                return "Sugar Level";
            if (name == defaultEquipment[9].ToLower())
                return "Pulse";
            if (name == defaultEquipment[11].ToLower())
                return "Pregnancy Test";
            return "";
        }

        // Asks for a health value and repeats until it has the correct format and range.
        static string ReadHealthValue(string type)
        {
            while (true)
            {
                if (type == "Blood Pressure")
                {
                    string text = ReadText("Blood pressure in mmHg (example: 110/70): ");
                    string[] parts = text.Split('/');
                    int high;
                    int low;
                    if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out high) && int.TryParse(parts[1].Trim(), out low) && high >= 50 && high <= 300 && low >= 30 && low <= 200 && high > low)
                    {
                        return $"{high}/{low} mmHg";
                    }
                    WriteError("Invalid blood pressure. Use the format 110/70.");
                }
                else if (type == "Pregnancy Test")
                {
                    string answer = "";
                    while (answer != "1" && answer != "2")
                    {
                        answer = ReadText("Pregnancy test result (1=Positive, 2=Negative): ");
                    }
                    return answer == "1" ? "Positive" : "Negative";
                }
                else
                {
                    string prompt;
                    string unit;
                    double min;
                    double max;
                    if (type == "Weight")
                    {
                        prompt = "Weight in kg (example: 65.5): ";
                        unit = "kg";
                        min = 1;
                        max = 500;
                    }
                    else if (type == "Height")
                    {
                        prompt = "Height in cm (example: 165): ";
                        unit = "cm";
                        min = 30;
                        max = 250;
                    }
                    else if (type == "Pulse")
                    {
                        prompt = "Pulse rate in bpm (example: 80): ";
                        unit = "bpm";
                        min = 20;
                        max = 250;
                    }
                    else
                    {
                        prompt = "Blood sugar level in mg/dL (example: 95): ";
                        unit = "mg/dL";
                        min = 20;
                        max = 600;
                    }

                    double value;
                    if (double.TryParse(ReadText(prompt), NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value >= min && value <= max)
                    {
                        if (type == "Sugar Level")
                        {
                            string fasting = "";
                            while (fasting != "1" && fasting != "2")
                            {
                                fasting = ReadText("Was the patient fasting? (1=Fasting, 2=Not fasting): ");
                            }
                            string when = fasting == "1" ? "Fasting" : "Not fasting";
                            return $"{value.ToString("0.#", CultureInfo.InvariantCulture)} {unit} ({when})";
                        }
                        return $"{value.ToString("0.#", CultureInfo.InvariantCulture)} {unit}";
                    }
                    WriteError($"Invalid value. Enter a number from {min} to {max}.");
                }
            }
        }

        // Reads a health value, computes its status and saves it as a health record.
        static void RecordHealthResult(User patient, Equipment equip, DateTime date)
        {
            string type = GetHealthType(equip.Name);
            if (type == "")
            {
                return;
            }

            string value = ReadHealthValue(type);
            string status = GetHealthStatus(type, value);
            AddHealthRecord(NextHealthID(), date, patient.BarangayID, patient.Username, type, value, status, currentUser.Username);

            if (status == "-")
            {
                WriteSuccess($"{type} recorded for {patient.FullName}: {value}");
            }
            else
            {
                WriteSuccess($"{type} recorded for {patient.FullName}: {value} - {status}");
                if (status != "Normal")
                {
                    Console.WriteLine("Advise the patient to consult a doctor.");
                }
            }

            if (type == "Weight" || type == "Height")
            {
                RecordBmi(patient, date);
            }
        }

        // Returns the latest number of a health type for a patient on or before a date.
        static double FindLatestNumber(string patient, string type, DateTime onOrBefore)
        {
            HealthRecord latest = null;
            foreach (HealthRecord h in healthList)
            {
                if (h.Patient == patient && h.Type == type && h.Date <= onOrBefore)
                {
                    if (latest == null || h.Date >= latest.Date)
                    {
                        latest = h;
                    }
                }
            }

            if (latest == null)
            {
                return 0;
            }
            return double.Parse(latest.Result.Split(' ')[0], CultureInfo.InvariantCulture);
        }

        // Computes the BMI from the latest weight and height and saves it as a health record.
        static void RecordBmi(User patient, DateTime date)
        {
            double weight = FindLatestNumber(patient.Username, "Weight", date);
            double height = FindLatestNumber(patient.Username, "Height", date);
            if (weight <= 0 || height <= 0)
            {
                return;
            }

            double meters = height / 100;
            double bmi = weight / (meters * meters);
            string result = $"{bmi.ToString("0.0", CultureInfo.InvariantCulture)} kg/m2";
            string status = GetHealthStatus("BMI", result);
            AddHealthRecord(NextHealthID(), date, patient.BarangayID, patient.Username, "BMI", result, status, currentUser.Username);
            Console.WriteLine($"BMI computed for {patient.FullName}: {result} - {status}");
            if (status != "Normal")
            {
                Console.WriteLine("Advise the patient to consult a doctor or nutritionist.");
            }
        }

        // Returns the status text (for example Normal or High Blood Pressure) of a health result.
        static string GetHealthStatus(string type, string result)
        {
            string number = result.Split(' ')[0];

            if (type == "Blood Pressure")
            {
                string[] parts = number.Split('/');
                int high = int.Parse(parts[0]);
                int low = int.Parse(parts[1]);

                if (high > 180 || low > 120)
                    return "High Blood Pressure (Crisis)";
                else if (high >= 160 || low >= 100)
                    return "High Blood Pressure (Stage 2)";
                else if (high >= 140 || low >= 90)
                    return "High Blood Pressure (Stage 1)";
                else if (high < 90 || low < 60)
                    return "Low Blood Pressure";
                else if (high >= 120 || low >= 80)
                    return "Elevated";
                else
                    return "Normal";
            }

            if (type == "Sugar Level")
            {
                double sugar = double.Parse(number, CultureInfo.InvariantCulture);
                bool fasting = result.Contains("(Fasting)");
                double highStart = fasting ? 100 : 140;
                double diabetesStart = fasting ? 126 : 200;

                if (sugar < 70)
                    return "Low Sugar";
                else if (sugar >= diabetesStart)
                    return "High Sugar (Diabetes range)";
                else if (sugar >= highStart)
                    return "High Sugar (Pre-diabetes range)";
                else
                    return "Normal";
            }

            if (type == "Pulse")
            {
                double pulse = double.Parse(number, CultureInfo.InvariantCulture);
                if (pulse < 60)
                    return "Low Pulse";
                else if (pulse > 100)
                    return "High Pulse";
                else
                    return "Normal";
            }

            if (type == "BMI")
            {
                double bmi = double.Parse(number, CultureInfo.InvariantCulture);
                if (bmi < 18.5)
                    return "Underweight";
                else if (bmi < 25)
                    return "Normal";
                else if (bmi < 30)
                    return "Overweight";
                else
                    return "Obese";
            }

            return "-";
        }

        // Inserts a health record into a list so the list stays in date order.
        static void InsertByDate(List<HealthRecord> list, HealthRecord record)
        {
            int index = 0;
            while (index < list.Count && list[index].Date <= record.Date)
            {
                index = index + 1;
            }
            list.Insert(index, record);
        }

        // Shows the health records of one patient for a health worker.
        static void ViewPatientHealthRecords()
        {
            ShowHeader($"PATIENT HEALTH RECORDS - {GetBarangayName(currentUser.BarangayID)}");
            string username = ReadText("Patient username (press Enter for all patients): ");
            if (username != "")
            {
                User patient = FindUser(username);
                if (patient == null || patient.Role != "Patient" || patient.BarangayID != currentUser.BarangayID)
                {
                    WriteError("Patient account not found in this barangay.");
                    return;
                }
            }

            List<HealthRecord> list = new List<HealthRecord>();
            foreach (HealthRecord h in healthList)
            {
                if (h.BarangayID != currentUser.BarangayID)
                {
                    continue;
                }
                if (username != "" && h.Patient != username)
                {
                    continue;
                }
                InsertByDate(list, h);
            }

            string[] headers = { "Record ID", "Date", "Patient", "Type", "Result", "Status", "Recorded By" };
            int[] widths = { 9, 16, 18, 14, 24, 32, 20 };
            List<string[]> rows = new List<string[]>();
            foreach (HealthRecord h in list)
            {
                User patient = FindUser(h.Patient);
                string patientName = patient == null ? h.Patient : patient.FullName;
                rows.Add(new string[] { h.RecordID, h.Date.ToString("yyyy-MM-dd HH:mm"), patientName, h.Type, h.Result, h.Status, h.RecordedBy });
            }

            PrintTable(headers, rows, widths);
            Console.WriteLine("Note: the status is a screening result only. Please consult a doctor for a diagnosis.");
        }

        // Shows the health records of the logged-in patient.
        static void ViewMyHealthRecords()
        {
            ShowHeader("MY HEALTH RECORDS");

            List<HealthRecord> list = new List<HealthRecord>();
            foreach (HealthRecord h in healthList)
            {
                if (h.Patient == currentUser.Username)
                {
                    InsertByDate(list, h);
                }
            }

            string[] headers = { "Record ID", "Date", "Type", "Result", "Status", "Recorded By" };
            int[] widths = { 9, 16, 14, 24, 32, 20 };
            List<string[]> rows = new List<string[]>();
            foreach (HealthRecord h in list)
            {
                rows.Add(new string[] { h.RecordID, h.Date.ToString("yyyy-MM-dd HH:mm"), h.Type, h.Result, h.Status, h.RecordedBy });
            }

            PrintTable(headers, rows, widths);
            Console.WriteLine("Note: the status is a screening result only. Please consult a doctor for a diagnosis.");
        }

        // Creates a health record from the given values and adds it to the list.
        static void AddHealthRecord(string recordID, DateTime date, string barangayID, string patient, string type, string result, string status, string recordedBy)
        {
            HealthRecord h = new HealthRecord();
            h.RecordID = recordID;
            h.Date = date;
            h.BarangayID = barangayID;
            h.Patient = patient;
            h.Type = type;
            h.Result = result;
            h.Status = status;
            h.RecordedBy = recordedBy;
            healthList.Add(h);
        }

        // Collects the available (not expired) medicine stock and draws its bar graph.
        static void ShowStockGraph(string barangayID)
        {
            if (barangayID == null)
            {
                return;
            }

            ShowHeader($"AVAILABLE MEDICINE STOCK GRAPH - {GetBarangayName(barangayID)}");

            List<string> labels = new List<string>();
            List<int> values = new List<int>();

            foreach (Medicine m in medicineList)
            {
                if (barangayID != "ALL" && m.BarangayID != barangayID)
                {
                    continue;
                }
                if (m.IsExpired())
                {
                    continue;
                }

                string label = barangayID == "ALL" ? $"{m.BarangayID} {m.Name}" : m.Name;
                labels.Add(Fit(label, 26));
                values.Add(m.Quantity);
            }

            if (values.Count == 0)
            {
                Console.WriteLine("No available medicine in stock.");
                return;
            }

            DrawHorizontalBarGraph("Available Stock Per Medicine", labels, values);
        }

        // Draws the medicine stock bar graph; one block stands for a scaled number of units.
        static void DrawHorizontalBarGraph(string title, List<string> labels, List<int> values)
        {
            int max = 0;
            int total = 0;
            foreach (int v in values)
            {
                if (v > max)
                {
                    max = v;
                }
                total = total + v;
            }

            int step = (max + 39) / 40;
            if (step < 1)
            {
                step = 1;
            }

            Console.WriteLine($"\n{title}");
            Console.WriteLine($"{"Medicine",-26} \u2502 Quantity (1 block = {step})");
            Console.WriteLine($"{new string('\u2500', 27)}\u253C{new string('\u2500', 45)}");

            for (int i = 0; i < values.Count; i++)
            {
                Console.Write($"{labels[i]} \u2502 ");
                WriteBar((values[i] + step - 1) / step);
                Console.WriteLine($" {values[i]}");
                Console.WriteLine($"{new string(' ', 26)} \u2502");
            }

            Console.WriteLine($"{new string('\u2500', 27)}\u253C{new string('\u2500', 45)}");
            Console.WriteLine($"Total available units: {total}");
            Console.WriteLine("Note: expired medicines are not counted.");
        }

        // Prints one green bar made of block characters.
        static void WriteBar(int width)
        {
            SetColor(ConsoleColor.Green);
            Console.Write(new string('\u2588', width));
            ResetColor();
        }

        // Finds an equipment by barangay ID and equipment ID. Returns null if not found.
        static Equipment FindEquipment(string barangayID, string equipID)
        {
            foreach (Equipment e in equipmentList)
            {
                if (e.BarangayID == barangayID && e.EquipID == equipID)
                {
                    return e;
                }
            }
            return null;
        }

        // Finds an equipment by its name in a barangay. Returns null if not found.
        static Equipment FindEquipmentByName(string barangayID, string name)
        {
            foreach (Equipment e in equipmentList)
            {
                if (e.BarangayID == barangayID && e.Name.ToLower() == name.ToLower())
                {
                    return e;
                }
            }
            return null;
        }

        // Finds a medicine by its name in a barangay. Returns null if not found.
        static Medicine FindMedicineByName(string barangayID, string name)
        {
            foreach (Medicine m in medicineList)
            {
                if (m.BarangayID == barangayID && m.Name.ToLower() == name.ToLower())
                {
                    return m;
                }
            }
            return null;
        }

        // Finds a request by its ID. Returns null if not found.
        static Request FindRequest(string requestID)
        {
            foreach (Request r in requestList)
            {
                if (r.RequestID == requestID)
                {
                    return r;
                }
            }
            return null;
        }

        // Builds an Equipment object from the values and adds it to the list. Used by menus and LoadData.
        static void AddEquipmentRecord(string barangayID, string equipID, string name, int units, string status)
        {
            Equipment e = new Equipment();
            e.BarangayID = barangayID;
            e.EquipID = equipID;
            e.Name = name;
            e.Units = units;
            e.Status = status;
            equipmentList.Add(e);
        }

        // Builds a Request object from the values and adds it to the list. Used by menus and LoadData.
        static void AddRequestRecord(string requestID, DateTime date, string barangayID, string patient, string need, string detail, int quantity, string status)
        {
            Request r = new Request();
            r.RequestID = requestID;
            r.Date = date;
            r.BarangayID = barangayID;
            r.Patient = patient;
            r.Need = need;
            r.Detail = detail;
            r.Quantity = quantity;
            r.Status = status;
            requestList.Add(r);
        }

        // Prints a horizontal table border line with box-drawing characters.
        static void PrintBorder(int[] widths, string left, string middle, string right)
        {
            string line = left;
            for (int i = 0; i < widths.Length; i++)
            {
                line = $"{line}{new string('─', widths[i] + 2)}";
                if (i < widths.Length - 1)
                {
                    line = $"{line}{middle}";
                }
                else
                {
                    line = $"{line}{right}";
                }
            }
            Console.WriteLine(line);
        }

        // Cuts the text to the column width and aligns it left or right.
        static string AlignCell(string text, int width, bool right)
        {
            string cell = Fit(text, width).TrimEnd();
            if (right)
            {
                return cell.PadLeft(width);
            }
            return cell.PadRight(width);
        }

        // Prints one table row with colors.
        static void PrintRow(string[] cells, int[] widths, bool[] right, bool isHeader)
        {
            Console.Write("│");
            for (int i = 0; i < cells.Length; i++)
            {
                Console.Write(" ");
                if (isHeader)
                {
                    SetColor(ConsoleColor.Cyan);
                }
                else
                {
                    SetColor(CellColor(cells[i]));
                }
                Console.Write(AlignCell(cells[i], widths[i], right[i]));
                ResetColor();
                Console.Write(" │");
            }
            Console.WriteLine();
        }

        // Prints a full table with headers and rows, page by page.
        static void PrintTable(string[] headers, List<string[]> rows, int[] widths)
        {
            bool[] right = new bool[widths.Length];
            for (int c = 0; c < widths.Length; c++)
            {
                right[c] = rows.Count > 0;
                foreach (string[] row in rows)
                {
                    if (!IsNumberCell(row[c]))
                    {
                        right[c] = false;
                        break;
                    }
                }
            }

            if (rows.Count == 0)
            {
                PrintBorder(widths, "┌", "┬", "┐");
                PrintRow(headers, widths, right, true);
                PrintBorder(widths, "├", "┴", "┤");
                int total = 1;
                foreach (int w in widths)
                {
                    total = total + w + 3;
                }
                Console.WriteLine($"│{Center("No records found.", total - 2)}│");
                PrintBorder(widths, "└", "─", "┘");
                return;
            }

            int pages = (rows.Count + pageSize - 1) / pageSize;
            for (int page = 0; page < pages; page++)
            {
                PrintBorder(widths, "┌", "┬", "┐");
                PrintRow(headers, widths, right, true);
                PrintBorder(widths, "├", "┼", "┤");
                int first = page * pageSize;
                int last = Math.Min(first + pageSize, rows.Count);
                for (int r = first; r < last; r++)
                {
                    PrintRow(rows[r], widths, right, false);
                }
                PrintBorder(widths, "└", "┴", "┘");

                if (page < pages - 1)
                {
                    ReadText($"Page {page + 1} of {pages}. Press Enter for the next page...");
                    Console.WriteLine();
                }
            }
            Console.WriteLine($"Total records: {rows.Count}");
        }

        // Cuts or pads a text to an exact width.
        static string Fit(string text, int width)
        {
            if (text == null)
            {
                text = "";
            }
            if (text.Length > width)
            {
                text = $"{text.Substring(0, width - 1)}.";
            }
            return text.PadRight(width);
        }

        // Centers a text inside a given width.
        static string Center(string text, int width)
        {
            if (text.Length >= width)
            {
                return text;
            }
            int left = (width - text.Length) / 2;
            return text.PadLeft(left + text.Length).PadRight(width);
        }

        // Creates the next unused barangay ID, such as BRG001.
        static string NextBarangayID()
        {
            int number = barangayList.Count + 1;
            while (true)
            {
                string id = $"BRG{number:000}";
                bool used = false;
                foreach (Barangay b in barangayList)
                {
                    if (b.BarangayID == id)
                    {
                        used = true;
                    }
                }
                if (!used)
                {
                    return id;
                }
                number++;
            }
        }

        // Creates the next unused request ID.
        static string NextRequestID()
        {
            int number = requestList.Count + 1;
            while (true)
            {
                string id = $"R{number:0000}";
                bool used = false;
                foreach (Request r in requestList)
                {
                    if (r.RequestID == id)
                    {
                        used = true;
                    }
                }
                if (!used)
                {
                    return id;
                }
                number++;
            }
        }

        // Creates the next unused health record ID.
        static string NextHealthID()
        {
            int number = healthList.Count + 1;
            while (true)
            {
                string id = $"H{number:0000}";
                bool used = false;
                foreach (HealthRecord h in healthList)
                {
                    if (h.RecordID == id)
                    {
                        used = true;
                    }
                }
                if (!used)
                {
                    return id;
                }
                number++;
            }
        }

        // Creates the next unused transaction ID.
        static string NextTransactionID()
        {
            int number = transactionList.Count + 1;
            while (true)
            {
                string id = $"T{number:0000}";
                bool used = false;
                foreach (Transaction t in transactionList)
                {
                    if (t.TransID == id)
                    {
                        used = true;
                    }
                }
                if (!used)
                {
                    return id;
                }
                number++;
            }
        }

        // Changes the console text color. Ignores consoles that do not support colors.
        static void SetColor(ConsoleColor color)
        {
            try
            {
                Console.ForegroundColor = color;
            }
            catch (Exception)
            {
            }
        }

        // Returns the console text color to normal.
        static void ResetColor()
        {
            try
            {
                Console.ResetColor();
            }
            catch (Exception)
            {
            }
        }

        // Writes a line of text in a given color.
        static void WriteColored(string text, ConsoleColor color)
        {
            SetColor(color);
            Console.WriteLine(text);
            ResetColor();
        }

        // Writes a message in green.
        static void WriteSuccess(string text)
        {
            WriteColored(text, ConsoleColor.Green);
        }

        // Writes a message in red.
        static void WriteError(string text)
        {
            WriteColored(text, ConsoleColor.Red);
        }

        // Writes a message in yellow.
        static void WriteWarning(string text)
        {
            WriteColored(text, ConsoleColor.Yellow);
        }

        // Clears the screen and shows the cyan title banner with the logged-in user.
        static void ShowHeader(string title)
        {
            ClearScreen();
            int inner = 96;
            string line = new string('═', inner);
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine($"╔{line}╗");
            Console.WriteLine($"║{Center("BARANGAY HEALTH CENTER MEDICINE INVENTORY SYSTEM", inner)}║");
            Console.WriteLine($"╠{line}╣");
            Console.WriteLine($"║ {Fit(title, inner - 2)} ║");
            if (currentUser != null)
            {
                string who = $"User: {currentUser.FullName} | {currentUser.Role} | {GetBarangayName(currentUser.BarangayID)}";
                Console.WriteLine($"║ {Fit(who, inner - 2)} ║");
            }
            Console.WriteLine($"╚{line}╝");
            ResetColor();
            Console.WriteLine();
        }

        // Writes a yellow section title.
        static void ShowSection(string name)
        {
            SetColor(ConsoleColor.Yellow);
            Console.WriteLine($"\n--- {name} ---");
            ResetColor();
        }

        // Returns true if a table cell holds a number, so it can be right-aligned.
        static bool IsNumberCell(string text)
        {
            double value;
            return text != null && text.Length > 0 && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        // Returns the color for a table cell based on its text, such as red for EXPIRED and green for Good.
        static ConsoleColor CellColor(string text)
        {
            if (text == null)
            {
                return ConsoleColor.Gray;
            }
            string t = text.Trim();
            string[] red = { "EXPIRED", "Not Available", "Obese", "High Blood Pressure (Crisis)", "High Blood Pressure (Stage 2)", "High Sugar (Diabetes" };
            string[] yellow = { "Expiring Soon", "Low ", "High ", "Elevated", "Underweight", "Overweight" };
            string[] green = { "Good", "Normal", "Available" };
            foreach (string r in red)
            {
                if (t.StartsWith(r))
                {
                    return ConsoleColor.Red;
                }
            }
            foreach (string y in yellow)
            {
                if (t.StartsWith(y))
                {
                    return ConsoleColor.Yellow;
                }
            }
            foreach (string g in green)
            {
                if (t == g)
                {
                    return ConsoleColor.Green;
                }
            }
            return ConsoleColor.Gray;
        }


        // Reads a line of text, rejects the | character (the file separator) and trims the result.
        static string ReadText(string message)
        {
            Console.Write(message);
            string text = Console.ReadLine();
            if (text == null)
            {
                SaveData();
                Environment.Exit(0);
            }
            while (text.Contains("|"))
            {
                WriteError("The character | is not allowed. Please try again.");
                Console.Write(message);
                text = Console.ReadLine();
                if (text == null)
                {
                    SaveData();
                    Environment.Exit(0);
                }
            }
            return text.Trim();
        }

        // Reads a password and hides the typed characters on the screen.
        static string ReadPassword(string message)
        {
            if (Console.IsInputRedirected)
            {
                return ReadText(message);
            }

            string password = "";
            while (true)
            {
                Console.Write(message);
                password = "";

                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        break;
                    }

                    if (key.Key == ConsoleKey.Backspace)
                    {
                        if (password.Length > 0)
                        {
                            password = password.Substring(0, password.Length - 1);
                            Console.Write("\b \b");
                        }
                        continue;
                    }

                    if (!char.IsControl(key.KeyChar))
                    {
                        password = $"{password}{key.KeyChar}";
                        Console.Write("*");
                    }
                }

                if (password.Contains("|"))
                {
                    WriteError("The character | is not allowed. Please try again.");
                    continue;
                }

                return password.Trim();
            }
        }

        // Clears the console screen.
        static void ClearScreen()
        {
            try
            {
                Console.Clear();
            }
            catch (Exception)
            {
                Console.WriteLine();
            }
        }

        // Waits for the user to press Enter.
        static void Pause()
        {
            ReadText("\nPress Enter to continue...");
        }

        // Reads a date that is not in the future. Enter means now.
        static DateTime ReadPastDate(string message)
        {
            while (true)
            {
                string text = ReadText(message);
                if (text == "")
                {
                    return DateTime.Now;
                }

                DateTime value;
                if (!DateTime.TryParse(text, out value))
                {
                    WriteError("Invalid date. Please try again.");
                    continue;
                }
                if (value.Date > DateTime.Now.Date)
                {
                    WriteError("The date cannot be in the future. Please try again.");
                    continue;
                }
                if (value.Date == DateTime.Now.Date)
                {
                    return DateTime.Now;
                }
                return value.Date + DateTime.Now.TimeOfDay;
            }
        }

        // Reads a whole number and repeats until the input is valid.
        static int ReadInt(string message)
        {
            int value;
            while (!int.TryParse(ReadText(message), out value))
            {
                WriteError("Invalid number. Please try again.");
                message = "Try again: ";
            }
            return value;
        }

        // Reads a date and repeats until the input is valid.
        static DateTime ReadDate(string message)
        {
            DateTime value;
            while (!DateTime.TryParse(ReadText(message), out value))
            {
                WriteError("Invalid date. Please try again.");
                message = "Try again: ";
            }
            return value;
        }

        // Finds a barangay by its ID. Returns null if not found.
        static Barangay FindBarangay(string id)
        {
            foreach (Barangay b in barangayList)
            {
                if (b.BarangayID == id)
                {
                    return b;
                }
            }
            return null;
        }

        // Finds a user by username. Returns null if not found.
        static User FindUser(string username)
        {
            foreach (User u in userList)
            {
                if (u.Username == username)
                {
                    return u;
                }
            }
            return null;
        }

        // Finds a medicine by barangay ID and medicine ID. Returns null if not found.
        static Medicine FindMedicine(string barangayID, string medID)
        {
            foreach (Medicine m in medicineList)
            {
                if (m.BarangayID == barangayID && m.MedID == medID)
                {
                    return m;
                }
            }
            return null;
        }

        // Returns the name of a barangay from its ID.
        static string GetBarangayName(string barangayID)
        {
            if (barangayID == "ALL")
            {
                return "All Barangays";
            }
            Barangay b = FindBarangay(barangayID);
            if (b == null)
            {
                return "Unknown Barangay";
            }
            return b.BarangayName;
        }

        // Creates a transaction (GIVE, RECEIVE or SERVICE) and adds it to the list.
        static void RecordTransaction(string barangayID, string type, string medName, int quantity, string patient, DateTime date)
        {
            Transaction t = new Transaction();
            t.TransID = NextTransactionID();
            t.Date = date;
            t.BarangayID = barangayID;
            t.Type = type;
            t.MedName = medName;
            t.Quantity = quantity;
            t.Patient = patient;
            t.DoneBy = currentUser.Username;
            transactionList.Add(t);
        }

        // Builds a Barangay object from the values and adds it to the list. Used by menus and LoadData.
        static void AddBarangayRecord(string id, string name, string address)
        {
            Barangay b = new Barangay();
            b.BarangayID = id;
            b.BarangayName = name;
            b.Address = address;
            barangayList.Add(b);
        }

        // Builds a User object from the values and adds it to the list. Used by registration and LoadData.
        static void AddUserRecord(string username, string password, string fullName, string role, string barangayID)
        {
            User u = new User();
            u.Username = username;
            u.Password = password;
            u.FullName = fullName;
            u.Role = role;
            u.BarangayID = barangayID;
            userList.Add(u);
        }

        // Runs when no accounts exist: creates the first Municipal/City Health Worker President account.
        static void FirstTimeSetup()
        {
            ShowHeader("FIRST TIME SETUP");
            Console.WriteLine("No accounts were found. Create the Municipal/City Health Worker President account.");
            Console.WriteLine("This account manages all Barangay Health Centers.\n");

            string username = "";
            while (username == "")
            {
                username = ReadText("Username: ");
                if (username == "")
                {
                    Console.WriteLine("Username is required.");
                }
            }

            string password = "";
            while (password == "")
            {
                password = ReadPassword("Password: ");
                if (password == "")
                {
                    Console.WriteLine("Password is required.");
                    continue;
                }
                string confirm = ReadPassword("Confirm password: ");
                if (confirm != password)
                {
                    WriteError("Passwords do not match. Please try again.");
                    password = "";
                }
            }

            string fullName = "";
            while (fullName == "")
            {
                fullName = ReadText("Full name: ");
                if (fullName == "")
                {
                    Console.WriteLine("Full name is required.");
                }
            }

            AddUserRecord(username, password, fullName, "Municipal/City Health Worker President", "ALL");
            SaveData();
            WriteSuccess("\nSetup complete. Municipal/City Health Worker President account created.");
            Console.WriteLine("Login, then add barangays and create their Barangay Health Worker President accounts.");
        }

        // File handling: writes every list to its text file, one line per record, using StreamWriter.
        static void SaveData()
        {
            try
            {
                using (StreamWriter writer = File.CreateText(barangayFile))
                {
                    foreach (Barangay b in barangayList)
                    {
                        writer.WriteLine($"{b.BarangayID}|{b.BarangayName}|{b.Address}");
                    }
                }

                using (StreamWriter writer = File.CreateText(userFile))
                {
                    foreach (User u in userList)
                    {
                        writer.WriteLine($"{u.Username}|{u.Password}|{u.FullName}|{u.Role}|{u.BarangayID}");
                    }
                }

                using (StreamWriter writer = File.CreateText(medFile))
                {
                    foreach (Medicine m in medicineList)
                    {
                        string letter = "T";
                        if (m is Liquid)
                            letter = "L";
                        else if (m is Capsule)
                            letter = "C";
                        else if (m is Ointment)
                            letter = "O";

                        writer.WriteLine($"{letter}|{m.BarangayID}|{m.MedID}|{m.Name}|{m.Quantity}|{m.MinLevel}|{m.ExpDate:yyyy-MM-dd}|{m.Supplier}|{m.Strength}");
                    }
                }

                using (StreamWriter writer = File.CreateText(transFile))
                {
                    foreach (Transaction t in transactionList)
                    {
                        writer.WriteLine($"{t.TransID}|{t.Date:yyyy-MM-dd HH:mm:ss}|{t.BarangayID}|{t.Type}|{t.MedName}|{t.Quantity}|{t.Patient}|{t.DoneBy}");
                    }
                }

                using (StreamWriter writer = File.CreateText(equipFile))
                {
                    foreach (Equipment e in equipmentList)
                    {
                        writer.WriteLine($"{e.BarangayID}|{e.EquipID}|{e.Name}|{e.Units}|{e.Status}");
                    }
                }

                using (StreamWriter writer = File.CreateText(requestFile))
                {
                    foreach (Request r in requestList)
                    {
                        writer.WriteLine($"{r.RequestID}|{r.Date:yyyy-MM-dd HH:mm:ss}|{r.BarangayID}|{r.Patient}|{r.Need}|{r.Detail}|{r.Quantity}|{r.Status}");
                    }
                }

                using (StreamWriter writer = File.CreateText(healthFile))
                {
                    foreach (HealthRecord h in healthList)
                    {
                        writer.WriteLine($"{h.RecordID}|{h.Date:yyyy-MM-dd HH:mm:ss}|{h.BarangayID}|{h.Patient}|{h.Type}|{h.Result}|{h.RecordedBy}|{h.Status}");
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to save data: {ex.Message}");
            }
        }

        // File handling: reads every text file with StreamReader, skips damaged lines and saves .bak backups if any were found.
        static void LoadData()
        {
            int damagedLines = 0;

            try
            {
                if (File.Exists(barangayFile))
                {
                    using (StreamReader reader = File.OpenText(barangayFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                AddBarangayRecord(parts[0], parts[1], parts[2]);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(barangayFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the barangay file: {ex.Message}");
            }

            try
            {
                if (File.Exists(userFile))
                {
                    using (StreamReader reader = File.OpenText(userFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                AddUserRecord(parts[0], parts[1], parts[2], parts[3], parts[4]);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(userFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the user file: {ex.Message}");
            }

            try
            {
                if (File.Exists(medFile))
                {
                    using (StreamReader reader = File.OpenText(medFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                Medicine med = null;

                                if (parts[0] == "T")
                                    med = new Tablet();
                                else if (parts[0] == "L")
                                    med = new Liquid();
                                else if (parts[0] == "C")
                                    med = new Capsule();
                                else if (parts[0] == "O")
                                    med = new Ointment();

                                if (med != null)
                                {
                                    med.BarangayID = parts[1];
                                    med.MedID = parts[2];
                                    med.Name = parts[3];
                                    med.Quantity = int.Parse(parts[4]);
                                    med.MinLevel = int.Parse(parts[5]);
                                    med.ExpDate = DateTime.Parse(parts[6]);
                                    med.Supplier = parts[7];
                                    med.Strength = parts[8];
                                    medicineList.Add(med);
                                }
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(medFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the medicine file: {ex.Message}");
            }

            try
            {
                if (File.Exists(transFile))
                {
                    using (StreamReader reader = File.OpenText(transFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                Transaction t = new Transaction();
                                t.TransID = parts[0];
                                t.Date = DateTime.Parse(parts[1]);
                                t.BarangayID = parts[2];
                                t.Type = parts[3];
                                t.MedName = parts[4];
                                t.Quantity = int.Parse(parts[5]);
                                t.Patient = parts[6];
                                t.DoneBy = parts[7];
                                transactionList.Add(t);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(transFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the transaction file: {ex.Message}");
            }

            try
            {
                if (File.Exists(equipFile))
                {
                    using (StreamReader reader = File.OpenText(equipFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                AddEquipmentRecord(parts[0], parts[1], parts[2], int.Parse(parts[3]), parts[4]);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(equipFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the equipment file: {ex.Message}");
            }

            try
            {
                if (File.Exists(requestFile))
                {
                    using (StreamReader reader = File.OpenText(requestFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                AddRequestRecord(parts[0], DateTime.Parse(parts[1]), parts[2], parts[3], parts[4], parts[5], int.Parse(parts[6]), parts[7]);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(requestFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the request file: {ex.Message}");
            }

            try
            {
                if (File.Exists(healthFile))
                {
                    using (StreamReader reader = File.OpenText(healthFile))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line == "")
                            {
                                continue;
                            }

                            try
                            {
                                string[] parts = line.Split('|');
                                AddHealthRecord(parts[0], DateTime.Parse(parts[1]), parts[2], parts[3], parts[4], parts[5], parts.Length > 7 ? parts[7] : "-", parts[6]);
                            }
                            catch (Exception)
                            {
                                damagedLines++;
                                WriteWarning($"Skipped a damaged line in {Path.GetFileName(healthFile)}: {line}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteError($"Failed to read the health record file: {ex.Message}");
            }

            if (damagedLines > 0)
            {
                string[] allFiles = { barangayFile, userFile, medFile, transFile, equipFile, requestFile, healthFile };
                foreach (string path in allFiles)
                {
                    try
                    {
                        if (File.Exists(path))
                        {
                            File.Copy(path, $"{path}.bak", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteError($"Could not back up {path}: {ex.Message}");
                    }
                }
                WriteWarning($"{damagedLines} damaged line(s) were skipped. A backup copy of each data file was saved with the extension .bak.");
            }
        }
    }
}
