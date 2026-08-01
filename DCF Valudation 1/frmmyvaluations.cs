using System;
using System.IO;
using System.Windows.Forms;

namespace DCF_Valudation_1
{
    public partial class frmmyvaluations : Form
    {
        public frmmyvaluations()
        {
            InitializeComponent();
        }

        private void frmmyvaluations_Load(object sender, EventArgs e)
        {
            SetUpColumns();
            LoadSavedValuations();
        }

        private void LoadSavedValuations()
        {
            string path = Path.Combine(
                Application.StartupPath,
                "Valuations.txt");

            dgvhistory.Rows.Clear();

            if (!File.Exists(path))
            {
                MessageBox.Show(
                    "No saved valuations were found.",
                    "History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] values = line.Split('|');

                    // Your current file contains 9 values
                    if (values.Length < 9)
                    {
                        continue;
                    }

                    dgvhistory.Rows.Add(
                        values[0], // Company
                        values[1], // Current Share Price
                        values[2], // Free Cash Flow
                        values[3], // Growth Rate
                        values[4], // Enterprise Value
                        values[5], // Equity Value
                        values[6], // Intrinsic Value
                        values[7], // Recommendation
                        values[8]  // Date Saved
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load the saved valuations.\n\n" +
                    ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetUpColumns()
        {
            dgvhistory.Columns.Clear();

            dgvhistory.Columns.Add(
                "Company",
                "Company");

            dgvhistory.Columns.Add(
                "CurrentSharePrice",
                "Current Share Price");

            dgvhistory.Columns.Add(
                "FreeCashFlow",
                "Free Cash Flow");

            dgvhistory.Columns.Add(
                "GrowthRate",
                "Growth Rate");

            dgvhistory.Columns.Add(
                "EnterpriseValue",
                "Enterprise Value");

            dgvhistory.Columns.Add(
                "EquityValue",
                "Equity Value");

            dgvhistory.Columns.Add(
                "IntrinsicValue",
                "Intrinsic Value");

            dgvhistory.Columns.Add(
                "Recommendation",
                "Recommendation");

            dgvhistory.Columns.Add(
                "DateSaved",
                "Date Saved");

            dgvhistory.AllowUserToAddRows = false;
            dgvhistory.ReadOnly = true;
            dgvhistory.RowHeadersVisible = false;

            dgvhistory.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvhistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}