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
    public partial class Questionnaire : Form
    {

        private InformationHandler infoHandler;
        private Label[] questionLabels;
        private Label[] errorLabels;
        private List <string> questions;
        private AcademicDetails academicDetails; //prev
        private FacultyAndDegree facultyAndDegree; //next



        public Questionnaire(InformationHandler iH, AcademicDetails prev)
        {
            InitializeComponent();
            infoHandler = iH; 
            academicDetails = prev;
        }


        public Questionnaire()
        {
            InitializeComponent();
           
        }


        private void lblHeader_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblQ1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblQ8Error_Click(object sender, EventArgs e)
        {

        }

        private void lblQ6Error_Click(object sender, EventArgs e)
        {

        }

        private void lblQ5Error_Click(object sender, EventArgs e)
        {

        }

        private void lblQ4Error_Click(object sender, EventArgs e)
        {

        }

        private void lblQ3Error_Click(object sender, EventArgs e)
        {

        }

        private void lblQ2Error_Click(object sender, EventArgs e)
        {

        }

        private int GetChoice(RadioButton rdoTrue, RadioButton rdoFalse, RadioButton rdoNeither)
        {
            if (rdoTrue.Checked)
            {
                return 1;
            }
            else if (rdoFalse.Checked)
            {
                return 0;
            }
            else if (rdoNeither.Checked)
            {
                return -1;
            }
            else
            {
                return -99; // None of the 3 was selected
            }
        }

        private void ClearErrorLabels()
        {
            foreach(Label lbl in errorLabels)
            {
                lbl.Text = string.Empty;
                if (lblSubmitConfirmation != null)
                {
                    lblSubmitConfirmation.Text = string.Empty;
                }
            }
        }

        private void ShowErrorLabels(Dictionary<string, string> errors)
        {
            for (int i = 0; i < errorLabels.Length; i++)
            {
                string key = $"Q{i + 1}";
                if (errors.ContainsKey(key))
                {
                    errorLabels[i].Text = errors[key];
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            ClearErrorLabels();
            int[] responses = new int[]{ GetChoice(rdoQ1True, rdoQ1False, rdoQ1Neither), GetChoice(rdoQ2True, rdoQ2False, rdoQ2Neither), GetChoice(rdoQ3True, rdoQ3False, rdoQ3Neither),
        GetChoice(rdoQ4True, rdoQ4False, rdoQ4Neither),GetChoice(rdoQ5True, rdoQ5False, rdoQ5Neither), GetChoice(rdoQ6True, rdoQ6False, rdoQ6Neither), GetChoice(rdoQ7True, rdoQ7False, rdoQ7Neither), GetChoice(rdoQ8True, rdoQ8False, rdoQ8Neither),  GetChoice(rdoQ9True, rdoQ9False, rdoQ9Neither),  GetChoice(rdoQ10True, rdoQ10False, rdoQ10Neither),  GetChoice(rdoQ11True, rdoQ11False, rdoQ11Neither),  GetChoice(rdoQ12True, rdoQ12False, rdoQ12Neither),  GetChoice(rdoQ13True, rdoQ13False, rdoQ13Neither)};
          
            Dictionary<string, string> errors = infoHandler.CaptureInterestResponses(questions, responses);

            if (errors.Count > 0)
            {
                ShowErrorLabels(errors);
                if (errors.ContainsKey("Database"))
                {
                    lblSubmitConfirmation.ForeColor = Color.Red;
                    lblSubmitConfirmation.Text = errors["Database"];
                }
            }
            else
            {
                // Proceed to the next form or action
                lblSubmitConfirmation.ForeColor = Color.Chartreuse;
                lblSubmitConfirmation.Text = "Questionnaire successfully submitted. Please proceed.";
                btnSubmit.Enabled = false;
                btnNext.Enabled = true;
            }
            
           
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblQ2_Click(object sender, EventArgs e)
        {

        }

        private void lblQ3_Click(object sender, EventArgs e)
        {

        }

        private void lblQ4_Click(object sender, EventArgs e)
        {

        }

        private void lblQ5_Click(object sender, EventArgs e)
        {

        }

        private void lblQ6_Click(object sender, EventArgs e)
        {

        }

        private void lblQ7_Click(object sender, EventArgs e)
        {

        }

        private void Questionnaire_Load(object sender, EventArgs e)
        {
            questionLabels = new Label[] { lblQ1, lblQ2, lblQ3, lblQ4, lblQ5, lblQ6, lblQ7, lblQ8, lblQ9, lblQ10, lblQ11, lblQ12, lblQ13 };
            errorLabels = new Label[] { lblQ1Error, lblQ2Error, lblQ3Error, lblQ4Error, lblQ5Error, lblQ6Error, lblQ7Error, lblQ8Error, lblQ9Error, lblQ10Error, lblQ11Error, lblQ12Error, lblQ13Error };
            ClearErrorLabels();
            btnNext.Enabled = false; // Disabled until successful submission

            questions = infoHandler.GetQuestions();

            for(int i=0; i< questionLabels.Length; i++)
            {
                questionLabels[i].Text = $"Question {i + 1}: {questions[i]}";
            }

        }

        private void grpAnswer1_Enter(object sender, EventArgs e)
        {

        }

        private void grpAnswer2_Enter(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (facultyAndDegree == null || facultyAndDegree.IsDisposed) {
                facultyAndDegree = new FacultyAndDegree(infoHandler, this);
            }
            facultyAndDegree.Show();
            this.Hide();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (academicDetails != null)
            {
                academicDetails.Show();
                this.Hide();
            }
        }
    }
}
