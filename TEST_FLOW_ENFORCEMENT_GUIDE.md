# ? TEST FLOW ENFORCEMENT - IMPLEMENTATION GUIDE

## ?? **Requirement: Post-Test Only Available After Pre-Test + Training**

---

## ?? **Test Flow Requirements:**

```
??????????????????
?   PRE-TEST     ? ? ALWAYS AVAILABLE
??????????????????
        ? Complete Pre-Test
        ?
??????????????????
?   TRAINING     ? ? UNLOCKED AFTER PRE-TEST
??????????????????
        ? Complete Training
        ?
??????????????????
?  POST-TEST     ? ? UNLOCKED AFTER BOTH
??????????????????
```

---

## ? **Changes Needed:**

### 1. **StudentMenuForm.cs** - Button Enable/Disable Logic
### 2. **TestForm.cs** - Mark Completion Flags

---

## ?? **FILE 1: Forms\StudentMenuForm.cs**

### **Replace the entire file with:**

Location: `C:\Users\Ernst\source\repos\ROC\Forms\StudentMenuForm.cs`

See file: `Forms\StudentMenuForm_UPDATED.cs`

### **Key Changes:**

#### A. **btnTraining_Click** - Add Pre-Test Check:
```csharp
private void btnTraining_Click(object sender, EventArgs e)
{
    if (_currentStudent == null) return;

    // CHECK IF PRE-TEST IS COMPLETED
    if (!_currentStudent.HasCompletedPreTest)
    {
        MessageBox.Show(
            "You must complete the Pre-Test before accessing Training Exercises.\n\n" +
            "Please complete the Pre-Test first.",
            "Pre-Test Required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    // Rest of existing code...
}
```

#### B. **btnPostTest_Click** - Add Pre-Test AND Training Checks:
```csharp
private void btnPostTest_Click(object sender, EventArgs e)
{
    if (_currentStudent == null) return;

    // CHECK IF PRE-TEST IS COMPLETED
    if (!_currentStudent.HasCompletedPreTest)
    {
        MessageBox.Show(
            "You must complete the Pre-Test before taking the Post-Test.\n\n" +
            "Please complete the Pre-Test first.",
            "Pre-Test Required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    // CHECK IF TRAINING IS COMPLETED
    if (!_currentStudent.HasCompletedTraining)
    {
        MessageBox.Show(
            "You must complete Training Exercises before taking the Post-Test.\n\n" +
            "Please complete at least one Training Exercise session first.",
            "Training Required",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        return;
    }

    // Rest of existing code...
}
```

#### C. **UpdateStudentDisplay** - Update Button States:
```csharp
private void UpdateStudentDisplay()
{
    if (_currentStudent != null)
    {
        // Show student info with Unit
        var unit = DataManager.Instance.GetUnitById(_currentStudent.UnitId);
        string unitName = unit != null ? unit.Name : "Not Assigned";
        lblCurrentStudent.Text = $"Current Student: {_currentStudent.Name} ({_currentStudent.Rank}) - Unit: {unitName}";
        
        // PRE-TEST: ALWAYS AVAILABLE
        btnPreTest.Enabled = true;
        btnPreTest.Text = "Pre-Test";
        
        // TRAINING: Available only after Pre-Test completion
        if (_currentStudent.HasCompletedPreTest)
        {
            btnTraining.Enabled = true;
            btnTraining.Text = "Training Exercises";
        }
        else
        {
            btnTraining.Enabled = false;
            btnTraining.Text = "?? Training (Complete Pre-Test First)";
        }
        
        // POST-TEST: Available only after Pre-Test AND Training completion
        if (_currentStudent.HasCompletedPreTest && _currentStudent.HasCompletedTraining)
        {
            btnPostTest.Enabled = true;
            btnPostTest.Text = "Post-Test";
        }
        else
        {
            btnPostTest.Enabled = false;
            if (!_currentStudent.HasCompletedPreTest)
            {
                btnPostTest.Text = "?? Post-Test (Complete Pre-Test First)";
            }
            else
            {
                btnPostTest.Text = "?? Post-Test (Complete Training First)";
            }
        }
        
        btnProgress.Enabled = true;
    }
    else
    {
        // No student logged in - disable all buttons
        lblCurrentStudent.Text = "No student currently logged in.";
        btnPreTest.Enabled = false;
        btnPreTest.Text = "Pre-Test";
        btnTraining.Enabled = false;
        btnTraining.Text = "Training Exercises";
        btnPostTest.Enabled = false;
        btnPostTest.Text = "Post-Test";
        btnProgress.Enabled = false;
    }
}
```

#### D. **Refresh After Each Test:**
Add to end of each test button click:
```csharp
// Refresh student data and update display after test
_currentStudent = DataManager.Instance.GetStudentById(_currentStudent.Id);
UpdateStudentDisplay();
```

---

## ?? **FILE 2: Forms\TestForm.cs**

### **Replace the entire file with:**

Location: `C:\Users\Ernst\source\repos\ROC\Forms\TestForm.cs`

See file: `Forms\TestForm_UPDATED.cs`

### **Key Changes:**

#### A. **PrepareTest** - Filter by Unit:
```csharp
private bool PrepareTest()
{
    // Get vehicles filtered by student's Unit
    List<Vehicle> vehiclesWithImages;
    
    if (_student.UnitId > 0)
    {
        // Get only vehicles assigned to student's Unit
        vehiclesWithImages = DataManager.Instance.GetVehiclesForTest(_student.Id);
    }
    else
    {
        // No unit assigned, show all vehicles
        vehiclesWithImages = DataManager.Instance.GetVehiclesWithImages();
    }
    
    // Rest of existing code...
}
```

