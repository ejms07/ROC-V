# ?? EXACT CODE TO ADD TO AdminMenuForm.cs

## ?? Location: After `btnManageStudents_Click` method

Add this code between `btnManageStudents_Click` and `btnChangePassword_Click`:

```csharp
        private void btnManageUnits_Click(object sender, EventArgs e)
        {
            using (var unitsForm = new UnitManagementForm())
            {
                unitsForm.ShowDialog();
            }
        }
```

---

## ?? Your Complete AdminMenuForm.cs Should Look Like This:

```csharp
using System;
using System.Windows.Forms;
using ROC.Data;
using ROC.Helpers;

namespace ROC.Forms
{
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void btnManageVehicles_Click(object sender, EventArgs e)
        {
            using (var vehicleManagementForm = new VehicleManagementForm())
            {
                vehicleManagementForm.ShowDialog();
            }
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            using (var reportsForm = new AdminReportsForm())
            {
                reportsForm.ShowDialog();
            }
        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {
            using (var studentsForm = new StudentManagementForm())
            {
                studentsForm.ShowDialog();
            }
        }

        private void btnManageUnits_Click(object sender, EventArgs e)    // ? ADD THIS METHOD
        {
            using (var unitsForm = new UnitManagementForm())
            {
                unitsForm.ShowDialog();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (var changePasswordForm = new ChangePasswordForm())
            {
                changePasswordForm.ShowDialog();
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
```

---

## ? Steps:

1. **In Visual Studio**, click on the `Forms\AdminMenuForm.cs` tab
2. **Scroll down** to find the `btnManageStudents_Click` method
3. **After the closing brace `}` of that method**, press Enter to create a new line
4. **Paste** or type this code:

```csharp
        private void btnManageUnits_Click(object sender, EventArgs e)
        {
            using (var unitsForm = new UnitManagementForm())
            {
                unitsForm.ShowDialog();
            }
        }
```

5. **Save** the file (Ctrl+S)
6. **Build** the solution (Ctrl+Shift+B)

---

## ? After Building:

The Admin Menu will now have a working "Manage Units" button that:
- Opens the Unit Management form
- Allows adding/editing/deleting Units
- Lets you assign vehicles to each Unit
- Shows student assignments per Unit

---

## ?? Quick Test:

1. Run the application
2. Login as Admin (admin/admin123)
3. Click **"Manage Units"** button
4. The Unit Management window should open
5. Try adding a test unit!

---

**That's the only code change needed!** Everything else is already implemented and working. ??
