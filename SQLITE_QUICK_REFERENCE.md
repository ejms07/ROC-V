# SQLite Implementation Quick Reference

## ?? Quick Overview

The ROC-V Trainer now uses **SQLite** instead of text files for data storage.

---

## ?? File Structure

### Before (Text Files)
```
%APPDATA%\ROC_Trainer\
??? admin.txt
??? students.txt
??? units.txt
??? vehicles.txt
??? results.txt
```

### After (SQLite)
```
%APPDATA%\ROC_Trainer\
??? rocv.db          ? Single database file
??? admin.txt        ? Backup (migration source)
??? students.txt     ? Backup (migration source)
??? units.txt        ? Backup (migration source)
??? vehicles.txt     ? Backup (migration source)
??? results.txt      ? Backup (migration source)
```

---

## ??? Architecture

### Class Hierarchy

```
DataManager (Singleton)
    ??? Uses ? DatabaseManager
    ?   ??? Uses ? Microsoft.Data.Sqlite
    ?
    ??? Provides public API to:
        ??? Forms (UI Layer)
        ??? Models (Data Layer)
```

### Responsibilities

**DataManager.cs**
- Public API for application
- Caching layer
- Business logic
- Migration orchestration

**DatabaseManager.cs**
- Database operations
- SQL query execution
- Connection management
- CRUD operations

---

## ?? Code Examples

### Adding a Student

```csharp
// Old way (still works the same!)
var student = DataManager.Instance.AddStudent("John Doe", "SGT", 1);

// Internally now uses:
// _database.AddStudent(student);
```

### Getting All Students

```csharp
// Old way (still works the same!)
var students = DataManager.Instance.GetAllStudents();

// Internally now uses:
// _database.GetAllStudents();
```

### Updating a Student

```csharp
var student = DataManager.Instance.GetStudentById(1);
student.Rank = "SSG";
DataManager.Instance.UpdateStudent(student);

// Internally uses:
// _database.UpdateStudent(student);
```

### Complex Queries (Example)

```csharp
// Get vehicles for a student's unit
var vehicles = DataManager.Instance.GetVehiclesForTest(studentId);

// Internally:
// 1. Gets student from database
// 2. Gets unit by student's UnitId
// 3. Filters vehicles by unit's VehicleIds
// 4. Returns only vehicles with images
```

---

## ??? Database Schema

### Core Tables

```
Admin
??? Id (PK)
??? Username
??? PasswordHash

Units
??? Id (PK)
??? Name
??? Description

Students
??? Id (PK)
??? Name
??? Rank
??? UnitId (FK ? Units)
??? EnrollmentDate
??? HasCompletedPreTest
??? HasCompletedTraining
??? TrainingSessionsCompleted

Vehicles
??? Id (PK)
??? Name
??? Type
??? Description

VehicleImages
??? Id (PK)
??? VehicleId (FK ? Vehicles)
??? SightType
??? ImagePath

UnitVehicles (Junction)
??? UnitId (PK, FK ? Units)
??? VehicleId (PK, FK ? Vehicles)

TestResults
??? Id (PK)
??? StudentId (FK ? Students)
??? Type
??? Date
??? TotalQuestions
??? CorrectAnswers
??? Score
??? Duration
```

---

## ?? Common Operations

### DatabaseManager Methods

#### Admin
```csharp
Admin GetAdmin()
void SaveAdmin(Admin admin)
```

#### Units
```csharp
List<Unit> GetAllUnits()
Unit GetUnitById(int id)
void AddUnit(Unit unit)
void UpdateUnit(Unit unit)
void DeleteUnit(int id)
```

#### Students
```csharp
List<Student> GetAllStudents()
Student GetStudentById(int id)
void AddStudent(Student student)
void UpdateStudent(Student student)
void DeleteStudent(int id)
```

#### Vehicles
```csharp
List<Vehicle> GetAllVehicles()
void AddVehicle(Vehicle vehicle)
void UpdateVehicle(Vehicle vehicle)
void DeleteVehicle(int id)
```

#### Test Results
```csharp
List<TestResult> GetAllTestResults()
List<TestResult> GetStudentResults(int studentId)
void AddTestResult(TestResult result)
```

---

## ?? Security Features

### SQL Injection Prevention

**? Bad (vulnerable):**
```csharp
string sql = $"SELECT * FROM Students WHERE Name = '{name}'";
```

**? Good (secure):**
```csharp
var command = connection.CreateCommand();
command.CommandText = "SELECT * FROM Students WHERE Name = @name";
command.Parameters.AddWithValue("@name", name);
```

All queries in `DatabaseManager` use **parameterized queries**.

### Transaction Safety

```csharp
using (var transaction = connection.BeginTransaction())
{
    try
    {
        // Multiple operations
        command.ExecuteNonQuery();
        // More operations
        
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

---

## ?? Performance Tips

### Indexes Created

```sql
-- Student lookups by unit
CREATE INDEX idx_students_unitid ON Students(UnitId);