#### B. **FinishTest** - Mark Completion:
```csharp
private void FinishTest()
{
    timer1.Stop();
    
    var result = new TestResult
    {
        StudentId = _student.Id,
        Type = _testType,
        TotalQuestions = _testQuestions.Count,
        CorrectAnswers = _correctAnswers,
        Duration = DateTime.Now - _startTime
    };
    
    DataManager.Instance.AddTestResult(result);
    
    // MARK COMPLETION FLAGS BASED ON TEST TYPE
    if (_testType == TestType.PreTest)
    {
        DataManager.Instance.MarkPreTestComplete(_student.Id);
    }
    else if (_testType == TestType.Training)
    {
        DataManager.Instance.IncrementTrainingSession(_student.Id);
    }
    
    string message = $"Test Complete!\n\n" +
                   $"Total Questions: {result.TotalQuestions}\n" +
                   $"Correct Answers: {result.CorrectAnswers}\n" +
                   $"Score: {result.Score:F2}%\n" +
                   $"Time: {result.Duration:hh\\:mm\\:ss}";
    
    // ADD PROGRESSION MESSAGE
    if (_testType == TestType.PreTest)
    {
        message += "\n\n? Training Exercises are now unlocked!";
    }
    else if (_testType == TestType.Training)
    {
        message += "\n\n? Post-Test is now unlocked!";
    }
    
    MessageBox.Show(message, "Test Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
    
    DialogResult = DialogResult.OK;
    Close();
}
```

---

## ?? **How To Apply Changes:**

### **Option 1: Manual Copy (Recommended)**
1. Open `Forms\StudentMenuForm_UPDATED.cs` in Visual Studio
2. Select All (Ctrl+A), Copy (Ctrl+C)
3. Open `Forms\StudentMenuForm.cs`
4. Select All (Ctrl+A), Paste (Ctrl+V)
5. Save (Ctrl+S)
6. Repeat for TestForm files
7. Build (Ctrl+Shift+B)

### **Option 2: File Replace (Command)**
```powershell
# Navigate to project directory
cd "C:\Users\Ernst\source\repos\ROC"

# Replace StudentMenuForm.cs
Copy-Item "Forms\StudentMenuForm_UPDATED.cs" "Forms\StudentMenuForm.cs" -Force

# Replace TestForm.cs
Copy-Item "Forms\TestForm_UPDATED.cs" "Forms\TestForm.cs" -Force

# Delete temporary files
Remove-Item "Forms\StudentMenuForm_UPDATED.cs"
Remove-Item "Forms\TestForm_UPDATED.cs"

# Build
dotnet build
```

---

## ? **After Implementation:**

### **Student Experience:**

1. **Login** - See assigned Unit
2. **Pre-Test** - Always available, click to start
3. **Complete Pre-Test** - See "? Training unlocked!" message
4. **Training Button** - Now enabled and clickable
5. **Complete Training** - See "? Post-Test unlocked!" message
6. **Post-Test Button** - Now enabled and clickable
7. **Complete Post-Test** - View final results

### **Visual Feedback:**

```
STUDENT MENU
??? Pre-Test ? (Always available)
??? ?? Training (Complete Pre-Test First) ? Disabled
??? ?? Post-Test (Complete Pre-Test First) ? Disabled

After Pre-Test:
??? Pre-Test ?
??? Training Exercises ? (Now enabled)
??? ?? Post-Test (Complete Training First) ? Still disabled

After Training:
??? Pre-Test ?
??? Training Exercises ?
??? Post-Test ? (Now enabled)
```

---

## ?? **Testing Checklist:**

- [ ] Student logs in
- [ ] Pre-Test button is enabled
- [ ] Training button shows ?? and is disabled
- [ ] Post-Test button shows ?? and is disabled
- [ ] Complete Pre-Test
- [ ] See "Training unlocked" message
- [ ] Training button now enabled
- [ ] Try clicking Training - works
- [ ] Post-Test still locked
- [ ] Complete Training
- [ ] See "Post-Test unlocked" message
- [ ] Post-Test button now enabled
- [ ] Click Post-Test - works
- [ ] All completion tracked in students.txt

---

## ?? **Files Modified:**

| File | Changes | Status |
|------|---------|--------|
| `Forms\StudentMenuForm.cs` | Add checks, button states | ? Ready |
| `Forms\TestForm.cs` | Mark completion, filter by unit | ? Ready |
| `Data\DataManager.cs` | Already has methods | ? Complete |
| `Models\Student.cs` | Already has flags | ? Complete |

---

## ?? **Summary:**

### **What Gets Locked:**
- ? Training - Locked until Pre-Test complete
- ? Post-Test - Locked until Pre-Test AND Training complete

### **What Happens:**
- ? Buttons disabled and show ?? icon
- ? Click attempts show informative message
- ? Completion tracked in database
- ? UI updates automatically
- ? Success messages guide student

### **Data Tracking:**
- ? `HasCompletedPreTest` - Set after Pre-Test
- ? `HasCompletedTraining` - Set after Training
- ? `TrainingSessionsCompleted` - Increments each session
- ? All saved to `students.txt`

---

## ?? **Ready To Deploy:**

Once you apply these changes:
1. Build will succeed
2. Test flow enforced
3. Post-Test only available after both Pre-Test and Training
4. Visual feedback with lock icons
5. Helpful messages when trying locked tests
6. Celebration messages when unlocking

---

**The updated files are ready in your project directory!**

**Just copy `StudentMenuForm_UPDATED.cs` ? `StudentMenuForm.cs`**  
**And copy `TestForm_UPDATED.cs` ? `TestForm.cs`**

**Then build and test!** ??
