using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DCF_Valudation_1
{
    public partial class frmsplash : Form
    {
        private int progress = 0;
        public frmsplash()
        {
            InitializeComponent();
        }

        private void frmsplash_Load(object sender, EventArgs e)
        {
            // Progress bar settings
            bar.Minimum = 0;
            bar.Maximum = 100;
            bar.Value = 0;

            // Starting text
            lbload.Text = "Initialising...";

            // Timer settings
            Load_timer.Interval = 40;
            Load_timer.Start();


        }

        private void bar_Click(object sender, EventArgs e)
        {

        }

        private void Load_timer_Tick(object sender, EventArgs e)
        {
            progress++;

            if (progress <= 100)
            {
                bar.Value = progress;
            }

            if (progress < 15)
            {
                lbload.Text = "Initialising...";
            }
            else if (progress < 35)
            {
                lbload.Text = "Loading financial models...";
            }
            else if (progress < 55)
            {
                lbload.Text = "Preparing cash flow projections...";
            }
            else if (progress < 75)
            {
                lbload.Text = "Configuring valuation engine...";
            }
            else if (progress < 90)
            {
                lbload.Text = "Preparing intrinsic value module...";
            }
            else if (progress < 100)
            {
                lbload.Text = "Finalising application...";
            }
            else
            {
                Load_timer.Stop();

                lbload.Text = "Ready";

                frmvaluation newform = new frmvaluation();

                newform.FormClosed += (s, args) =>
                {
                    Application.Exit();
                };

                newform.Show();
                this.Hide();
            }
        }
    
    }
}
