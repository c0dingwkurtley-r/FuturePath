using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FuturePath.Presentation
{
    public partial class DBMaintain : Form
    {
        public enum Mode
        {
            None,
            Add,
            Delete,
            Edit
        }

        
        private Mode mode = Mode.None;
        private DataSet ds = new DataSet();
        private SqlDataAdapter adapter;
        private SqlConnection connection;
        private string tableName = "";
        private int previousTableIndex = -1;
        private SqlCommandBuilder builder;

        public DBMaintain()
        {
            InitializeComponent();

            string connectionString = ConfigurationManager.ConnectionStrings["FuturePathDB"].ConnectionString;

            connection = new SqlConnection(connectionString);
            LoadTables();
            cbxTable.SelectedIndexChanged += cbxTable_SelectedIndexChanged;

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnMakeUpdates.Click += btnMakeUpdates_Click;
            btnUndo.Click += btnUndo_Click;
            btnSaveChanges.Click += btnSaveChanges_Click;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        
        private void LoadTables()
        {
            cbxTable.Items.Clear();
            cbxTable.Items.Add("Admin");
            cbxTable.Items.Add("AdvisorySession");
            cbxTable.Items.Add("CareerAdvisor");
            cbxTable.Items.Add("DegreeInterestMapping");
            cbxTable.Items.Add("DegreeProgramme");
            cbxTable.Items.Add("ExportReport");
            cbxTable.Items.Add("Faculty");
            cbxTable.Items.Add("FundingFaculty");
            cbxTable.Items.Add("FundingOption");
            cbxTable.Items.Add("FundingProgramme");
            cbxTable.Items.Add("GradeLevel");
            cbxTable.Items.Add("InterestCat");
            cbxTable.Items.Add("InterestQuestion");
            cbxTable.Items.Add("Learner");
            cbxTable.Items.Add("LearnerInterestResponse");
            cbxTable.Items.Add("LearnerSubject");
            cbxTable.Items.Add("ProgrammeReq");
            cbxTable.Items.Add("RecommendationResult");
            cbxTable.Items.Add("Subject");
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tableName == "")
            {
                MessageBox.Show("Please select a table first.");
                return;
            }
            mode = Mode.Add;
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tableName == "")
            {
                MessageBox.Show("Please select a table first.");
                return;
            }

            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }
            DialogResult result = MessageBox.Show(
                "Do you want to delete this record?",
                "Delete Record",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                mode = Mode.Delete;
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                dataGridView1.ClearSelection();
            }

        }

        private void btnMakeUpdates_Click(object sender, EventArgs e)
        {
            if (tableName == "")
            {
                MessageBox.Show("Please select a table first.");
                return;
            }
            mode = Mode.Edit;
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;

        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (tableName == "" || !ds.Tables.Contains(tableName))
            {
                MessageBox.Show("Please select a table first.");
                return;
            }
            dataGridView1.CancelEdit();
            dataGridView1.EndEdit();
            ds.Tables[tableName].RejectChanges();
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            mode = Mode.None;
            MessageBox.Show("Changes undone.");
        }


        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (tableName == "")
            {
                MessageBox.Show("Please select a table first.");
                return;
            }

            try
            {
                dataGridView1.EndEdit();
                if (this.BindingContext[dataGridView1.DataSource, dataGridView1.DataMember] != null)
                {
                    this.BindingContext[dataGridView1.DataSource, dataGridView1.DataMember].EndCurrentEdit();
                }

                if (ds.Tables[tableName].GetChanges() == null)
                {
                    MessageBox.Show("There are no changes to save.");
                    return;
                }

                if (builder == null)
                {
                    builder = new SqlCommandBuilder(adapter);
                }

                
                int rowsAffected = adapter.Update(ds.Tables[tableName]);
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                mode = Mode.None;
                MessageBox.Show(rowsAffected + " record(s) saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }

        private void cbxTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tableName != "" &&
                ds.Tables.Contains(tableName) &&
                ds.Tables[tableName].GetChanges() != null)
            {
                MessageBox.Show(
                    "Please save or undo your changes before selecting another table.");
                return;
            }

            if (cbxTable.SelectedItem == null)
            {
                return;
            }
            tableName = cbxTable.SelectedItem.ToString();
            try
            {
                ds.Clear();
                ds.Tables.Clear();
                adapter = new SqlDataAdapter(
                    "SELECT * FROM [" + tableName + "]", connection);
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                adapter.Fill(ds, tableName);
                dataGridView1.DataSource = ds.Tables[tableName];
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                mode = Mode.None;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading table: " + ex.Message);
            }

        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            HomeScreen home = new HomeScreen();
            home.Show();
            this.Close();
        }

        private void learnerSearchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LearnerSearch AdminLearnerSearchForm = new LearnerSearch();
            AdminLearnerSearchForm.Show();
            this.Close();
        }

        private void summaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminSummary AdminSummaryForm = new AdminSummary();
            AdminSummaryForm.Show();
            this.Close();
        }

        private void exceptionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdminException AdminExceptionReportForm = new AdminException();
            AdminExceptionReportForm.Show();
            this.Close();
        }

        private void DBMaintain_Load(object sender, EventArgs e)
        {

        }
    }
}
