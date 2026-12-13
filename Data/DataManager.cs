using ROC.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace ROC.Data
{
    public class DataManager
    {
        private static DataManager _instance;
        private DatabaseManager _database;
        private List<Student> _students;
        private List<Vehicle> _vehicles;
        private List<TestResult> _testResults;
        private List<Unit> _units;
        private Admin _admin;
        private string _dataDirectory;

        private DataManager()
        {
            // Use application directory for portable deployment
            string appDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            _dataDirectory = Path.Combine(appDirectory, "Data");

            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }

            // Initialize database
            _database = new DatabaseManager();

            // Migrate from text files if they exist and database is empty
            MigrateFromTextFiles();

            // Initialize default vehicles if database is empty
            InitializeDefaultVehicles();
            
            // Load data from database
            LoadData();
            
            InitializeAdmin();
        }

        public static DataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DataManager();
                }
                return _instance;
            }
        }

        private void InitializeAdmin()
        {
            _admin = _database.GetAdmin();
            if (_admin == null)
            {
                _admin = new Admin
                {
                    Username = "admin",
                    PasswordHash = Admin.HashPassword("admin123")
                };
                _database.SaveAdmin(_admin);
            }
        }

        public bool ValidateAdmin(string username, string password)
        {
            if (_admin == null) return false;
            return _admin.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                   _admin.VerifyPassword(password);
        }

        public void ChangeAdminPassword(string newPassword)
        {
            if (_admin == null) return;
            _admin.PasswordHash = Admin.HashPassword(newPassword);
            _database.SaveAdmin(_admin);
        }

        private void InitializeDefaultVehicles()
        {
            // Only initialize if no vehicles exist
            var vehicles = _database.GetAllVehicles();
            if (vehicles.Count > 0) return;

            var defaultVehicles = new List<Vehicle>
            {
                new Vehicle(1, "M1 Abrams", VehicleType.Friendly, "Main Battle Tank - US"),
                new Vehicle(2, "M2 Bradley", VehicleType.Friendly, "Infantry Fighting Vehicle - US"),
                new Vehicle(3, "M113", VehicleType.Friendly, "Armored Personnel Carrier - US"),
                new Vehicle(4, "HMMWV", VehicleType.Friendly, "High Mobility Multipurpose Wheeled Vehicle - US"),
                new Vehicle(5, "Stryker", VehicleType.Friendly, "Armored Fighting Vehicle - US"),
                new Vehicle(6, "T-72", VehicleType.Enemy, "Main Battle Tank"),
                new Vehicle(7, "T-90", VehicleType.Enemy, "Main Battle Tank"),
                new Vehicle(8, "BMP-2", VehicleType.Enemy, "Infantry Fighting Vehicle"),
                new Vehicle(9, "BTR-80", VehicleType.Enemy, "Armored Personnel Carrier"),
                new Vehicle(10, "BRDM-2", VehicleType.Enemy, "Reconnaissance Vehicle")
            };

            foreach (var vehicle in defaultVehicles)
            {
                _database.AddVehicle(vehicle);
            }
        }

        private void MigrateFromTextFiles()
        {
            try
            {
                // Check if database is empty
                if (_database.GetAllStudents().Count > 0) return;

                // Migrate vehicles
                MigrateVehicles();
                
                // Migrate units
                MigrateUnits();
                
                // Migrate students
                MigrateStudents();
                
                // Migrate test results
                MigrateTestResults();
                
                // Migrate admin
                MigrateAdmin();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Migration from text files encountered an issue: " + ex.Message);
            }
        }

        private void MigrateVehicles()
        {
            string filePath = Path.Combine(_dataDirectory, "vehicles.txt");
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    var vehicle = new Vehicle
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Type = (VehicleType)Enum.Parse(typeof(VehicleType), parts[2]),
                        Description = parts[3]
                    };

                    // Load image paths
                    for (int i = 4; i < parts.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(parts[i])) continue;

                        var imageParts = parts[i].Split(new[] { ':' }, 2);
                        if (imageParts.Length == 2)
                        {
                            try
                            {
                                SightType sightType = (SightType)Enum.Parse(typeof(SightType), imageParts[0]);
                                vehicle.ImagePaths[sightType] = imageParts[1];
                            }
                            catch { }
                        }
                    }

                    _database.AddVehicle(vehicle);
                }
            }
        }

        private void MigrateUnits()
        {
            string filePath = Path.Combine(_dataDirectory, "units.txt");
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length >= 4)
                {
                    var unit = new Unit
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Description = parts[2]
                    };

                    if (!string.IsNullOrWhiteSpace(parts[3]))
                    {
                        unit.VehicleIds = parts[3].Split('|')
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => int.Parse(s.Trim()))
                            .ToList();
                    }

                    _database.AddUnit(unit);
                }
            }
        }

        private void MigrateStudents()
        {
            string filePath = Path.Combine(_dataDirectory, "students.txt");
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');

                if (parts.Length >= 8)
                {
                    var student = new Student
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Rank = parts[2],
                        UnitId = int.Parse(parts[3]),
                        EnrollmentDate = DateTime.Parse(parts[4]),
                        HasCompletedPreTest = bool.Parse(parts[5]),
                        HasCompletedTraining = bool.Parse(parts[6]),
                        TrainingSessionsCompleted = int.Parse(parts[7])
                    };
                    _database.AddStudent(student);
                }
                else if (parts.Length >= 4)
                {
                    var student = new Student
                    {
                        Id = int.Parse(parts[0]),
                        Name = parts[1],
                        Rank = parts[2],
                        UnitId = 0,
                        EnrollmentDate = DateTime.Parse(parts[3]),
                        HasCompletedPreTest = false,
                        HasCompletedTraining = false,
                        TrainingSessionsCompleted = 0
                    };
                    _database.AddStudent(student);
                }
            }
        }

        private void MigrateTestResults()
        {
            string filePath = Path.Combine(_dataDirectory, "results.txt");
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length >= 8)
                {
                    var result = new TestResult
                    {
                        Id = int.Parse(parts[0]),
                        StudentId = int.Parse(parts[1]),
                        Type = (TestType)Enum.Parse(typeof(TestType), parts[2]),
                        Date = DateTime.Parse(parts[3]),
                        TotalQuestions = int.Parse(parts[4]),
                        CorrectAnswers = int.Parse(parts[5]),
                        Score = double.Parse(parts[6]),
                        Duration = TimeSpan.FromSeconds(double.Parse(parts[7]))
                    };
                    _database.AddTestResult(result);
                }
            }
        }

        private void MigrateAdmin()
        {
            string filePath = Path.Combine(_dataDirectory, "admin.txt");
            if (!File.Exists(filePath)) return;

            string data = File.ReadAllText(filePath);
            var parts = data.Split('|');
            if (parts.Length >= 2)
            {
                var admin = new Admin
                {
                    Username = parts[0],
                    PasswordHash = parts[1]
                };
                _database.SaveAdmin(admin);
            }
        }

        // Unit Management Methods
        public List<Unit> GetAllUnits()
        {
            return _database.GetAllUnits();
        }

        public Unit GetUnitById(int id)
        {
            return _database.GetUnitById(id);
        }

        public void AddUnit(Unit unit)
        {
            _database.AddUnit(unit);
            _units = null; // Clear cache
        }

        public void UpdateUnit(Unit unit)
        {
            _database.UpdateUnit(unit);
            _units = null; // Clear cache
        }

        public void DeleteUnit(int id)
        {
            _database.DeleteUnit(id);
            _units = null; // Clear cache
        }

        public List<Vehicle> GetVehiclesByUnitId(int unitId)
        {
            var unit = GetUnitById(unitId);
            if (unit == null) return new List<Vehicle>();

            var allVehicles = GetAllVehicles();
            return allVehicles.Where(v => unit.VehicleIds.Contains(v.Id)).ToList();
        }

        public List<Vehicle> GetVehiclesForTest(int studentId)
        {
            var student = GetStudentById(studentId);
            if (student == null || student.UnitId == 0)
            {
                return GetVehiclesWithImages();
            }

            var unit = GetUnitById(student.UnitId);
            if (unit == null) return new List<Vehicle>();

            var allVehicles = GetAllVehicles();
            return allVehicles.Where(v => unit.VehicleIds.Contains(v.Id) && v.HasValidImages()).ToList();
        }

        // Student Management Methods
        public List<Student> GetAllStudents()
        {
            return _database.GetAllStudents();
        }

        public Student GetStudentById(int id)
        {
            return _database.GetStudentById(id);
        }

        public Student GetStudentByName(string name)
        {
            var students = GetAllStudents();
            return students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public Student AddStudent(string name, string rank, int unitId)
        {
            var student = new Student(0, name, rank, unitId);
            _database.AddStudent(student);
            return student;
        }

        public void UpdateStudent(Student student)
        {
            _database.UpdateStudent(student);
        }

        public void DeleteStudent(int id)
        {
            _database.DeleteStudent(id);
        }

        // Test Progress Tracking
        public void MarkPreTestComplete(int studentId)
        {
            var student = GetStudentById(studentId);
            if (student != null)
            {
                student.HasCompletedPreTest = true;
                _database.UpdateStudent(student);
            }
        }

        public void MarkTrainingComplete(int studentId)
        {
            var student = GetStudentById(studentId);
            if (student != null)
            {
                student.HasCompletedTraining = true;
                student.TrainingSessionsCompleted++;
                _database.UpdateStudent(student);
            }
        }

        public void IncrementTrainingSession(int studentId)
        {
            var student = GetStudentById(studentId);
            if (student != null)
            {
                student.TrainingSessionsCompleted++;
                if (student.TrainingSessionsCompleted >= 1)
                {
                    student.HasCompletedTraining = true;
                }
                _database.UpdateStudent(student);
            }
        }

        public bool CanAccessTraining(int studentId)
        {
            var student = GetStudentById(studentId);
            return student != null && student.HasCompletedPreTest;
        }

        public bool CanAccessPostTest(int studentId)
        {
            var student = GetStudentById(studentId);
            return student != null && student.HasCompletedPreTest && student.HasCompletedTraining;
        }

        // Vehicle Management Methods
        public List<Vehicle> GetAllVehicles()
        {
            return _database.GetAllVehicles();
        }

        public List<Vehicle> GetVehiclesByType(VehicleType type)
        {
            var vehicles = GetAllVehicles();
            return vehicles.Where(v => v.Type == type).ToList();
        }

        public List<Vehicle> GetVehiclesWithImages()
        {
            var vehicles = GetAllVehicles();
            return vehicles.Where(v => v.HasValidImages()).ToList();
        }

        public void AddOrUpdateVehicle(Vehicle vehicle)
        {
            if (vehicle.Id == 0 || GetAllVehicles().All(v => v.Id != vehicle.Id))
            {
                _database.AddVehicle(vehicle);
            }
            else
            {
                _database.UpdateVehicle(vehicle);
            }
        }

        public void DeleteVehicle(int vehicleId)
        {
            _database.DeleteVehicle(vehicleId);
        }

        // Test Result Methods
        public void AddTestResult(TestResult result)
        {
            result.CalculateScore();
            _database.AddTestResult(result);
        }

        public List<TestResult> GetStudentResults(int studentId)
        {
            return _database.GetStudentResults(studentId);
        }

        public TestResult GetLastPreTest(int studentId)
        {
            var results = GetStudentResults(studentId);
            return results.Where(r => r.Type == TestType.PreTest)
                         .OrderByDescending(r => r.Date)
                         .FirstOrDefault();
        }

        public TestResult GetLastPostTest(int studentId)
        {
            var results = GetStudentResults(studentId);
            return results.Where(r => r.Type == TestType.PostTest)
                         .OrderByDescending(r => r.Date)
                         .FirstOrDefault();
        }

        public List<TestResult> GetAllTestResults()
        {
            return _database.GetAllTestResults();
        }

        // Statistics
        public int GetTotalAttendees()
        {
            return GetAllStudents().Count;
        }

        // Load data from database (called on initialization)
        private void LoadData()
        {
            _students = _database.GetAllStudents();
            _vehicles = _database.GetAllVehicles();
            _testResults = _database.GetAllTestResults();
            _units = _database.GetAllUnits();
        }
    }
}
