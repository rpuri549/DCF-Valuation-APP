namespace DCF_Valudation_1
{
    partial class frmsplash
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.bar = new System.Windows.Forms.ProgressBar();
            this.lbload = new System.Windows.Forms.Label();
            this.Load_timer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // bar
            // 
            this.bar.Location = new System.Drawing.Point(363, 561);
            this.bar.Name = "bar";
            this.bar.Size = new System.Drawing.Size(426, 24);
            this.bar.TabIndex = 0;
            this.bar.Click += new System.EventHandler(this.bar_Click);
            // 
            // lbload
            // 
            this.lbload.AutoSize = true;
            this.lbload.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.lbload.Location = new System.Drawing.Point(529, 525);
            this.lbload.Name = "lbload";
            this.lbload.Size = new System.Drawing.Size(65, 16);
            this.lbload.TabIndex = 1;
            this.lbload.Text = "Loading...";
            // 
            // Load_timer
            // 
            this.Load_timer.Tick += new System.EventHandler(this.Load_timer_Tick);
            // 
            // frmsplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DCF_Valudation_1.Properties.Resources.Generated_image_1__4_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1177, 697);
            this.Controls.Add(this.lbload);
            this.Controls.Add(this.bar);
            this.Name = "frmsplash";
            this.Load += new System.EventHandler(this.frmsplash_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar bar;
        private System.Windows.Forms.Label lbload;
        private System.Windows.Forms.Timer Load_timer;
    }
}