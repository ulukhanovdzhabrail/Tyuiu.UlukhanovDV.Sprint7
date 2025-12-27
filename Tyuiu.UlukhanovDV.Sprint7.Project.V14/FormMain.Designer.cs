namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    partial class FormMain_UDV
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_UDV));
            panelTopName_UDV = new Panel();
            buttonGuide_UDV = new Button();
            labelName_UDV = new Label();
            panelButton_UDV = new Panel();
            buttonMarshrut_UDV = new Button();
            buttonStation_UDV = new Button();
            tableLayoutPanelFund_UDV = new TableLayoutPanel();
            buttonClose_UDV = new Button();
            groupBoxLocation_UDV = new GroupBox();
            textBoxMarshrut_UDV = new TextBox();
            buttonSearch_UDV = new Button();
            buttonHelp_UDV = new Button();
            groupBoxResMarshrute_UDV = new GroupBox();
            textBoxRes_UDV = new TextBox();
            buttonSave_UDV = new Button();
            buttonOpenFile_UDV = new Button();
            buttonGrafic_UDV = new Button();
            buttonStat_UDV = new Button();
            buttonTransport_UDV = new Button();
            panelButton_UDVV = new Panel();
            toolTip_UDV = new ToolTip(components);
            saveFileDialog_UDV = new SaveFileDialog();
            openFileDialog_UDV = new OpenFileDialog();
            panelTopName_UDV.SuspendLayout();
            panelButton_UDV.SuspendLayout();
            tableLayoutPanelFund_UDV.SuspendLayout();
            groupBoxLocation_UDV.SuspendLayout();
            groupBoxResMarshrute_UDV.SuspendLayout();
            SuspendLayout();
            // 
            // panelTopName_UDV
            // 
            panelTopName_UDV.BackColor = Color.Transparent;
            panelTopName_UDV.Controls.Add(buttonGuide_UDV);
            panelTopName_UDV.Controls.Add(labelName_UDV);
            panelTopName_UDV.Dock = DockStyle.Top;
            panelTopName_UDV.Location = new Point(0, 0);
            panelTopName_UDV.Name = "panelTopName_UDV";
            panelTopName_UDV.Size = new Size(864, 43);
            panelTopName_UDV.TabIndex = 0;
            panelTopName_UDV.Paint += panelTopName_UDV_Paint;
            // 
            // buttonGuide_UDV
            // 
            buttonGuide_UDV.Anchor = AnchorStyles.Top;
            buttonGuide_UDV.Cursor = Cursors.Hand;
            buttonGuide_UDV.Image = (Image)resources.GetObject("buttonGuide_UDV.Image");
            buttonGuide_UDV.Location = new Point(586, 3);
            buttonGuide_UDV.Name = "buttonGuide_UDV";
            buttonGuide_UDV.Size = new Size(39, 34);
            buttonGuide_UDV.TabIndex = 1;
            toolTip_UDV.SetToolTip(buttonGuide_UDV, "Руководство пользователя");
            buttonGuide_UDV.UseVisualStyleBackColor = true;
            buttonGuide_UDV.Click += buttonGuide_UDV_Click;
            // 
            // labelName_UDV
            // 
            labelName_UDV.Anchor = AnchorStyles.None;
            labelName_UDV.AutoSize = true;
            labelName_UDV.BackColor = Color.Transparent;
            labelName_UDV.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelName_UDV.ForeColor = Color.Yellow;
            labelName_UDV.Location = new Point(277, 0);
            labelName_UDV.Name = "labelName_UDV";
            labelName_UDV.RightToLeft = RightToLeft.No;
            labelName_UDV.Size = new Size(303, 37);
            labelName_UDV.TabIndex = 0;
            labelName_UDV.Text = "Городской транспорт";
            labelName_UDV.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelButton_UDV
            // 
            panelButton_UDV.BackColor = Color.Transparent;
            panelButton_UDV.Controls.Add(buttonMarshrut_UDV);
            panelButton_UDV.Controls.Add(buttonStation_UDV);
            panelButton_UDV.Controls.Add(tableLayoutPanelFund_UDV);
            panelButton_UDV.Controls.Add(buttonTransport_UDV);
            panelButton_UDV.Controls.Add(panelButton_UDVV);
            panelButton_UDV.Dock = DockStyle.Fill;
            panelButton_UDV.Location = new Point(0, 43);
            panelButton_UDV.Name = "panelButton_UDV";
            panelButton_UDV.Size = new Size(864, 399);
            panelButton_UDV.TabIndex = 1;
            // 
            // buttonMarshrut_UDV
            // 
            buttonMarshrut_UDV.Anchor = AnchorStyles.Top;
            buttonMarshrut_UDV.BackColor = Color.FromArgb(27, 52, 83);
            buttonMarshrut_UDV.Cursor = Cursors.Hand;
            buttonMarshrut_UDV.FlatAppearance.BorderSize = 0;
            buttonMarshrut_UDV.FlatStyle = FlatStyle.Flat;
            buttonMarshrut_UDV.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonMarshrut_UDV.ForeColor = Color.Yellow;
            buttonMarshrut_UDV.Location = new Point(96, 16);
            buttonMarshrut_UDV.Name = "buttonMarshrut_UDV";
            buttonMarshrut_UDV.Size = new Size(124, 49);
            buttonMarshrut_UDV.TabIndex = 0;
            buttonMarshrut_UDV.Text = "Маршруты";
            toolTip_UDV.SetToolTip(buttonMarshrut_UDV, "Просмотр маршрутов");
            buttonMarshrut_UDV.UseVisualStyleBackColor = false;
            buttonMarshrut_UDV.Click += buttonMarshrut_UDV_Click;
            // 
            // buttonStation_UDV
            // 
            buttonStation_UDV.Anchor = AnchorStyles.Top;
            buttonStation_UDV.BackColor = Color.FromArgb(27, 52, 83);
            buttonStation_UDV.Cursor = Cursors.Hand;
            buttonStation_UDV.FlatAppearance.BorderSize = 0;
            buttonStation_UDV.FlatStyle = FlatStyle.Flat;
            buttonStation_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonStation_UDV.ForeColor = Color.Yellow;
            buttonStation_UDV.Location = new Point(664, 17);
            buttonStation_UDV.Name = "buttonStation_UDV";
            buttonStation_UDV.Size = new Size(124, 49);
            buttonStation_UDV.TabIndex = 4;
            buttonStation_UDV.Text = "Остановки";
            toolTip_UDV.SetToolTip(buttonStation_UDV, "Информация об остановках");
            buttonStation_UDV.UseVisualStyleBackColor = false;
            buttonStation_UDV.Click += buttonStation_UDV_Click;
            // 
            // tableLayoutPanelFund_UDV
            // 
            tableLayoutPanelFund_UDV.ColumnCount = 3;
            tableLayoutPanelFund_UDV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.600666F));
            tableLayoutPanelFund_UDV.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.399334F));
            tableLayoutPanelFund_UDV.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 238F));
            tableLayoutPanelFund_UDV.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205F));
            tableLayoutPanelFund_UDV.Controls.Add(buttonClose_UDV, 3, 4);
            tableLayoutPanelFund_UDV.Controls.Add(groupBoxLocation_UDV, 0, 0);
            tableLayoutPanelFund_UDV.Controls.Add(buttonSearch_UDV, 0, 1);
            tableLayoutPanelFund_UDV.Controls.Add(buttonHelp_UDV, 0, 4);
            tableLayoutPanelFund_UDV.Controls.Add(groupBoxResMarshrute_UDV, 1, 0);
            tableLayoutPanelFund_UDV.Controls.Add(buttonSave_UDV, 1, 1);
            tableLayoutPanelFund_UDV.Controls.Add(buttonOpenFile_UDV, 0, 3);
            tableLayoutPanelFund_UDV.Controls.Add(buttonGrafic_UDV, 2, 1);
            tableLayoutPanelFund_UDV.Controls.Add(buttonStat_UDV, 2, 3);
            tableLayoutPanelFund_UDV.Dock = DockStyle.Fill;
            tableLayoutPanelFund_UDV.Location = new Point(0, 94);
            tableLayoutPanelFund_UDV.Name = "tableLayoutPanelFund_UDV";
            tableLayoutPanelFund_UDV.RowCount = 2;
            tableLayoutPanelFund_UDV.RowStyles.Add(new RowStyle(SizeType.Percent, 80.89888F));
            tableLayoutPanelFund_UDV.RowStyles.Add(new RowStyle(SizeType.Percent, 19.1011238F));
            tableLayoutPanelFund_UDV.RowStyles.Add(new RowStyle(SizeType.Absolute, 13F));
            tableLayoutPanelFund_UDV.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableLayoutPanelFund_UDV.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanelFund_UDV.Size = new Size(864, 305);
            tableLayoutPanelFund_UDV.TabIndex = 1;
            // 
            // buttonClose_UDV
            // 
            buttonClose_UDV.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonClose_UDV.BackColor = Color.Transparent;
            buttonClose_UDV.Cursor = Cursors.Hand;
            buttonClose_UDV.FlatStyle = FlatStyle.Flat;
            buttonClose_UDV.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonClose_UDV.ForeColor = SystemColors.ButtonHighlight;
            buttonClose_UDV.Location = new Point(750, 277);
            buttonClose_UDV.Name = "buttonClose_UDV";
            buttonClose_UDV.Size = new Size(111, 25);
            buttonClose_UDV.TabIndex = 0;
            buttonClose_UDV.Text = "Закрыть";
            toolTip_UDV.SetToolTip(buttonClose_UDV, "Выйти из приложения");
            buttonClose_UDV.UseVisualStyleBackColor = false;
            buttonClose_UDV.Click += buttonClose_UDV_Click;
            // 
            // groupBoxLocation_UDV
            // 
            groupBoxLocation_UDV.BackColor = Color.Transparent;
            groupBoxLocation_UDV.Controls.Add(textBoxMarshrut_UDV);
            groupBoxLocation_UDV.Dock = DockStyle.Fill;
            groupBoxLocation_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            groupBoxLocation_UDV.ForeColor = Color.Yellow;
            groupBoxLocation_UDV.Location = new Point(3, 3);
            groupBoxLocation_UDV.MaximumSize = new Size(350, 150);
            groupBoxLocation_UDV.Name = "groupBoxLocation_UDV";
            groupBoxLocation_UDV.Size = new Size(241, 150);
            groupBoxLocation_UDV.TabIndex = 1;
            groupBoxLocation_UDV.TabStop = false;
            groupBoxLocation_UDV.Text = "Укажите номер маршрута";
            // 
            // textBoxMarshrut_UDV
            // 
            textBoxMarshrut_UDV.Cursor = Cursors.Hand;
            textBoxMarshrut_UDV.Dock = DockStyle.Fill;
            textBoxMarshrut_UDV.Location = new Point(3, 23);
            textBoxMarshrut_UDV.MaximumSize = new Size(350, 27);
            textBoxMarshrut_UDV.Name = "textBoxMarshrut_UDV";
            textBoxMarshrut_UDV.Size = new Size(235, 27);
            textBoxMarshrut_UDV.TabIndex = 0;
            toolTip_UDV.SetToolTip(textBoxMarshrut_UDV, "\r\n");
            // 
            // buttonSearch_UDV
            // 
            buttonSearch_UDV.BackColor = Color.FromArgb(24, 68, 95);
            buttonSearch_UDV.Cursor = Cursors.Hand;
            buttonSearch_UDV.Dock = DockStyle.Fill;
            buttonSearch_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSearch_UDV.ForeColor = Color.Yellow;
            buttonSearch_UDV.Location = new Point(3, 167);
            buttonSearch_UDV.MaximumSize = new Size(231, 49);
            buttonSearch_UDV.MinimumSize = new Size(231, 49);
            buttonSearch_UDV.Name = "buttonSearch_UDV";
            buttonSearch_UDV.Size = new Size(231, 49);
            buttonSearch_UDV.TabIndex = 2;
            buttonSearch_UDV.Text = "Поиск";
            toolTip_UDV.SetToolTip(buttonSearch_UDV, "Найти все  виды транспорта, проезжающие \r\nпо указанному маршруту, а также остановки\r\n\r\n");
            buttonSearch_UDV.UseVisualStyleBackColor = false;
            buttonSearch_UDV.Click += buttonSearch_UDV_Click;
            // 
            // buttonHelp_UDV
            // 
            buttonHelp_UDV.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonHelp_UDV.Cursor = Cursors.Hand;
            buttonHelp_UDV.FlatStyle = FlatStyle.Flat;
            buttonHelp_UDV.ForeColor = SystemColors.ButtonHighlight;
            buttonHelp_UDV.Location = new Point(3, 277);
            buttonHelp_UDV.Name = "buttonHelp_UDV";
            buttonHelp_UDV.Size = new Size(142, 25);
            buttonHelp_UDV.TabIndex = 3;
            buttonHelp_UDV.Text = "О программе";
            toolTip_UDV.SetToolTip(buttonHelp_UDV, "О программе");
            buttonHelp_UDV.UseVisualStyleBackColor = true;
            buttonHelp_UDV.Click += buttonHelp_UDV_Click;
            // 
            // groupBoxResMarshrute_UDV
            // 
            groupBoxResMarshrute_UDV.Controls.Add(textBoxRes_UDV);
            groupBoxResMarshrute_UDV.Dock = DockStyle.Fill;
            groupBoxResMarshrute_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            groupBoxResMarshrute_UDV.ForeColor = Color.Yellow;
            groupBoxResMarshrute_UDV.Location = new Point(250, 3);
            groupBoxResMarshrute_UDV.MaximumSize = new Size(400, 150);
            groupBoxResMarshrute_UDV.MinimumSize = new Size(357, 48);
            groupBoxResMarshrute_UDV.Name = "groupBoxResMarshrute_UDV";
            groupBoxResMarshrute_UDV.Size = new Size(372, 150);
            groupBoxResMarshrute_UDV.TabIndex = 4;
            groupBoxResMarshrute_UDV.TabStop = false;
            groupBoxResMarshrute_UDV.Text = "Результат";
            // 
            // textBoxRes_UDV
            // 
            textBoxRes_UDV.Cursor = Cursors.IBeam;
            textBoxRes_UDV.Dock = DockStyle.Fill;
            textBoxRes_UDV.Location = new Point(3, 23);
            textBoxRes_UDV.Multiline = true;
            textBoxRes_UDV.Name = "textBoxRes_UDV";
            textBoxRes_UDV.ReadOnly = true;
            textBoxRes_UDV.Size = new Size(366, 124);
            textBoxRes_UDV.TabIndex = 0;
            // 
            // buttonSave_UDV
            // 
            buttonSave_UDV.Anchor = AnchorStyles.None;
            buttonSave_UDV.BackColor = Color.FromArgb(24, 68, 95);
            buttonSave_UDV.Cursor = Cursors.Hand;
            buttonSave_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSave_UDV.ForeColor = Color.Yellow;
            buttonSave_UDV.Location = new Point(320, 167);
            buttonSave_UDV.MaximumSize = new Size(231, 49);
            buttonSave_UDV.MinimumSize = new Size(231, 49);
            buttonSave_UDV.Name = "buttonSave_UDV";
            buttonSave_UDV.Size = new Size(231, 49);
            buttonSave_UDV.TabIndex = 7;
            buttonSave_UDV.Text = "Сохранить";
            toolTip_UDV.SetToolTip(buttonSave_UDV, "Сохранить маршрут в файл\r\n");
            buttonSave_UDV.UseVisualStyleBackColor = false;
            buttonSave_UDV.Click += buttonSave_UDV_Click;
            // 
            // buttonOpenFile_UDV
            // 
            buttonOpenFile_UDV.BackColor = Color.FromArgb(24, 68, 95);
            buttonOpenFile_UDV.Cursor = Cursors.Hand;
            buttonOpenFile_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonOpenFile_UDV.ForeColor = Color.Yellow;
            buttonOpenFile_UDV.Location = new Point(3, 218);
            buttonOpenFile_UDV.MaximumSize = new Size(231, 49);
            buttonOpenFile_UDV.MinimumSize = new Size(231, 49);
            buttonOpenFile_UDV.Name = "buttonOpenFile_UDV";
            buttonOpenFile_UDV.Size = new Size(231, 49);
            buttonOpenFile_UDV.TabIndex = 8;
            buttonOpenFile_UDV.Text = "Открыть файл";
            toolTip_UDV.SetToolTip(buttonOpenFile_UDV, "Открыть файл");
            buttonOpenFile_UDV.UseVisualStyleBackColor = false;
            buttonOpenFile_UDV.Click += buttonOpenFile_UDV_Click;
            // 
            // buttonGrafic_UDV
            // 
            buttonGrafic_UDV.Anchor = AnchorStyles.None;
            buttonGrafic_UDV.BackColor = Color.FromArgb(24, 68, 95);
            buttonGrafic_UDV.Cursor = Cursors.Hand;
            buttonGrafic_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonGrafic_UDV.ForeColor = Color.Yellow;
            buttonGrafic_UDV.Location = new Point(629, 167);
            buttonGrafic_UDV.MaximumSize = new Size(231, 49);
            buttonGrafic_UDV.MinimumSize = new Size(231, 49);
            buttonGrafic_UDV.Name = "buttonGrafic_UDV";
            buttonGrafic_UDV.Size = new Size(231, 49);
            buttonGrafic_UDV.TabIndex = 6;
            buttonGrafic_UDV.Text = "График изменения цен";
            toolTip_UDV.SetToolTip(buttonGrafic_UDV, "График колебания цены за опрделенный период\r\n\r\n\r\n");
            buttonGrafic_UDV.UseVisualStyleBackColor = false;
            buttonGrafic_UDV.Click += buttonGrafic_UDV_Click;
            // 
            // buttonStat_UDV
            // 
            buttonStat_UDV.Anchor = AnchorStyles.None;
            buttonStat_UDV.BackColor = Color.FromArgb(24, 68, 95);
            buttonStat_UDV.Cursor = Cursors.Hand;
            buttonStat_UDV.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonStat_UDV.ForeColor = Color.Yellow;
            buttonStat_UDV.Location = new Point(629, 218);
            buttonStat_UDV.MaximumSize = new Size(231, 49);
            buttonStat_UDV.MinimumSize = new Size(231, 49);
            buttonStat_UDV.Name = "buttonStat_UDV";
            buttonStat_UDV.Size = new Size(231, 49);
            buttonStat_UDV.TabIndex = 9;
            buttonStat_UDV.Text = "Статистика";
            toolTip_UDV.SetToolTip(buttonStat_UDV, "Общая статистика");
            buttonStat_UDV.UseVisualStyleBackColor = false;
            buttonStat_UDV.Click += buttonStat_UDV_Click;
            // 
            // buttonTransport_UDV
            // 
            buttonTransport_UDV.Anchor = AnchorStyles.Top;
            buttonTransport_UDV.BackColor = Color.FromArgb(27, 52, 83);
            buttonTransport_UDV.Cursor = Cursors.Hand;
            buttonTransport_UDV.FlatAppearance.BorderSize = 0;
            buttonTransport_UDV.FlatStyle = FlatStyle.Flat;
            buttonTransport_UDV.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonTransport_UDV.ForeColor = Color.Yellow;
            buttonTransport_UDV.Location = new Point(371, 16);
            buttonTransport_UDV.Name = "buttonTransport_UDV";
            buttonTransport_UDV.Size = new Size(124, 49);
            buttonTransport_UDV.TabIndex = 3;
            buttonTransport_UDV.Text = "Транспорт";
            toolTip_UDV.SetToolTip(buttonTransport_UDV, "Виды транспорта");
            buttonTransport_UDV.UseVisualStyleBackColor = false;
            buttonTransport_UDV.Click += buttonTransport_UDV_Click;
            // 
            // panelButton_UDVV
            // 
            panelButton_UDVV.Dock = DockStyle.Top;
            panelButton_UDVV.Location = new Point(0, 0);
            panelButton_UDVV.Name = "panelButton_UDVV";
            panelButton_UDVV.Size = new Size(864, 94);
            panelButton_UDVV.TabIndex = 5;
            // 
            // openFileDialog_UDV
            // 
            openFileDialog_UDV.FileName = "openFileDialog1";
            // 
            // FormMain_UDV
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 68, 95);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(864, 442);
            Controls.Add(panelButton_UDV);
            Controls.Add(panelTopName_UDV);
            MinimumSize = new Size(880, 481);
            Name = "FormMain_UDV";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главное меню";
            panelTopName_UDV.ResumeLayout(false);
            panelTopName_UDV.PerformLayout();
            panelButton_UDV.ResumeLayout(false);
            tableLayoutPanelFund_UDV.ResumeLayout(false);
            groupBoxLocation_UDV.ResumeLayout(false);
            groupBoxLocation_UDV.PerformLayout();
            groupBoxResMarshrute_UDV.ResumeLayout(false);
            groupBoxResMarshrute_UDV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopName_UDV;
        private Panel panelButton_UDV;
        private Button buttonMarshrut_UDV;
        private Button buttonTransport_UDV;
        private Button buttonStation_UDV;
        private ToolTip toolTip_UDV;
        private TableLayoutPanel tableLayoutPanelFund_UDV;
        private Button buttonClose_UDV;
        private GroupBox groupBoxLocation_UDV;
        private TextBox textBoxMarshrut_UDV;
        private Button buttonSearch_UDV;
        private Button buttonHelp_UDV;
        private Panel panelButton_UDVV;
        private Label labelName_UDV;
        private Button buttonGuide_UDV;
        private GroupBox groupBoxResMarshrute_UDV;
        private TextBox textBoxRes_UDV;
        private Button buttonGrafic_UDV;
        private Button buttonSave_UDV;
        private SaveFileDialog saveFileDialog_UDV;
        private Button buttonOpenFile_UDV;
        private OpenFileDialog openFileDialog_UDV;
        private Button buttonStat_UDV;
    }
}
