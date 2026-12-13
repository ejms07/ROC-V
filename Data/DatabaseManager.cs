using Microsoft.Data.Sqlite;
using ROC.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace ROC.Data
{
    public class DatabaseManager
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public DatabaseManager()
        {
            // Use application directory for portable deployment
            string appDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string dataDirectory = Path.Combine(appDirectory, "Data");
            
            if (!Directory.Exists(dataDirectory))
            {
                Directory.CreateDirectory(dataDirectory);
            }

            _databasePath = Path.Combine(dataDirectory, "rocv.db");
            _connectionString = $"Data Source={_databasePath}";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // Create Admin table
                var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Admin (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL,
                        PasswordHash TEXT NOT NULL
                    );
                ";
                command.ExecuteNonQuery();

                // Create Units table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Units (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT
                    );
                ";
                command.ExecuteNonQuery();

                // Create Students table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Students (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Rank TEXT NOT NULL,
                        UnitId INTEGER DEFAULT 0,
                        EnrollmentDate TEXT NOT NULL,
                        HasCompletedPreTest INTEGER DEFAULT 0,
                        HasCompletedTraining INTEGER DEFAULT 0,
                        TrainingSessionsCompleted INTEGER DEFAULT 0,
                        FOREIGN KEY (UnitId) REFERENCES Units(Id)
                    );
                ";
                command.ExecuteNonQuery();

                // Create Vehicles table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Vehicles (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Type INTEGER NOT NULL,
                        Description TEXT
                    );
                ";
                command.ExecuteNonQuery();

                // Create VehicleImages table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS VehicleImages (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        VehicleId INTEGER NOT NULL,
                        SightType INTEGER NOT NULL,
                        ImagePath TEXT NOT NULL,
                        FOREIGN KEY (VehicleId) REFERENCES Vehicles(Id) ON DELETE CASCADE,
                        UNIQUE(VehicleId, SightType)
                    );
                ";
                command.ExecuteNonQuery();

                // Create UnitVehicles junction table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS UnitVehicles (
                        UnitId INTEGER NOT NULL,
                        VehicleId INTEGER NOT NULL,
                        PRIMARY KEY (UnitId, VehicleId),
                        FOREIGN KEY (UnitId) REFERENCES Units(Id) ON DELETE CASCADE,
                        FOREIGN KEY (VehicleId) REFERENCES Vehicles(Id) ON DELETE CASCADE
                    );
                ";
                command.ExecuteNonQuery();

                // Create TestResults table
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS TestResults (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        StudentId INTEGER NOT NULL,
                        Type INTEGER NOT NULL,
                        Date TEXT NOT NULL,
                        TotalQuestions INTEGER NOT NULL,
                        CorrectAnswers INTEGER NOT NULL,
                        Score REAL NOT NULL,
                        Duration REAL NOT NULL,
                        FOREIGN KEY (StudentId) REFERENCES Students(Id) ON DELETE CASCADE
                    );
                ";
                command.ExecuteNonQuery();

                // Create indexes for better performance
                command.CommandText = "CREATE INDEX IF NOT EXISTS idx_students_unitid ON Students(UnitId);";
                command.ExecuteNonQuery();

                command.CommandText = "CREATE INDEX IF NOT EXISTS idx_testresults_studentid ON TestResults(StudentId);";
                command.ExecuteNonQuery();

                command.CommandText = "CREATE INDEX IF NOT EXISTS idx_testresults_type ON TestResults(Type);";
                command.ExecuteNonQuery();

                command.CommandText = "CREATE INDEX IF NOT EXISTS idx_vehicleimages_vehicleid ON VehicleImages(VehicleId);";
                command.ExecuteNonQuery();
            }
        }

        #region Admin Methods

        public Admin GetAdmin()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Username, PasswordHash FROM Admin LIMIT 1;";

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Admin
                        {
                            Username = reader.GetString(0),
                            PasswordHash = reader.GetString(1)
                        };
                    }
                }
            }
            return null;
        }

        public void SaveAdmin(Admin admin)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();

                // Delete existing admin and insert new one
                command.CommandText = "DELETE FROM Admin;";
                command.ExecuteNonQuery();

                command.CommandText = @"
                    INSERT INTO Admin (Username, PasswordHash)
                    VALUES (@username, @passwordHash);
                ";
                command.Parameters.AddWithValue("@username", admin.Username);
                command.Parameters.AddWithValue("@passwordHash", admin.PasswordHash);
                command.ExecuteNonQuery();
            }
        }

        #endregion

        #region Unit Methods

        public List<Unit> GetAllUnits()
        {
            var units = new List<Unit>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, Description FROM Units ORDER BY Name;";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var unit = new Unit
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            VehicleIds = new List<int>()
                        };

                        // Load vehicle IDs
                        unit.VehicleIds = GetUnitVehicleIds(connection, unit.Id);
                        units.Add(unit);
                    }
                }
            }

            return units;
        }

        public Unit GetUnitById(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, Description FROM Units WHERE Id = @id;";
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var unit = new Unit
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            VehicleIds = GetUnitVehicleIds(connection, id)
                        };
                        return unit;
                    }
                }
            }
            return null;
        }

        private List<int> GetUnitVehicleIds(SqliteConnection connection, int unitId)
        {
            var vehicleIds = new List<int>();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT VehicleId FROM UnitVehicles WHERE UnitId = @unitId;";
            command.Parameters.AddWithValue("@unitId", unitId);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehicleIds.Add(reader.GetInt32(0));
                }
            }

            return vehicleIds;
        }

        public void AddUnit(Unit unit)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var command = connection.CreateCommand();
                        command.CommandText = @"
                            INSERT INTO Units (Name, Description)
                            VALUES (@name, @description);
                            SELECT last_insert_rowid();
                        ";
                        command.Parameters.AddWithValue("@name", unit.Name);
                        command.Parameters.AddWithValue("@description", unit.Description ?? "");
                        
                        unit.Id = Convert.ToInt32(command.ExecuteScalar());

                        // Add vehicle associations
                        SaveUnitVehicles(connection, unit.Id, unit.VehicleIds);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateUnit(Unit unit)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var command = connection.CreateCommand();
                        command.CommandText = @"
                            UPDATE Units
                            SET Name = @name, Description = @description
                            WHERE Id = @id;
                        ";
                        command.Parameters.AddWithValue("@id", unit.Id);
                        command.Parameters.AddWithValue("@name", unit.Name);
                        command.Parameters.AddWithValue("@description", unit.Description ?? "");
                        command.ExecuteNonQuery();

                        // Update vehicle associations
                        command.CommandText = "DELETE FROM UnitVehicles WHERE UnitId = @unitId;";
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@unitId", unit.Id);
                        command.ExecuteNonQuery();

                        SaveUnitVehicles(connection, unit.Id, unit.VehicleIds);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void SaveUnitVehicles(SqliteConnection connection, int unitId, List<int> vehicleIds)
        {
            if (vehicleIds == null || vehicleIds.Count == 0) return;

            var command = connection.CreateCommand();
            foreach (var vehicleId in vehicleIds)
            {
                command.CommandText = "INSERT INTO UnitVehicles (UnitId, VehicleId) VALUES (@unitId, @vehicleId);";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@unitId", unitId);
                command.Parameters.AddWithValue("@vehicleId", vehicleId);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteUnit(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Units WHERE Id = @id;";
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        #endregion

        #region Student Methods

        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Id, Name, Rank, UnitId, EnrollmentDate, 
                           HasCompletedPreTest, HasCompletedTraining, TrainingSessionsCompleted
                    FROM Students
                    ORDER BY Name;
                ";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Rank = reader.GetString(2),
                            UnitId = reader.GetInt32(3),
                            EnrollmentDate = DateTime.Parse(reader.GetString(4)),
                            HasCompletedPreTest = reader.GetInt32(5) == 1,
                            HasCompletedTraining = reader.GetInt32(6) == 1,
                            TrainingSessionsCompleted = reader.GetInt32(7)
                        });
                    }
                }
            }

            return students;
        }

        public Student GetStudentById(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Id, Name, Rank, UnitId, EnrollmentDate, 
                           HasCompletedPreTest, HasCompletedTraining, TrainingSessionsCompleted
                    FROM Students
                    WHERE Id = @id;
                ";
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Student
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Rank = reader.GetString(2),
                            UnitId = reader.GetInt32(3),
                            EnrollmentDate = DateTime.Parse(reader.GetString(4)),
                            HasCompletedPreTest = reader.GetInt32(5) == 1,
                            HasCompletedTraining = reader.GetInt32(6) == 1,
                            TrainingSessionsCompleted = reader.GetInt32(7)
                        };
                    }
                }
            }
            return null;
        }

        public void AddStudent(Student student)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Students (Name, Rank, UnitId, EnrollmentDate, 
                                        HasCompletedPreTest, HasCompletedTraining, TrainingSessionsCompleted)
                    VALUES (@name, @rank, @unitId, @enrollmentDate, 
                            @hasCompletedPreTest, @hasCompletedTraining, @trainingSessionsCompleted);
                    SELECT last_insert_rowid();
                ";
                command.Parameters.AddWithValue("@name", student.Name);
                command.Parameters.AddWithValue("@rank", student.Rank);
                command.Parameters.AddWithValue("@unitId", student.UnitId);
                command.Parameters.AddWithValue("@enrollmentDate", student.EnrollmentDate.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@hasCompletedPreTest", student.HasCompletedPreTest ? 1 : 0);
                command.Parameters.AddWithValue("@hasCompletedTraining", student.HasCompletedTraining ? 1 : 0);
                command.Parameters.AddWithValue("@trainingSessionsCompleted", student.TrainingSessionsCompleted);

                student.Id = Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void UpdateStudent(Student student)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    UPDATE Students
                    SET Name = @name, Rank = @rank, UnitId = @unitId,
                        HasCompletedPreTest = @hasCompletedPreTest,
                        HasCompletedTraining = @hasCompletedTraining,
                        TrainingSessionsCompleted = @trainingSessionsCompleted
                    WHERE Id = @id;
                ";
                command.Parameters.AddWithValue("@id", student.Id);
                command.Parameters.AddWithValue("@name", student.Name);
                command.Parameters.AddWithValue("@rank", student.Rank);
                command.Parameters.AddWithValue("@unitId", student.UnitId);
                command.Parameters.AddWithValue("@hasCompletedPreTest", student.HasCompletedPreTest ? 1 : 0);
                command.Parameters.AddWithValue("@hasCompletedTraining", student.HasCompletedTraining ? 1 : 0);
                command.Parameters.AddWithValue("@trainingSessionsCompleted", student.TrainingSessionsCompleted);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Students WHERE Id = @id;";
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        #endregion

        #region Vehicle Methods

        public List<Vehicle> GetAllVehicles()
        {
            var vehicles = new List<Vehicle>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name, Type, Description FROM Vehicles ORDER BY Name;";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var vehicle = new Vehicle
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Type = (VehicleType)reader.GetInt32(2),
                            Description = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        };

                        // Load images
                        LoadVehicleImages(connection, vehicle);
                        vehicles.Add(vehicle);
                    }
                }
            }

            return vehicles;
        }

        private void LoadVehicleImages(SqliteConnection connection, Vehicle vehicle)
        {
            var command = connection.CreateCommand();
            command.CommandText = "SELECT SightType, ImagePath FROM VehicleImages WHERE VehicleId = @vehicleId;";
            command.Parameters.AddWithValue("@vehicleId", vehicle.Id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var sightType = (SightType)reader.GetInt32(0);
                    var imagePath = reader.GetString(1);
                    vehicle.ImagePaths[sightType] = imagePath;
                }
            }
        }

        public void AddVehicle(Vehicle vehicle)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var command = connection.CreateCommand();
                        command.CommandText = @"
                            INSERT INTO Vehicles (Name, Type, Description)
                            VALUES (@name, @type, @description);
                            SELECT last_insert_rowid();
                        ";
                        command.Parameters.AddWithValue("@name", vehicle.Name);
                        command.Parameters.AddWithValue("@type", (int)vehicle.Type);
                        command.Parameters.AddWithValue("@description", vehicle.Description ?? "");

                        vehicle.Id = Convert.ToInt32(command.ExecuteScalar());

                        // Save images
                        SaveVehicleImages(connection, vehicle);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateVehicle(Vehicle vehicle)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var command = connection.CreateCommand();
                        command.CommandText = @"
                            UPDATE Vehicles
                            SET Name = @name, Type = @type, Description = @description
                            WHERE Id = @id;
                        ";
                        command.Parameters.AddWithValue("@id", vehicle.Id);
                        command.Parameters.AddWithValue("@name", vehicle.Name);
                        command.Parameters.AddWithValue("@type", (int)vehicle.Type);
                        command.Parameters.AddWithValue("@description", vehicle.Description ?? "");
                        command.ExecuteNonQuery();

                        // Update images
                        command.CommandText = "DELETE FROM VehicleImages WHERE VehicleId = @vehicleId;";
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@vehicleId", vehicle.Id);
                        command.ExecuteNonQuery();

                        SaveVehicleImages(connection, vehicle);

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void SaveVehicleImages(SqliteConnection connection, Vehicle vehicle)
        {
            if (vehicle.ImagePaths == null || vehicle.ImagePaths.Count == 0) return;

            var command = connection.CreateCommand();
            foreach (var kvp in vehicle.ImagePaths)
            {
                command.CommandText = @"
                    INSERT OR REPLACE INTO VehicleImages (VehicleId, SightType, ImagePath)
                    VALUES (@vehicleId, @sightType, @imagePath);
                ";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@vehicleId", vehicle.Id);
                command.Parameters.AddWithValue("@sightType", (int)kvp.Key);
                command.Parameters.AddWithValue("@imagePath", kvp.Value);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteVehicle(int id)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Vehicles WHERE Id = @id;";
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        #endregion

        #region TestResult Methods

        public List<TestResult> GetAllTestResults()
        {
            var results = new List<TestResult>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Id, StudentId, Type, Date, TotalQuestions, CorrectAnswers, Score, Duration
                    FROM TestResults
                    ORDER BY Date DESC;
                ";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new TestResult
                        {
                            Id = reader.GetInt32(0),
                            StudentId = reader.GetInt32(1),
                            Type = (TestType)reader.GetInt32(2),
                            Date = DateTime.Parse(reader.GetString(3)),
                            TotalQuestions = reader.GetInt32(4),
                            CorrectAnswers = reader.GetInt32(5),
                            Score = reader.GetDouble(6),
                            Duration = TimeSpan.FromSeconds(reader.GetDouble(7))
                        });
                    }
                }
            }

            return results;
        }

        public List<TestResult> GetStudentResults(int studentId)
        {
            var results = new List<TestResult>();

            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT Id, StudentId, Type, Date, TotalQuestions, CorrectAnswers, Score, Duration
                    FROM TestResults
                    WHERE StudentId = @studentId
                    ORDER BY Date;
                ";
                command.Parameters.AddWithValue("@studentId", studentId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(new TestResult
                        {
                            Id = reader.GetInt32(0),
                            StudentId = reader.GetInt32(1),
                            Type = (TestType)reader.GetInt32(2),
                            Date = DateTime.Parse(reader.GetString(3)),
                            TotalQuestions = reader.GetInt32(4),
                            CorrectAnswers = reader.GetInt32(5),
                            Score = reader.GetDouble(6),
                            Duration = TimeSpan.FromSeconds(reader.GetDouble(7))
                        });
                    }
                }
            }

            return results;
        }

        public void AddTestResult(TestResult result)
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO TestResults (StudentId, Type, Date, TotalQuestions, CorrectAnswers, Score, Duration)
                    VALUES (@studentId, @type, @date, @totalQuestions, @correctAnswers, @score, @duration);
                    SELECT last_insert_rowid();
                ";
                command.Parameters.AddWithValue("@studentId", result.StudentId);
                command.Parameters.AddWithValue("@type", (int)result.Type);
                command.Parameters.AddWithValue("@date", result.Date.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@totalQuestions", result.TotalQuestions);
                command.Parameters.AddWithValue("@correctAnswers", result.CorrectAnswers);
                command.Parameters.AddWithValue("@score", result.Score);
                command.Parameters.AddWithValue("@duration", result.Duration.TotalSeconds);

                result.Id = Convert.ToInt32(command.ExecuteScalar());
            }
        }

        #endregion
    }
}
