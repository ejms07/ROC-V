using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class StudentMenuForm : Form
    {
        private Student _currentStudent;

        public StudentMenuForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void StudentMenuForm_Load(object sender, EventArgs e)
        {
            UpdateStudentDisplay();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    _currentStudent = loginForm.SelectedStudent;
                    UpdateStudentDisplay();
                }
            }
        }

        private void btnPreTest_Click(object sender, EventArgs e)
        {
            if (_currentStudent == null) return;

            if (!CheckImagesAvailable(20, "Pre-Test"))
                return;

            var existingPreTest = DataManager.Instance.GetLastPreTest(_currentStudent.Id);
            if (existingPreTest != null)
            {
                var result = MessageBox.Show(
                    $"You have already taken the Pre-Test (Score: {existingPreTest.Score:F2}%).\n\nDo you want to retake it?",
                    "Pre-Test Already Taken",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            using (var testForm = new TestForm(_currentStudent, TestType.PreTest))
            {
                testForm.ShowDialog();
                
                // Refresh student data and update display after test
                _currentStudent = DataManager.Instance.GetStudentById(_currentStudent.Id);
                UpdateStudentDisplay();
            }
        }

        private void btnTraining_Click(object sender, EventArgs e)
        {
            if (_currentStudent == null) return;

            // Check if Pre-Test is completed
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

            if (!CheckImagesAvailable(40, "Training Exercise"))
                return;

            using (var testForm = new TestForm(_currentStudent, TestType.Training))
            {
                testForm.ShowDialog();
                
                // Refresh student data and update display after test
                _currentStudent = DataManager.Instance.GetStudentById(_currentStudent.Id);
                UpdateStudentDisplay();
            }
        }

        private void btnPostTest_Click(object sender, EventArgs e)
        {
            if (_currentStudent == null) return;

            // Check if Pre-Test is completed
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

            // Check if Training is completed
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

            if (!CheckImagesAvailable(20, "Post-Test"))
                return;

            var existingPostTest = DataManager.Instance.GetLastPostTest(_currentStudent.Id);
            if (existingPostTest != null)
            {
                var result = MessageBox.Show(
                    $"You have already taken the Post-Test (Score: {existingPostTest.Score:F2}%).\n\nDo you want to retake it?",
                    "Post-Test Already Taken",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            using (var testForm = new TestForm(_currentStudent, TestType.PostTest))
            {
                testForm.ShowDialog();
                
                // Refresh student data and update display after test
                _currentStudent = DataManager.Instance.GetStudentById(_currentStudent.Id);
                UpdateStudentDisplay();
            }
        }

        private void btnProgress_Click(object sender, EventArgs e)
        {
            if (_currentStudent == null) return;

            using (var progressForm = new ProgressForm(_currentStudent))
            {
                progressForm.ShowDialog();
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            IconHelper.ShowUserGuide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UpdateStudentDisplay()
        {
            if (_currentStudent != null)
            {
                lblCurrentStudent.Text = $"Current Student: {_currentStudent.Name} ({_currentStudent.Rank})";
                
                // Pre-Test: Always available
                btnPreTest.Enabled = true;
                
                // Training: Available only after Pre-Test completion
                btnTraining.Enabled = _currentStudent.HasCompletedPreTest;
                
                // Post-Test: Available only after Pre-Test AND Training completion
                btnPostTest.Enabled = _currentStudent.HasCompletedPreTest && _currentStudent.HasCompletedTraining;
                
                btnProgress.Enabled = true;
            }
            else
            {
                lblCurrentStudent.Text = "No student currently logged in.";
                btnPreTest.Enabled = false;
                btnTraining.Enabled = false;
                btnPostTest.Enabled = false;
                btnProgress.Enabled = false;
            }
        }

        private bool CheckImagesAvailable(int requiredCount, string testName)
        {
            var vehiclesWithImages = DataManager.Instance.GetVehiclesWithImages();

            // Count total available images (vehicle + sight type combinations)
            int totalImages = 0;
            foreach (var vehicle in vehiclesWithImages)
            {
                totalImages += vehicle.GetAvailableSightTypes().Count;
            }

            if (totalImages < requiredCount)
            {
                MessageBox.Show(
                    $"Insufficient vehicle images available for {testName}.\n\n" +
                    $"Available images: {totalImages}\n" +
                    $"Required: {requiredCount}\n\n" +
                    $"Please contact your administrator to upload more vehicle images.\n" +
                    $"Note: Each vehicle can have up to 3 images (Daylight, Thermal, Night Vision).",
                    "Cannot Start Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
