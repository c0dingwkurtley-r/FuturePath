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

namespace FuturePath.Presentation
{
    public partial class FacultyAndDegree : Form

    {
        private InformationHandler infoHandler;
        private Questionnaire questionnaire; //prev
        private LearnerAdvisoryOutcome outcome; //next

        private List<string> faculties;

        public FacultyAndDegree()
        {
            InitializeComponent();
        }

        public FacultyAndDegree(InformationHandler iH, Questionnaire prev)
        {
            InitializeComponent();
          infoHandler = iH;
            questionnaire = prev;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblFaculty_Click(object sender, EventArgs e)
        {

        }
        //
        private void FacultyAndDegree_Load(object sender, EventArgs e)
        {
            cmbDegree.Enabled = false;
            btnNext.Enabled = false;
            lblFacultyError.Text = string.Empty;
            lblDegreeError.Text = string.Empty;
            faculties = infoHandler.GetFaculties();
            cmbFaculty.Items.Clear();

            foreach (string f in faculties)
            {
                cmbFaculty.Items.Add(f);
            }
            cmbFaculty.Items.Add("All");
           cmbFaculty.SelectedIndex = -1; //so prompt text shows
           cmbFaculty.Text = "Select faculty...";
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (outcome == null || outcome.IsDisposed)
            {
                outcome = new LearnerAdvisoryOutcome(infoHandler.Session, this, infoHandler.Learner);
            }
            outcome.Show();
            this.Hide();

        }

        private void ClearErrorLabels()
        {
            lblFacultyError.Text = string.Empty;
            lblDegreeError.Text = string.Empty;
            lblSubmitConfirmationError.Text = string.Empty;
        }

        private void ShowErrorLabels(Dictionary<string, string> errors)
        {
            foreach (var error in errors)
            {
                switch (error.Key)
                {
                    case "Faculty":
                        lblFacultyError.Text = error.Value;
                        break;
                    case "Degree":
                        lblDegreeError.Text = error.Value;
                        break;
                    case "Database":
                        lblSubmitConfirmationError.ForeColor = Color.Red;
                        lblSubmitConfirmationError.Text = error.Value;
                        break;
                        }
                     }
                }

        private void cmbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedFaculty = cmbFaculty.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedFaculty) || selectedFaculty == "Select Faculty...")
            {
                //no choice yet so cant choose degree
                cmbDegree.Enabled = false; 
                cmbDegree.Items.Clear(); 
                cmbDegree.Text = "Select degree...";
                cmbDegree.SelectedIndex = -1;

            } else
            {
                //choice made
                cmbDegree.Enabled = true;
                cmbDegree.BeginUpdate(); //no glitch
                cmbDegree.Items.Clear();

                List<string> degrees = infoHandler.GetDegrees(selectedFaculty);
                foreach (string d in degrees) {
                    cmbDegree.Items.Add(d); 
                }

                cmbDegree.SelectedIndex = -1;
                cmbDegree.Text = "Select degree...";
                cmbDegree.EndUpdate();

            }

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            ClearErrorLabels();

            string faculty = cmbFaculty.SelectedItem?.ToString();
            string degree = cmbDegree.SelectedItem?.ToString();

            Dictionary<string, string> errors = infoHandler.CapturePreferredProgramme(faculty, degree);

            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
                btnNext.Enabled = false;
            }
            else
            {
                lblSubmitConfirmationError.ForeColor = Color.Chartreuse;
                lblSubmitConfirmationError.Text = "Preferences captured successfully!";
                btnSubmit.Enabled = false;
                btnNext.Enabled = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (questionnaire != null)
            {
                questionnaire.Show();
                this.Hide();
            }
        
    }
    }
}

