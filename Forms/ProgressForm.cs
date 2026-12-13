using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class ProgressForm : Form
    {
        private Student _student;

        public ProgressForm(Student student)
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _student = student;
        }

        private void ProgressForm_Load(object sender, EventArgs e)
        {
            var unit = DataManager.Instance.GetUnitById(_student.UnitId);
            string unitName = unit != null ? unit.Name : "Not Assigned";
            lblStudent.Text = $"Student: {_student.Name} ({_student.Rank}) - Unit: {unitName}";
            LoadResults();
        }

        private void LoadResults()
        {
            var results = DataManager.Instance.GetStudentResults(_student.Id);

            dgvResults.DataSource = results.Select(r => new
            {
                Date = r.Date.ToString("yyyy-MM-dd HH:mm"),
                Type = r.Type.ToString(),
                Questions = r.TotalQuestions,
                Correct = r.CorrectAnswers,
                Score = r.Score.ToString("F2") + "%",
                Duration = r.Duration.ToString(@"hh\:mm\:ss")
            }).ToList();

            if (results.Count > 0)
            {
                var preTest = results.FirstOrDefault(r => r.Type == TestType.PreTest);
                var postTest = results.FirstOrDefault(r => r.Type == TestType.PostTest);

                string summary = $"Total Tests: {results.Count}";

                if (preTest != null)
                {
                    summary += $" | Pre-Test Score: {preTest.Score:F2}%";
                }

                if (postTest != null)
                {
                    summary += $" | Post-Test Score: {postTest.Score:F2}%";

                    if (preTest != null)
                    {
                        double improvement = postTest.Score - preTest.Score;
                        summary += $" | Improvement: {improvement:+0.00;-0.00}%";
                    }
                }

                lblSummary.Text = summary;
            }
            else
            {
                lblSummary.Text = "No test results yet.";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
