namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormStatistic_UDV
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
            textBoxStatistics = new TextBox();
            SuspendLayout();
            // 
            // textBoxStatistics
            // 
            textBoxStatistics.Dock = DockStyle.Fill;
            textBoxStatistics.Location = new Point(0, 0);
            textBoxStatistics.Multiline = true;
            textBoxStatistics.Name = "textBoxStatistics";
            textBoxStatistics.ReadOnly = true;
            textBoxStatistics.ScrollBars = ScrollBars.Vertical;
            textBoxStatistics.Size = new Size(778, 330);
            textBoxStatistics.TabIndex = 0;
            textBoxStatistics.TextChanged += textBoxStatistics_TextChanged;
            // 
            // FormStatistic_UDV
            // 
            ClientSize = new Size(778, 330);
            Controls.Add(textBoxStatistics);
            MaximumSize = new Size(794, 369);
            MinimumSize = new Size(794, 369);
            Name = "FormStatistic_UDV";
            Text = "Статистика";
            Load += FormStatistic_UDV_Load;
            ResumeLayout(false);
            PerformLayout();


        }

        #endregion

        private TextBox textBoxStatistics;
    }
}