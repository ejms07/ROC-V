using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class TestForm : Form
    {
        private Student _student;
        private TestType _testType;
        private List<TestQuestion> _testQuestions;
        private int _currentQuestionIndex;
        private int _correctAnswers;
        private DateTime _startTime;
        private Random _random;

        public TestForm(Student student, TestType testType)
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _student = student;
            _testType = testType;
            _random = new Random();
        }

        private void TestForm_Load(object sender, EventArgs e)
        {
            lblTestTitle.Text = _testType.ToString() + " - ROC-V";
            lblStudent.Text = $"Student: {_student.Name} ({_student.Rank})";

            // Show/hide vehicle info labels based on test type
            lblVehicleName.Visible = (_testType == TestType.Training);
            lblVehicleDescription.Visible = (_testType == TestType.Training);

            if (!PrepareTest())
            {
                int minQuestions = (_testType == TestType.Training) ? 40 : 20;
                MessageBox.Show(
                    $"Insufficient vehicle images available for testing.\n\n" +
                    $"At least {minQuestions} vehicle images must be uploaded before this test can be taken.\n\n" +
                    "Please contact your administrator to upload vehicle images.",
                    "Cannot Start Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            _startTime = DateTime.Now;
            timer1.Start();
            ShowQuestion();
        }

        private bool PrepareTest()
        {
            var vehiclesWithImages = DataManager.Instance.GetVehiclesWithImages();

            // Build a list of all available questions (vehicle + sight type combinations)
            var allQuestions = new List<TestQuestion>();

            foreach (var vehicle in vehiclesWithImages)
            {
                var availableSightTypes = vehicle.GetAvailableSightTypes();
                foreach (var sightType in availableSightTypes)
                {
                    allQuestions.Add(new TestQuestion(vehicle, sightType));
                }
            }

            // Training Exercise requires 40 questions, Pre/Post tests require 20
            int requiredQuestions = (_testType == TestType.Training) ? 40 : 20;

            if (allQuestions.Count < requiredQuestions)
            {
                return false;
            }

            // Randomly select questions from all available questions
            _testQuestions = allQuestions.OrderBy(x => _random.Next()).Take(requiredQuestions).ToList();
            _currentQuestionIndex = 0;
            _correctAnswers = 0;
            return true;
        }

        private void ShowQuestion()
        {
            if (_currentQuestionIndex >= _testQuestions.Count)
            {
                FinishTest();
                return;
            }

            lblProgress.Text = $"Question {_currentQuestionIndex + 1}/{_testQuestions.Count}";

            var question = _testQuestions[_currentQuestionIndex];
            var vehicle = question.Vehicle;
            var sightType = question.SightType;

            // Show vehicle name and description for Training Exercise only
            if (_testType == TestType.Training)
            {
                lblVehicleName.Text = $"Vehicle: {vehicle.Name}";
                lblVehicleDescription.Text = vehicle.Description;
                lblVehicleName.Visible = true;
                lblVehicleDescription.Visible = true;
            }
            else
            {
                lblVehicleName.Visible = false;
                lblVehicleDescription.Visible = false;
            }

            lblSightType.Text = $"Sight: {sightType} View";

            LoadVehicleImage(vehicle, sightType);
        }

        private void LoadVehicleImage(Vehicle vehicle, SightType sightType)
        {
            picVehicle.Image = null;

            try
            {
                if (vehicle.ImagePaths.ContainsKey(sightType) &&
                    !string.IsNullOrEmpty(vehicle.ImagePaths[sightType]) &&
                    System.IO.File.Exists(vehicle.ImagePaths[sightType]))
                {
                    picVehicle.Image = Image.FromFile(vehicle.ImagePaths[sightType]);
                }
                else
                {
                    using (Graphics g = Graphics.FromImage(new Bitmap(750, 400)))
                    {
                        Bitmap bmp = new Bitmap(750, 400);
                        using (Graphics graphics = Graphics.FromImage(bmp))
                        {
                            graphics.Clear(Color.DarkGray);

                            string displayText = $"{vehicle.Name}\n\n({sightType} View)\n\n[Image placeholder]";
                            Font font = new Font("Arial", 20, FontStyle.Bold);
                            SizeF textSize = graphics.MeasureString(displayText, font);

                            PointF point = new PointF((750 - textSize.Width) / 2, (400 - textSize.Height) / 2);
                            graphics.DrawString(displayText, font, Brushes.White, point);
                        }
                        picVehicle.Image = bmp;
                    }
                }
            }
            catch
            {
                picVehicle.BackColor = Color.DarkGray;
            }
        }

        private void btnFriendly_Click(object sender, EventArgs e)
        {
            CheckAnswer(VehicleType.Friendly);
        }

        private void btnEnemy_Click(object sender, EventArgs e)
        {
            CheckAnswer(VehicleType.Enemy);
        }

        private void CheckAnswer(VehicleType answer)
        {
            var question = _testQuestions[_currentQuestionIndex];

            if (question.Vehicle.Type == answer)
            {
                _correctAnswers++;
            }

            _currentQuestionIndex++;
            ShowQuestion();
        }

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

            // Mark completion flags based on test type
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

            // Add progression message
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed = DateTime.Now - _startTime;
            lblTimer.Text = $"Time: {elapsed:hh\\:mm\\:ss}";
        }

        private void TestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
            {
                var confirmResult = MessageBox.Show("Are you sure you want to exit? Your progress will not be saved.",
                                                    "Confirm Exit",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
