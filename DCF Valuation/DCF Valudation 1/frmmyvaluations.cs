using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DCF_Valudation_1
{
    public partial class frmmyvaluations : Form
    {
        // =========================================================
        // COLOURS
        // =========================================================

        private Color bg =
            Color.FromArgb(10, 10, 10);

        private Color panel =
            Color.FromArgb(20, 20, 20);

        private Color gold =
            Color.FromArgb(212, 175, 55);

        private Color text =
            Color.White;

        private Color muted =
            Color.FromArgb(170, 170, 170);


        // =========================================================
        // DASHBOARD CONTROLS
        // =========================================================

        private Panel pnlHeader;
        private Panel pnlStats;
        private Panel pnlBottom;

        private Label lblTitle;
        private Label lblSubtitle;

        private Label lblTotal;
        private Label lblAverage;
        private Label lblHighest;
        private Label lblUpdated;

        private Button btnBack;
        private Button btnRefresh;
        private Button btnExport;


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public frmmyvaluations()
        {
            InitializeComponent();
        }


        // =========================================================
        // FORM LOAD
        // =========================================================

        private void frmmyvaluations_Load(
            object sender,
            EventArgs e)
        {
            this.BackColor = bg;

            this.Text =
                "DCF Valuation Suite - My Valuations";

            this.WindowState =
                FormWindowState.Maximized;

            this.MinimumSize =
                new Size(1200, 700);


            SetUpColumns();

            CreateDashboard();

            StyleGrid();

            LoadSavedValuations();

            UpdateStats();
        }


        // =========================================================
        // CREATE DASHBOARD
        // =========================================================

        private void CreateDashboard()
        {
            // =====================================================
            // HEADER
            // =====================================================

            pnlHeader =
                new Panel();

            pnlHeader.Dock =
                DockStyle.Top;

            pnlHeader.Height =
                120;

            pnlHeader.BackColor =
                Color.FromArgb(
                    14,
                    14,
                    14);

            this.Controls.Add(
                pnlHeader);

            pnlHeader.BringToFront();


            // -----------------------------------------------------
            // BACK BUTTON
            // -----------------------------------------------------

            btnBack =
                CreateButton(
                    "← BACK");

            btnBack.Size =
                new Size(
                    110,
                    38);

            btnBack.Location =
                new Point(
                    25,
                    40);

            btnBack.Click +=
                btnBack_Click;

            pnlHeader.Controls.Add(
                btnBack);


            // -----------------------------------------------------
            // TITLE
            // -----------------------------------------------------

            lblTitle =
                new Label();

            lblTitle.Text =
                "DCF VALUATION SUITE";

            lblTitle.ForeColor =
                gold;

            lblTitle.Font =
                new Font(
                    "Segoe UI",
                    24,
                    FontStyle.Bold);

            lblTitle.AutoSize =
                true;

            lblTitle.Location =
                new Point(
                    165,
                    22);

            pnlHeader.Controls.Add(
                lblTitle);


            // -----------------------------------------------------
            // SUBTITLE
            // -----------------------------------------------------

            lblSubtitle =
                new Label();

            lblSubtitle.Text =
                "DISCOUNTED CASH FLOW ANALYSIS";

            lblSubtitle.ForeColor =
                text;

            lblSubtitle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Regular);

            lblSubtitle.AutoSize =
                true;

            lblSubtitle.Location =
                new Point(
                    168,
                    72);

            pnlHeader.Controls.Add(
                lblSubtitle);


            // -----------------------------------------------------
            // GOLD LINE
            // -----------------------------------------------------

            Panel goldLine =
                new Panel();

            goldLine.Dock =
                DockStyle.Bottom;

            goldLine.Height =
                2;

            goldLine.BackColor =
                gold;

            pnlHeader.Controls.Add(
                goldLine);


            // =====================================================
            // STATISTICS AREA
            // =====================================================

            pnlStats =
                new Panel();

            pnlStats.Dock =
                DockStyle.Top;

            pnlStats.Height =
                130;

            pnlStats.BackColor =
                bg;

            this.Controls.Add(
                pnlStats);

            pnlStats.BringToFront();


            Panel card1 =
                CreateCard(
                    "TOTAL VALUATIONS",
                    out lblTotal);


            Panel card2 =
                CreateCard(
                    "AVERAGE INTRINSIC VALUE",
                    out lblAverage);


            Panel card3 =
                CreateCard(
                    "HIGHEST INTRINSIC VALUE",
                    out lblHighest);


            Panel card4 =
                CreateCard(
                    "LAST UPDATED",
                    out lblUpdated);


            card1.Location =
                new Point(
                    35,
                    15);

            card2.Location =
                new Point(
                    315,
                    15);

            card3.Location =
                new Point(
                    595,
                    15);

            card4.Location =
                new Point(
                    875,
                    15);


            pnlStats.Controls.Add(
                card1);

            pnlStats.Controls.Add(
                card2);

            pnlStats.Controls.Add(
                card3);

            pnlStats.Controls.Add(
                card4);


            // =====================================================
            // BOTTOM BAR
            // =====================================================

            pnlBottom =
                new Panel();

            pnlBottom.Dock =
                DockStyle.Bottom;

            pnlBottom.Height =
                75;

            pnlBottom.BackColor =
                Color.FromArgb(
                    14,
                    14,
                    14);

            this.Controls.Add(
                pnlBottom);

            pnlBottom.BringToFront();


            // -----------------------------------------------------
            // EXPORT BUTTON
            // -----------------------------------------------------

            btnExport =
                CreateButton(
                    "EXPORT TO CSV");

            btnExport.Location =
                new Point(
                    35,
                    15);

            btnExport.Size =
                new Size(
                    160,
                    42);

            btnExport.Click +=
                btnExport_Click;

            pnlBottom.Controls.Add(
                btnExport);


            // -----------------------------------------------------
            // REFRESH BUTTON
            // -----------------------------------------------------

            btnRefresh =
                CreateButton(
                    "REFRESH");

            btnRefresh.Size =
                new Size(
                    130,
                    42);

            btnRefresh.Location =
                new Point(
                    210,
                    15);

            btnRefresh.Click +=
                btnRefresh_Click;

            pnlBottom.Controls.Add(
                btnRefresh);


            // -----------------------------------------------------
            // SAVED LOCALLY LABEL
            // -----------------------------------------------------

            Label lblSave =
                new Label();

            lblSave.Text =
                "●  All valuations are saved locally";

            lblSave.ForeColor =
                gold;

            lblSave.Font =
                new Font(
                    "Segoe UI",
                    9);

            lblSave.AutoSize =
                true;

            lblSave.Location =
                new Point(
                    380,
                    28);

            pnlBottom.Controls.Add(
                lblSave);


            // =====================================================
            // POSITION EXISTING DATAGRIDVIEW
            // =====================================================

            dgvhistory.Location =
                new Point(
                    35,
                    270);

            dgvhistory.Size =
                new Size(
                    this.ClientSize.Width - 70,
                    this.ClientSize.Height - 360);

            dgvhistory.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvhistory.BringToFront();
        }


        // =========================================================
        // CREATE STAT CARD
        // =========================================================

        private Panel CreateCard(
            string heading,
            out Label valueLabel)
        {
            Panel card =
                new Panel();

            card.Size =
                new Size(
                    260,
                    95);

            card.BackColor =
                panel;

            card.BorderStyle =
                BorderStyle.FixedSingle;


            Label headingLabel =
                new Label();

            headingLabel.Text =
                heading;

            headingLabel.ForeColor =
                muted;

            headingLabel.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            headingLabel.AutoSize =
                true;

            headingLabel.Location =
                new Point(
                    15,
                    15);

            card.Controls.Add(
                headingLabel);


            valueLabel =
                new Label();

            valueLabel.Text =
                "0";

            valueLabel.ForeColor =
                gold;

            valueLabel.Font =
                new Font(
                    "Segoe UI",
                    17,
                    FontStyle.Bold);

            valueLabel.AutoSize =
                true;

            valueLabel.Location =
                new Point(
                    14,
                    43);

            card.Controls.Add(
                valueLabel);


            return card;
        }


        // =========================================================
        // CREATE GOLD BUTTON
        // =========================================================

        private Button CreateButton(
            string buttonText)
        {
            Button button =
                new Button();

            button.Text =
                buttonText;

            button.BackColor =
                Color.FromArgb(
                    20,
                    20,
                    20);

            button.ForeColor =
                gold;

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderColor =
                gold;

            button.FlatAppearance.BorderSize =
                1;

            button.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            button.Cursor =
                Cursors.Hand;


            // Gold hover effect
            button.MouseEnter +=
                delegate
                {
                    button.BackColor =
                        gold;

                    button.ForeColor =
                        Color.Black;
                };


            button.MouseLeave +=
                delegate
                {
                    button.BackColor =
                        Color.FromArgb(
                            20,
                            20,
                            20);

                    button.ForeColor =
                        gold;
                };


            return button;
        }


        // =========================================================
        // SET UP DATAGRIDVIEW COLUMNS
        // =========================================================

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
                "Growth Rate (%)");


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


            dgvhistory.AllowUserToAddRows =
                false;

            dgvhistory.AllowUserToDeleteRows =
                false;

            dgvhistory.AllowUserToResizeRows =
                false;

            dgvhistory.ReadOnly =
                true;

            dgvhistory.RowHeadersVisible =
                false;

            dgvhistory.MultiSelect =
                false;

            dgvhistory.SelectionMode =
                DataGridViewSelectionMode
                .FullRowSelect;

            dgvhistory.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode
                .Fill;
        }


        // =========================================================
        // STYLE DATAGRIDVIEW
        // =========================================================

        private void StyleGrid()
        {
            dgvhistory.EnableHeadersVisualStyles =
                false;


            dgvhistory.BackgroundColor =
                bg;


            dgvhistory.BorderStyle =
                BorderStyle.None;


            dgvhistory.GridColor =
                Color.FromArgb(
                    50,
                    50,
                    50);


            // -----------------------------------------------------
            // NORMAL ROWS
            // -----------------------------------------------------

            dgvhistory.DefaultCellStyle.BackColor =
                Color.FromArgb(
                    19,
                    19,
                    19);

            dgvhistory.DefaultCellStyle.ForeColor =
                text;

            dgvhistory.DefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10);

            dgvhistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(
                    70,
                    55,
                    15);

            dgvhistory.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvhistory.DefaultCellStyle.Padding =
                new Padding(
                    5,
                    0,
                    5,
                    0);


            // -----------------------------------------------------
            // ALTERNATING ROWS
            // -----------------------------------------------------

            dgvhistory.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(
                    24,
                    24,
                    24);


            // -----------------------------------------------------
            // COLUMN HEADERS
            // -----------------------------------------------------

            dgvhistory.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(
                    15,
                    15,
                    15);

            dgvhistory.ColumnHeadersDefaultCellStyle.ForeColor =
                gold;

            dgvhistory.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            dgvhistory.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment
                .MiddleLeft;


            dgvhistory.ColumnHeadersHeight =
                55;


            dgvhistory.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                .DisableResizing;


            // -----------------------------------------------------
            // ROW HEIGHT
            // -----------------------------------------------------

            dgvhistory.RowTemplate.Height =
                45;


            // -----------------------------------------------------
            // GRID LINES
            // -----------------------------------------------------

            dgvhistory.CellBorderStyle =
                DataGridViewCellBorderStyle
                .SingleHorizontal;


            dgvhistory.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle
                .Single;


            // -----------------------------------------------------
            // FORMAT EVENT
            // -----------------------------------------------------

            dgvhistory.CellFormatting -=
                dgvhistory_CellFormatting;

            dgvhistory.CellFormatting +=
                dgvhistory_CellFormatting;
        }


        // =========================================================
        // LOAD SAVED VALUATIONS
        // =========================================================

        private void LoadSavedValuations()
        {
            string path =
                Path.Combine(
                    Application.StartupPath,
                    "Valuations.txt");


            dgvhistory.Rows.Clear();


            if (!File.Exists(path))
            {
                UpdateStats();

                return;
            }


            try
            {
                string[] lines =
                    File.ReadAllLines(
                        path);


                foreach (
                    string line
                    in lines)
                {
                    if (
                        string.IsNullOrWhiteSpace(
                            line))
                    {
                        continue;
                    }


                    string[] values =
                        line.Split('|');


                    if (
                        values.Length < 9)
                    {
                        continue;
                    }


                    dgvhistory.Rows.Add(
                        values[0],
                        values[1],
                        values[2],
                        values[3],
                        values[4],
                        values[5],
                        values[6],
                        values[7],
                        values[8]);
                }


                UpdateStats();
            }
            catch (
                Exception ex)
            {
                MessageBox.Show(
                    "Could not load saved valuations.\n\n" +
                    ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // =========================================================
        // RECOMMENDATION COLOURS
        // =========================================================

        private void dgvhistory_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
            {
                return;
            }


            if (
                dgvhistory.Columns[
                    e.ColumnIndex]
                .Name !=
                "Recommendation")
            {
                return;
            }


            if (
                e.Value == null)
            {
                return;
            }


            string recommendation =
                e.Value.ToString();


            e.CellStyle.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);


            // -----------------------------------------------------
            // UNDERVALUED
            // -----------------------------------------------------

            if (
                recommendation.IndexOf(
                    "Undervalued",
                    StringComparison
                    .OrdinalIgnoreCase)
                >= 0)
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(
                        255,
                        215,
                        80);

                e.CellStyle.BackColor =
                    Color.FromArgb(
                        55,
                        43,
                        12);
            }


            // -----------------------------------------------------
            // OVERVALUED
            // -----------------------------------------------------

            else if (
                recommendation.IndexOf(
                    "Overvalued",
                    StringComparison
                    .OrdinalIgnoreCase)
                >= 0)
            {
                e.CellStyle.ForeColor =
                    Color.LightCoral;

                e.CellStyle.BackColor =
                    Color.FromArgb(
                        70,
                        25,
                        25);
            }


            // -----------------------------------------------------
            // FAIR VALUE / OTHER
            // -----------------------------------------------------

            else
            {
                e.CellStyle.ForeColor =
                    gold;

                e.CellStyle.BackColor =
                    Color.FromArgb(
                        45,
                        38,
                        18);
            }
        }


        // =========================================================
        // UPDATE DASHBOARD STATISTICS
        // =========================================================

        private void UpdateStats()
        {
            int totalRows =
                dgvhistory.Rows.Count;


            lblTotal.Text =
                totalRows.ToString();


            double totalIntrinsic =
                0;

            double highest =
                0;

            int validCount =
                0;


            foreach (
                DataGridViewRow row
                in dgvhistory.Rows)
            {
                if (
                    row.Cells[
                        "IntrinsicValue"]
                    .Value == null)
                {
                    continue;
                }


                string value =
                    row.Cells[
                        "IntrinsicValue"]
                    .Value
                    .ToString();


                value =
                    value.Replace(
                        ",",
                        "");

                value =
                    value.Replace(
                        "£",
                        "");

                value =
                    value.Replace(
                        "$",
                        "");

                value =
                    value.Replace(
                        "€",
                        "");


                double number;


                if (
                    double.TryParse(
                        value,
                        out number))
                {
                    totalIntrinsic +=
                        number;

                    validCount++;


                    if (
                        number >
                        highest)
                    {
                        highest =
                            number;
                    }
                }
            }


            // -----------------------------------------------------
            // AVERAGE / HIGHEST
            // -----------------------------------------------------

            if (
                validCount > 0)
            {
                double average =
                    totalIntrinsic /
                    validCount;


                lblAverage.Text =
                    average.ToString(
                        "N2");


                lblHighest.Text =
                    highest.ToString(
                        "N2");
            }
            else
            {
                lblAverage.Text =
                    "0.00";

                lblHighest.Text =
                    "0.00";
            }


            // -----------------------------------------------------
            // LAST UPDATED
            // -----------------------------------------------------

            if (
                totalRows > 0)
            {
                object latest =
                    dgvhistory.Rows[
                        totalRows - 1]
                    .Cells[
                        "DateSaved"]
                    .Value;


                if (
                    latest != null)
                {
                    lblUpdated.Text =
                        latest.ToString();
                }
                else
                {
                    lblUpdated.Text =
                        "-";
                }
            }
            else
            {
                lblUpdated.Text =
                    "-";
            }
        }


        // =========================================================
        // BACK BUTTON
        // =========================================================

        private void btnBack_Click(
            object sender,
            EventArgs e)
        {
            frmmyvaluations valuationForm =
                new frmmyvaluations();

            valuationForm.Show();

            this.Close();
        }


        // =========================================================
        // REFRESH BUTTON
        // =========================================================

        private void btnRefresh_Click(
            object sender,
            EventArgs e)
        {
            LoadSavedValuations();

            UpdateStats();
        }


        // =========================================================
        // EXPORT CSV
        // =========================================================

        private void btnExport_Click(
            object sender,
            EventArgs e)
        {
            if (
                dgvhistory.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There are no valuations to export.",
                    "Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }


            SaveFileDialog dialog =
                new SaveFileDialog();


            dialog.Filter =
                "CSV File (*.csv)|*.csv";


            dialog.FileName =
                "DCF_Valuations.csv";


            if (
                dialog.ShowDialog()
                != DialogResult.OK)
            {
                return;
            }


            try
            {
                using (
                    StreamWriter writer =
                    new StreamWriter(
                        dialog.FileName))
                {
                    // =================================================
                    // HEADERS
                    // =================================================

                    for (
                        int i = 0;
                        i <
                        dgvhistory.Columns.Count;
                        i++)
                    {
                        writer.Write(
                            "\"" +
                            dgvhistory.Columns[i]
                            .HeaderText
                            .Replace(
                                "\"",
                                "\"\"")
                            +
                            "\"");


                        if (
                            i <
                            dgvhistory.Columns.Count
                            - 1)
                        {
                            writer.Write(
                                ",");
                        }
                    }


                    writer.WriteLine();


                    // =================================================
                    // ROWS
                    // =================================================

                    foreach (
                        DataGridViewRow row
                        in dgvhistory.Rows)
                    {
                        for (
                            int i = 0;
                            i <
                            dgvhistory.Columns.Count;
                            i++)
                        {
                            string value =
                                "";


                            if (
                                row.Cells[i].Value
                                != null)
                            {
                                value =
                                    row.Cells[i]
                                    .Value
                                    .ToString();
                            }


                            value =
                                value.Replace(
                                    "\"",
                                    "\"\"");


                            writer.Write(
                                "\"" +
                                value +
                                "\"");


                            if (
                                i <
                                dgvhistory.Columns.Count
                                - 1)
                            {
                                writer.Write(
                                    ",");
                            }
                        }


                        writer.WriteLine();
                    }
                }


                MessageBox.Show(
                    "Valuations exported successfully.",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (
                Exception ex)
            {
                MessageBox.Show(
                    "Could not export valuations.\n\n" +
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}