-- Test result queries
CREATE INDEX idx_testresults_studentid ON TestResults(StudentId);
CREATE INDEX idx_testresults_type ON TestResults(Type);

-- Vehicle image lookups
CREATE INDEX idx_vehicleimages_vehicleid ON VehicleImages(VehicleId);
```

### Query Optimization

**Use indexes:**
```csharp
// Fast - uses index
var students = GetStudentsByUnitId(unitId);

// Slower - full table scan
var students = GetAllStudents().Where(s => s.UnitId == unitId);
```

**Minimize roundtrips:**
```csharp
// ? Bad - Multiple queries
foreach (var student in students)
{
    var results = GetStudentResults(student.Id);
}

// ? Better - Single query with join
var allResults = GetAllTestResults()
    .Where(r => studentIds.Contains(r.StudentId));
```

---

## ?? Testing Database

### Using DB Browser for SQLite

1. Download: https://sqlitebrowser.org/
2. Open: `%APPDATA%\ROC_Trainer\rocv.db`
3. Browse tables, run queries, export data

### Sample Test Queries

**Count records:**
```sql
SELECT 'Students' as Table, COUNT(*) as Count FROM Students
UNION ALL
SELECT 'Vehicles', COUNT(*) FROM Vehicles
UNION ALL
SELECT 'TestResults', COUNT(*) FROM TestResults;
```

**Find students with no test results:**
```sql
SELECT s.Name, s.Rank
FROM Students s
LEFT JOIN TestResults tr ON s.Id = tr.StudentId
WHERE tr.Id IS NULL;
```

**Top performers:**
```sql
SELECT s.Name, AVG(tr.Score) as AvgScore
FROM Students s
JOIN TestResults tr ON s.Id = tr.StudentId
GROUP BY s.Name
ORDER BY AvgScore DESC
LIMIT 10;
```

---

## ?? Migration Notes

### Automatic Migration Process

1. **First Run Detection**
   - Checks if `rocv.db` exists
   - Checks if database has records

2. **Text File Detection**
   - Looks for `*.txt` files in data directory
   - Validates file format

3. **Import Order**
   ```
   1. Vehicles (referenced by Units)
   2. Units (referenced by Students)
   3. Students (referenced by TestResults)
   4. TestResults
   5. Admin
   ```

4. **Completion**
   - Database populated
   - Text files preserved as backup
   - Application uses database going forward

### Manual Migration Trigger

Delete `rocv.db` to trigger re-migration from text files:
```powershell
Remove-Item "$env:APPDATA\ROC_Trainer\rocv.db"
```

---

## ?? Troubleshooting

### Common Issues

**Issue:** "Database is locked"
```
Solution: Close all instances of application and SQLite browsers
```

**Issue:** "Unable to open database file"
```
Solution: Check file permissions on %APPDATA%\ROC_Trainer\
```

**Issue:** "Foreign key constraint failed"
```
Solution: Ensure related records exist before inserting
Example: UnitId must exist in Units table before adding Student
```

**Issue:** Migration didn't work
```
Solution: 
1. Verify text files exist
2. Check text file format
3. Look for errors in MessageBox
4. Delete rocv.db and restart
```

---

## ?? Deployment

### Required Files

**Application:**
- `ROC-V.exe`
- `Microsoft.Data.Sqlite.dll` (auto-included)
- `SQLitePCLRaw.*.dll` (auto-included)

**Data:**
- `rocv.db` (created automatically)

### Self-Contained Deployment

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

This includes:
- All required DLLs
- SQLite native libraries
- No dependencies needed

---

## ?? Debugging Tips

### Enable SQLite Logging

Add to `DatabaseManager` constructor:
```csharp
SqliteConnection.ClearAllPools();
GC.Collect();
GC.WaitForPendingFinalizers();
```

### Check Connection State

```csharp
using (var connection = new SqliteConnection(_connectionString))
{
    connection.Open();
    Console.WriteLine($"SQLite Version: {connection.ServerVersion}");
    Console.WriteLine($"Database: {connection.DataSource}");
}
```

### Verify Schema

```sql
SELECT name, sql 
FROM sqlite_master 
WHERE type='table'
ORDER BY name;
```

---

## ?? References

### Official Documentation
- **SQLite:** https://www.sqlite.org/docs.html
- **Microsoft.Data.Sqlite:** https://docs.microsoft.com/en-us/dotnet/standard/data/sqlite/

### Helpful Tools
- **DB Browser for SQLite:** https://sqlitebrowser.org/
- **SQLite Studio:** https://sqlitestudio.pl/
- **LINQPad:** https://www.linqpad.net/ (for query testing)

---

## ? Checklist

### Implementation Complete
- [x] SQLite NuGet package added
- [x] DatabaseManager class created
- [x] DataManager updated to use SQLite
- [x] Migration logic implemented
- [x] All CRUD operations working
- [x] Indexes created for performance
- [x] Foreign keys enforced
- [x] Transactions implemented
- [x] SQL injection prevention
- [x] Build successful
- [x] Documentation complete

---

**Your application now has enterprise-grade data storage! ??**
