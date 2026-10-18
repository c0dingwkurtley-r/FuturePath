using System;
using System.Collections.Generic;
using System.ComponentModel;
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


        public DBMaintain()
        {
            InitializeComponent();
            string connectionString =
                "";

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

            cbxTable.Items.Add("Learners");
            cbxTable.Items.Add("Subjects");
            cbxTable.Items.Add("Faculties");
            cbxTable.Items.Add("DegreeProgrammes");
            cbxTable.Items.Add("ProgrammeReq");
            cbxTable.Items.Add("FundingOptions");
            cbxTable.Items.Add("AdvisorySessions");
            cbxTable.Items.Add("LearnerResults");
            cbxTable.Items.Add("LearnerInterestResponses");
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

                if (ds.Tables[tableName].GetChanges() == null)
                {
                    MessageBox.Show("There are no changes to save.");
                    return;
                }

                adapter.Update(ds.Tables[tableName]);

                ds.Tables[tableName].AcceptChanges();

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;

                mode = Mode.None;

                MessageBox.Show("Changes saved successfully.");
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
            this.Close();
        }
    }
}
