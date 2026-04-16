using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MaglinteMidtermAssign_1
{
    public partial class Form1 : Form
    {
        // Store input TextBoxes in dictionaries to make computing generic
        private Dictionary<string, TextBox[]> scoreInputs = new Dictionary<string, TextBox[]>();
        private Dictionary<string, TextBox[]> totalInputs = new Dictionary<string, TextBox[]>();

        // Output boxes for group averages and totals
        private Dictionary<string, TextBox> groupAverageOutputs = new Dictionary<string, TextBox>();

        // Overall outputs
        private TextBox txtPrelimTotal;
        private TextBox txtMidtermTotal;
        private TextBox txtFinalsTotal;
        private TextBox txtFinalGrade;

        private Button btnCompute;
        private Button btnClear;
        private Button btnExit;

        // Main scrollable container
        private Panel mainContainer;

        public Form1()
        {
            InitializeComponent();
            BuildForm();
        }

        private void BuildForm()
        {
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.AutoScroll = true;

            var mainX = 12;
            var mainY = 12;
            var sectionSpacing = 10;

            // Title
            var lblTitle = new Label()
            {
                Text = "Grading Calculator - Prelim / Midterm / Finals",
                Location = new Point(mainX, mainY),
                AutoSize = true,
                Font = new Font(this.Font.FontFamily, 12, FontStyle.Bold)
            };
            this.Controls.Add(lblTitle);
            mainY += 30;

            // Create three panels: Prelim, Midterm, Finals
            mainY = CreateTermSection("Prelim", mainX, mainY + 6);
            mainY += sectionSpacing;
            mainY = CreateTermSection("Midterm", mainX, mainY + 6);
            mainY += sectionSpacing;
            mainY = CreateFinalsSection("Finals", mainX, mainY + 6);

            // Overall totals area
            var pnlOverall = new Panel()
            {
                Location = new Point(mainX, mainY + 10),
                Size = new Size(940, 90),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlOverall);

            var lblPrelim = new Label() { Text = "Prelim Total:", Location = new Point(10, 12), AutoSize = true };
            txtPrelimTotal = new TextBox() { Location = new Point(120, 8), Width = 100, ReadOnly = true };
            var lblMid = new Label() { Text = "Midterm Total:", Location = new Point(240, 12), AutoSize = true };
            txtMidtermTotal = new TextBox() { Location = new Point(360, 8), Width = 100, ReadOnly = true };
            var lblFinals = new Label() { Text = "Finals Total:", Location = new Point(480, 12), AutoSize = true };
            txtFinalsTotal = new TextBox() { Location = new Point(580, 8), Width = 100, ReadOnly = true };
            var lblFinalGrade = new Label() { Text = "Final Grade:", Location = new Point(10, 42), AutoSize = true };
            txtFinalGrade = new TextBox() { Location = new Point(120, 38), Width = 100, ReadOnly = true };

            pnlOverall.Controls.AddRange(new Control[] { lblPrelim, txtPrelimTotal, lblMid, txtMidtermTotal, lblFinals, txtFinalsTotal, lblFinalGrade, txtFinalGrade });

            // Buttons
            btnCompute = new Button() { Text = "Compute", Location = new Point(760, mainY + 20), Size = new Size(80, 30) };
            btnClear = new Button() { Text = "Clear", Location = new Point(850, mainY + 20), Size = new Size(60, 30) };
            btnExit = new Button() { Text = "Exit", Location = new Point(920, mainY + 20), Size = new Size(60, 30) };

            btnCompute.Click += BtnCompute_Click;
            btnClear.Click += BtnClear_Click;
            btnExit.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { btnCompute, btnClear, btnExit });
        }

        private int CreateTermSection(string termName, int startX, int startY)
        {
            var panel = new Panel()
            {
                Location = new Point(startX, startY),
                Size = new Size(940, 260),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(panel);

            var lblTerm = new Label() { Text = $"{termName.ToUpper()}", Location = new Point(6, 6), AutoSize = true, Font = new Font(this.Font, FontStyle.Bold) };
            panel.Controls.Add(lblTerm);

            int x = 6, y = 30;
            int gapY = 90;

            // Group definitions for Prelim and Midterm (same) and Finals (special)
            if (termName != "Finals")
            {
                // Class Performance (10%) - 6 items
                CreateAssessmentGroup(panel, $"{termName}_ClassPerformance", "Class Performance (10%)", new string[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" }, x, y);
                // Lab Exercise (10%) - 4 items
                CreateAssessmentGroup(panel, $"{termName}_LabExercise", "Laboratory Exercise (10%)", new string[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" }, x + 310, y);
                // Quizzes (20%) - 3 items
                CreateAssessmentGroup(panel, $"{termName}_Quizzes", "Quizzes (20%)", new string[] { "Quiz 1", "Quiz 2", "Quiz 3" }, x + 620, y);
                y += gapY;
                // Lab Exam (20%) - 2 items
                CreateAssessmentGroup(panel, $"{termName}_LabExam", "Lab Exam (20%)", new string[] { "Lab Exam 1", "Lab Exam 2" }, x, y);
                // Written Exam (40%) - 1 item
                CreateAssessmentGroup(panel, $"{termName}_WrittenExam", "Written Exam (40%)", new string[] { "Written Exam" }, x + 310, y);
            }
            else
            {
                // Finals structure:
                CreateAssessmentGroup(panel, $"{termName}_ClassPerformance", "Class Performance (5%)", new string[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" }, x, y);
                CreateAssessmentGroup(panel, $"{termName}_LabExercise", "Laboratory Exercise (10%)", new string[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" }, x + 310, y);
                CreateAssessmentGroup(panel, $"{termName}_Quizzes", "Quizzes (20%)", new string[] { "Quiz 1", "Quiz 2", "Quiz 3" }, x + 620, y);
                y += gapY;
                // Final Project (25%) with Presentation and Manuscript
                CreateAssessmentGroup(panel, $"{termName}_FinalProject", "Final Project (25%)", new string[] { "Presentation", "Manuscript" }, x, y);
                // Written Exam (40%) Final Exam
                CreateAssessmentGroup(panel, $"{termName}_WrittenExam", "Written Exam (40%)", new string[] { "Final Exam" }, x + 310, y);
            }

            return startY + panel.Height + 6;
        }

        private int CreateFinalsSection(string termName, int startX, int startY)
        {
            // Reuse CreateTermSection behavior for Finals
            return CreateTermSection(termName, startX, startY);
        }

        private void CreateAssessmentGroup(Control parent, string keyPrefix, string groupTitle, string[] assessments, int x, int y)
        {
            var gb = new GroupBox()
            {
                Text = groupTitle,
                Location = new Point(x, y),
                Size = new Size(300, 80 + assessments.Length * 26)
            };
            parent.Controls.Add(gb);

            var lblScore = new Label() { Text = "Score", Location = new Point(160, 14), AutoSize = true };
            var lblTotal = new Label() { Text = "Total", Location = new Point(220, 14), AutoSize = true };
            gb.Controls.Add(lblScore);
            gb.Controls.Add(lblTotal);

            var scores = new List<TextBox>();
            var totals = new List<TextBox>();

            for (int i = 0; i < assessments.Length; i++)
            {
                var lbl = new Label() { Text = assessments[i], Location = new Point(10, 36 + i * 24), AutoSize = true };
                var txtScore = new TextBox() { Location = new Point(150, 32 + i * 24), Width = 50, Name = $"{keyPrefix}_score_{i}" };
                var txtTotal = new TextBox() { Location = new Point(210, 32 + i * 24), Width = 60, Name = $"{keyPrefix}_total_{i}" };

                gb.Controls.AddRange(new Control[] { lbl, txtScore, txtTotal });

                scores.Add(txtScore);
                totals.Add(txtTotal);
            }

            // Group average result textbox
            var lblAvg = new Label() { Text = "Average:", Location = new Point(10, gb.Height - 30), AutoSize = true };
            var txtAvg = new TextBox() { Location = new Point(70, gb.Height - 34), Width = 80, ReadOnly = true };

            gb.Controls.AddRange(new Control[] { lblAvg, txtAvg });

            scoreInputs[keyPrefix] = scores.ToArray();
            totalInputs[keyPrefix] = totals.ToArray();
            groupAverageOutputs[keyPrefix] = txtAvg;
        }

        private void BtnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                // Compute Prelim, Midterm and Finals using keys
                double prelim = ComputeTermTotal("Prelim", new TermWeightings
                {
                    ClassPerformance = 0.10,
                    LabExercise = 0.10,
                    Quizzes = 0.20,
                    LabExam = 0.20,
                    WrittenExam = 0.40
                });

                double midterm = ComputeTermTotal("Midterm", new TermWeightings
                {
                    ClassPerformance = 0.10,
                    LabExercise = 0.10,
                    Quizzes = 0.20,
                    LabExam = 0.20,
                    WrittenExam = 0.40
                });

                double finals = ComputeTermTotal("Finals", new TermWeightings
                {
                    ClassPerformance = 0.05,
                    LabExercise = 0.10,
                    Quizzes = 0.20,
                    FinalProject = 0.25,
                    WrittenExam = 0.40
                });

                // Display overall totals
                txtPrelimTotal.Text = prelim.ToString("F2");
                txtMidtermTotal.Text = midterm.ToString("F2");
                txtFinalsTotal.Text = finals.ToString("F2");

                // Final grade is average of the three (0.33 each)
                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalGrade.Text = finalGrade.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for scores and totals.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total value cannot be zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double ComputeTermTotal(string term, TermWeightings weights)
        {
            // Helper to get group keys based on term
            string prefix = term;

            // For Prelim/Midterm the groups are: prefix_ClassPerformance, _LabExercise, _Quizzes, _LabExam, _WrittenExam
            // For Finals: prefix_ClassPerformance, _LabExercise, _Quizzes, _FinalProject, _WrittenExam

            double classPerf = 0, labEx = 0, quizzes = 0, labExam = 0, written = 0, finalProject = 0;

            // Class Performance
            string key = $"{prefix}_ClassPerformance";
            classPerf = ComputeGroupAverage(key); // average percentage (not weighted yet)

            // Lab Exercise
            key = $"{prefix}_LabExercise";
            labEx = ComputeGroupAverage(key);

            // Quizzes
            key = $"{prefix}_Quizzes";
            quizzes = ComputeGroupAverage(key);

            // Lab Exam (may be missing for Finals)
            key = $"{prefix}_LabExam";
            if (groupAverageOutputs.ContainsKey(key))
                labExam = ComputeGroupAverage(key);

            // Written Exam
            key = $"{prefix}_WrittenExam";
            written = ComputeGroupAverage(key);

            // Final Project (Finals only)
            key = $"{prefix}_FinalProject";
            if (groupAverageOutputs.ContainsKey(key))
                finalProject = ComputeGroupAverage(key);

            // Apply weightings (if a weighting does not exist in weights, treat as 0)
            double total = 0.0;
            total += classPerf * (weights.ClassPerformance ?? 0.0);
            total += labEx * (weights.LabExercise ?? 0.0);
            total += quizzes * (weights.Quizzes ?? 0.0);
            total += labExam * (weights.LabExam ?? 0.0);
            total += written * (weights.WrittenExam ?? 0.0);
            total += finalProject * (weights.FinalProject ?? 0.0);

            return total;
        }

        private double ComputeGroupAverage(string key)
        {
            if (!scoreInputs.ContainsKey(key) || !totalInputs.ContainsKey(key))
                return 0.0;

            var scores = scoreInputs[key];
            var totals = totalInputs[key];

            int n = scores.Length;
            double[] percentages = new double[n];

            for (int i = 0; i < n; i++)
            {
                string sText = scores[i].Text.Trim();
                string tText = totals[i].Text.Trim();

                // Validation + exception handling
                if (string.IsNullOrEmpty(sText) || string.IsNullOrEmpty(tText))
                {
                    throw new FormatException("Empty score or total.");
                }

                if (!double.TryParse(sText, out double sVal))
                    throw new FormatException();

                if (!double.TryParse(tText, out double tVal))
                    throw new FormatException();

                if (tVal == 0)
                    throw new DivideByZeroException();

                if (sVal > tVal)
                {
                    MessageBox.Show($"Score cannot be greater than Total for {key}.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    throw new FormatException("Score greater than total.");
                }
                else if (sVal < 0 || tVal < 0)
                {
                    MessageBox.Show("Values must not be negative.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    throw new FormatException("Negative value.");
                }

                // Per-assessment formula: Percentage = (Score / Total) * 60 + 40
                percentages[i] = (sVal / tVal) * 60.0 + 40.0;
            }

            double avg = percentages.Average();
            // display in the group's average output
            if (groupAverageOutputs.ContainsKey(key))
                groupAverageOutputs[key].Text = avg.ToString("F2");

            return avg;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            // Clear all inputs and outputs
            foreach (var arr in scoreInputs.Values)
                foreach (var t in arr) t.Text = "";

            foreach (var arr in totalInputs.Values)
                foreach (var t in arr) t.Text = "";

            foreach (var t in groupAverageOutputs.Values)
                t.Text = "";

            txtPrelimTotal.Text = "";
            txtMidtermTotal.Text = "";
            txtFinalsTotal.Text = "";
            txtFinalGrade.Text = "";
        }

        // Helper struct to pass weightings
        private class TermWeightings
        {
            public double? ClassPerformance { get; set; } = 0.0;
            public double? LabExercise { get; set; } = 0.0;
            public double? Quizzes { get; set; } = 0.0;
            public double? LabExam { get; set; } = 0.0;
            public double? WrittenExam { get; set; } = 0.0;
            public double? FinalProject { get; set; } = 0.0;
        }
    }
}
