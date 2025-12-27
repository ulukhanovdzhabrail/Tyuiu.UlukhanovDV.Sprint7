namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormGuide_UDV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide_UDV));
            label1 = new Label();
            buttonClose_UDV = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 9);
            label1.Name = "label1";
            label1.Size = new Size(1033, 570);
            label1.TabIndex = 0;
            label1.Text = resources.GetString("label1.Text");
            // 
            // buttonClose_UDV
            // 
            buttonClose_UDV.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_UDV.Cursor = Cursors.Hand;
            buttonClose_UDV.Location = new Point(913, 582);
            buttonClose_UDV.Name = "buttonClose_UDV";
            buttonClose_UDV.Size = new Size(130, 23);
            buttonClose_UDV.TabIndex = 0;
            buttonClose_UDV.Text = "Ок";
            buttonClose_UDV.Click += buttonClose_UDV_Click;
            // 
            // FormGuide_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 613);
            Controls.Add(buttonClose_UDV);
            Controls.Add(label1);
            MaximumSize = new Size(1071, 652);
            MinimumSize = new Size(1071, 652);
            Name = "FormGuide_UDV";
            Text = "Краткое руководство";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonClose_UDV;
    }
}