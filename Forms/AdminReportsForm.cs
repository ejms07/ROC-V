using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class AdminReportsForm : Form
    {
        public AdminReportsForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void AdminReportsForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
            LoadDetailedResults();
        }

        private void LoadStatistics()
        {
            var totalAttendees = DataManager.Instance.GetTotalAttendees();
            var allResults = DataManager.Instance.GetAllTestResults();

            var preTests = allResults.Where(r => r.Type == TestType.PreTest).ToList();
            var postTests = allResults.Where(r => r.Type == TestType.PostTest).ToList();
            var training = allResults.Where(r => r.Type == TestType.Training).ToList();

            string stats = $"Total Students Enrolled: {totalAttendees}\n";
            stats += $"Total Tests Completed: {allResults.Count}\n\n";

            stats += $"Pre-Tests Completed: {preTests.Count}\n";
            if (preTests.Any())
            {
                stats += $"  Average Score: {preTests.Average(r => r.Score):F2}%\n";
                stats += $"  Highest Score: {preTests.Max(r => r.Score):F2}%\n";
                stats += $"  Lowest Score: {preTests.Min(r => r.Score):F2}%\n";
            }

            stats += $"\nPost-Tests Completed: {postTests.Count}\n";
            if (postTests.Any())
            {
                stats += $"  Average Score: {postTests.Average(r => r.Score):F2}%\n";
                stats += $"  Highest Score: {postTests.Max(r => r.Score):F2}%\n";
                stats += $"  Lowest Score: {postTests.Min(r => r.Score):F2}%\n";
            }

            stats += $"\nTraining Sessions: {training.Count}\n";
            if (training.Any())
            {
                stats += $"  Average Score: {training.Average(r => r.Score):F2}%\n";
            }

            if (preTests.Any() && postTests.Any())
            {
                double avgImprovement = postTests.Average(r => r.Score) - preTests.Average(r => r.Score);
                stats += $"\n\nAverage Improvement: {avgImprovement:+0.00;-0.00}%\n";
            }

            txtStatistics.Text = stats;
        }

        private void LoadDetailedResults()
        {
            var allResults = DataManager.Instance.GetAllTestResults();
            var allStudents = DataManager.Instance.GetAllStudents();

            var detailedResults = allResults.Select(r =>
            {
                var student = allStudents.FirstOrDefault(s => s.Id == r.StudentId);
                var unit = student != null ? DataManager.Instance.GetUnitById(student.UnitId) : null;
                return new
                {
                    Student = student != null ? student.Name : "Unknown",
                    Rank = student != null ? student.Rank : "",
                    Unit = unit != null ? unit.Name : "Not Assigned",
                    TestType = r.Type.ToString(),
                    Date = r.Date.ToString("yyyy-MM-dd HH:mm"),
                    Score = r.Score.ToString("F2") + "%",
                    Questions = r.TotalQuestions,
                    Correct = r.CorrectAnswers,
                    Duration = r.Duration.ToString(@"hh\:mm\:ss")
                };
            }).OrderByDescending(r => r.Date).ToList();

            dgvResults.DataSource = detailedResults;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv";
                sfd.Title = "Export Report";
                sfd.FileName = $"ROC_Report_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string content = "ROC-V TRAINER REPORT\n";
                        content += $"Generated: {DateTime.Now}\n\n";
                        content += "=== STATISTICS ===\n";
                        content += txtStatistics.Text;
                        content += "\n\n=== DETAILED RESULTS ===\n";

                        if (sfd.FileName.EndsWith(".csv"))
                        {
                            content += ExportToCSV();
                        }
                        else
                        {
                            content += ExportToText();
                        }

                        System.IO.File.WriteAllText(sfd.FileName, content);
                        MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string ExportToCSV()
        {
            string csv = "Student,Rank,Unit,Test Type,Date,Score,Questions,Correct,Duration\n";

            var allResults = DataManager.Instance.GetAllTestResults();
            var allStudents = DataManager.Instance.GetAllStudents();

            foreach (var result in allResults.OrderByDescending(r => r.Date))
            {
                var student = allStudents.FirstOrDefault(s => s.Id == result.StudentId);
                var unit = student != null ? DataManager.Instance.GetUnitById(student.UnitId) : null;
                string unitName = unit != null ? unit.Name : "Not Assigned";
                csv += $"\"{student?.Name}\",\"{student?.Rank}\",\"{unitName}\",\"{result.Type}\",\"{result.Date:yyyy-MM-dd HH:mm}\",\"{result.Score:F2}%\",{result.TotalQuestions},{result.CorrectAnswers},\"{result.Duration:hh\\:mm\\:ss}\"\n";
            }

            return csv;
        }

        private string ExportToText()
        {
            string text = "";
            var allResults = DataManager.Instance.GetAllTestResults();
            var allStudents = DataManager.Instance.GetAllStudents();

            foreach (var result in allResults.OrderByDescending(r => r.Date))
            {
                var student = allStudents.FirstOrDefault(s => s.Id == result.StudentId);
                var unit = student != null ? DataManager.Instance.GetUnitById(student.UnitId) : null;
                string unitName = unit != null ? unit.Name : "Not Assigned";
                text += $"Student: {student?.Name} ({student?.Rank}) - Unit: {unitName}\n";
                text += $"Test: {result.Type} | Date: {result.Date:yyyy-MM-dd HH:mm}\n";
                text += $"Score: {result.Score:F2}% ({result.CorrectAnswers}/{result.TotalQuestions}) | Duration: {result.Duration:hh\\:mm\\:ss}\n";
                text += "---\n";
            }

            return text;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStatistics();
            LoadDetailedResults();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
