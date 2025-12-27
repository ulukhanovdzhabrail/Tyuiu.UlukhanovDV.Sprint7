namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormGrafic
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
            formsPlot_UDV = new ScottPlot.WinForms.FormsPlot();
            button_UDV = new Button();
            SuspendLayout();
            // 
            // formsPlot_UDV
            // 
            formsPlot_UDV.DisplayScale = 1F;
            formsPlot_UDV.Dock = DockStyle.Top;
            formsPlot_UDV.Location = new Point(0, 0);
            formsPlot_UDV.Name = "formsPlot_UDV";
            formsPlot_UDV.Size = new Size(655, 201);
            formsPlot_UDV.TabIndex = 0;
            formsPlot_UDV.Load += formsPlot_UDV_Load;
            // 
            // button_UDV
            // 
            button_UDV.Location = new Point(485, 270);
            button_UDV.Name = "button_UDV";
            button_UDV.Size = new Size(158, 30);
            button_UDV.TabIndex = 1;
            button_UDV.Text = "Нарисовать";
            button_UDV.UseVisualStyleBackColor = true;
            button_UDV.Click += button_UDV_Click;
            // 
            // FormGrafic
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(655, 312);
            Controls.Add(button_UDV);
            Controls.Add(formsPlot_UDV);
            MaximumSize = new Size(671, 351);
            MinimumSize = new Size(671, 351);
            Name = "FormGrafic";
            Text = "График";
            ResumeLayout(false);
        }

        #endregion

        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private ScottPlot.WinForms.FormsPlot formsPlot_UDV;
        private Button button_UDV;
    }
}