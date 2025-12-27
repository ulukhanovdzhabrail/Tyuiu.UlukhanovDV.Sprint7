namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormAbout_UDV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_UDV));
            pictureBox_UDV = new PictureBox();
            labelInfo_UDV = new Label();
            buttonCLose_UDV = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_UDV).BeginInit();
            SuspendLayout();
            // 
            // pictureBox_UDV
            // 
            pictureBox_UDV.Location = new Point(25, 33);
            pictureBox_UDV.Name = "pictureBox_UDV";
            pictureBox_UDV.Size = new Size(104, 140);
            pictureBox_UDV.TabIndex = 0;
            pictureBox_UDV.TabStop = false;
            // 
            // labelInfo_UDV
            // 
            labelInfo_UDV.AutoSize = true;
            labelInfo_UDV.Location = new Point(172, 33);
            labelInfo_UDV.Name = "labelInfo_UDV";
            labelInfo_UDV.Size = new Size(304, 120);
            labelInfo_UDV.TabIndex = 1;
            labelInfo_UDV.Text = resources.GetString("labelInfo_UDV.Text");
            // 
            // buttonCLose_UDV
            // 
            buttonCLose_UDV.Location = new Point(347, 146);
            buttonCLose_UDV.Name = "buttonCLose_UDV";
            buttonCLose_UDV.Size = new Size(129, 27);
            buttonCLose_UDV.TabIndex = 2;
            buttonCLose_UDV.Text = "Ок";
            buttonCLose_UDV.UseVisualStyleBackColor = true;
            buttonCLose_UDV.Click += buttonCLose_UDV_Click;
            // 
            // FormAbout_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 225);
            Controls.Add(buttonCLose_UDV);
            Controls.Add(labelInfo_UDV);
            Controls.Add(pictureBox_UDV);
            MaximumSize = new Size(561, 264);
            MinimumSize = new Size(561, 264);
            Name = "FormAbout_UDV";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBox_UDV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox_UDV;
        private Label labelInfo_UDV;
        private Button buttonCLose_UDV;
    }
}