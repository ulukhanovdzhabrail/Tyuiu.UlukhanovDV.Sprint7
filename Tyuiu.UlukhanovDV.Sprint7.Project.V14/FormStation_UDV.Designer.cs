namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormStation_UDV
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
            dataGridViewStation_UDV = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStation_UDV).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewStation_UDV
            // 
            dataGridViewStation_UDV.AllowUserToAddRows = false;
            dataGridViewStation_UDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStation_UDV.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4, Column5 });
            dataGridViewStation_UDV.Dock = DockStyle.Fill;
            dataGridViewStation_UDV.Location = new Point(0, 0);
            dataGridViewStation_UDV.Name = "dataGridViewStation_UDV";
            dataGridViewStation_UDV.ReadOnly = true;
            dataGridViewStation_UDV.RowHeadersVisible = false;
            dataGridViewStation_UDV.Size = new Size(784, 178);
            dataGridViewStation_UDV.TabIndex = 0;
            dataGridViewStation_UDV.CellContentClick += dataGridViewStation_UDV_CellContentClick;
            // 
            // Column2
            // 
            Column2.HeaderText = "Остановка";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Маршрут";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Тип остановки";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Примечание";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Остановка";
            Column1.Name = "Column1";
            // 
            // FormStation_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 178);
            Controls.Add(dataGridViewStation_UDV);
            MaximumSize = new Size(800, 217);
            MinimumSize = new Size(800, 217);
            Name = "FormStation_UDV";
            Text = "Остановки";
            ((System.ComponentModel.ISupportInitialize)dataGridViewStation_UDV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewStation_UDV;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}