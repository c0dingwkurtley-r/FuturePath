using FuturePath.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FuturePath.Presentation
{
    public partial class AcademicDetails : Form
    {

        private InformationHandler infohandler;
        private List<string> subjects;
        private System.Windows.Forms.ComboBox[] boxes;
        private NumericUpDown[] marks;
        private bool update = false; //for combo box subjects
        private Label[] subjectErrors;
        private Questionnaire questionnaire; //next form
        private PersonalDetails personalDetails;  //prev form



        public AcademicDetails(InformationHandler iH, PersonalDetails prev)
        {
            InitializeComponent();
            infohandler = iH;
            personalDetails = prev;

        }

        public AcademicDetails()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblSubject6_Click(object sender, EventArgs e)
        {

        }

        private void ClearErrorLabels()
        {
           foreach (Label lbl in subjectErrors)
                {
                   lbl.Text = string.Empty;
                }
        }

        private void ShowErrorLabels(Dictionary<string, string> errors)
        {
            for (int i = 0; i < 7; i++)
            {
                string key = $"Subject {i + 1}";
                if (errors.ContainsKey(key))
                {
                    subjectErrors[i].Text = errors[key];
                }
            }
        }

        private void UpdateComboBoxChoices()
        {
            if (!update)
            {
                update = true;

                //chosen subjects so far
                List<string> chosenSubjects = new List<string>();
                foreach (System.Windows.Forms.ComboBox cb in boxes)
                {
                    if (cb.SelectedItem != null)
                    {
                        chosenSubjects.Add(cb.SelectedItem.ToString());
                    }
                }

                foreach (System.Windows.Forms.ComboBox cb in boxes)
                {
                    string currentPick = cb.SelectedItem?.ToString(); //remember current subject choice to put back later
                    cb.Items.Clear();

                    foreach (string s in subjects)
                    {
                        // add if not chosen by another box or its this boxs one it picked
                        if (!chosenSubjects.Contains(s) || s == currentPick)
                        {
                            cb.Items.Add(s);
                        }
                    }
                    //put back
                    if (currentPick != null)
                    {
                        cb.SelectedItem = currentPick;
                    }
                    else
                    {
                        cb.SelectedIndex = -1;
                        cb.Text = "Select Subject...";
                    }
                }
                update = false;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            ClearErrorLabels();
            string subject1 = cmbSubjectChoice1.SelectedItem?.ToString();
            string subject2 = cmbSubjectChoice2.SelectedItem?.ToString();
            string subject3 = cmbSubjectChoice3.SelectedItem?.ToString();
            string subject4 = cmbSubjectChoice4.SelectedItem?.ToString();
            string subject5 = cmbSubjectChoice5.SelectedItem?.ToString();
            string subject6 = cmbSubjectChoice6.SelectedItem?.ToString();
            string subject7 = cmbSubjectChoice7.SelectedItem?.ToString();

            int mark1 = (int)nudMark1.Value;
            int mark2 = (int)nudMark2.Value;
            int mark3 = (int)nudMark3.Value;
            int mark4 = (int)nudMark4.Value;
            int mark5 = (int)nudMark5.Value;
            int mark6 = (int)nudMark6.Value;
            int mark7 = (int)nudMark7.Value;

            string[] subjects = new string[] { subject1, subject2, subject3, subject4, subject5, subject6, subject7 };
            int[] marks = new int[] { mark1, mark2, mark3, mark4, mark5, mark6, mark7 };
            Dictionary<string, string> errors = infohandler.CaptureAcademicDetails(subjects, marks);

            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
                if (errors.ContainsKey("Database") || errors.ContainsKey("Session"))
                {
                    lblSubmitConfirmation.ForeColor = Color.Red;
                    lblSubmitConfirmation.Text = errors["Database"];
                    btnNext.Enabled = false;
                }
            }
            else
            {
                lblSubmitConfirmation.ForeColor = Color.Chartreuse;
                lblSubmitConfirmation.Text = "Results succesfully submitted. Please proceed";
                btnSubmit.Enabled = false;
                btnNext.Enabled = true;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (questionnaire == null || questionnaire.IsDisposed)
            {
                questionnaire = new Questionnaire(infohandler, this);
            }
            questionnaire.Show();
            this.Hide();


        }

        private void AcademicDetails_Load(object sender, EventArgs e)
        {
            subjects = infohandler.GetSubjects();
            boxes = new System.Windows.Forms.ComboBox[] { cmbSubjectChoice1, cmbSubjectChoice2, cmbSubjectChoice3, cmbSubjectChoice4, cmbSubjectChoice5, cmbSubjectChoice6, cmbSubjectChoice7 };
            marks = new NumericUpDown[] { nudMark1, nudMark2, nudMark3, nudMark4, nudMark5, nudMark6, nudMark7 };
            subjectErrors = new Label[] { lblSubject1Error, lblSubject2Error, lblSubject3Error, lblSubject4Error, lblSubject5Error, lblSubject6Error, lblSubject7Error };
            btnNext.Enabled = false;

            foreach (System.Windows.Forms.ComboBox cb in boxes)
            {
                cb.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            }

            ClearErrorLabels();
            UpdateComboBoxChoices();
       }

        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateComboBoxChoices();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (personalDetails != null)
            {
                personalDetails.Show();
                this.Hide();
            }

        }
    }
}
