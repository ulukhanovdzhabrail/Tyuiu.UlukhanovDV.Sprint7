using Tyuiu.UlukhanovDV.Sprint7.Project.V14.Lib;
namespace Tyuiu.UlukhanovDV.Sprint7.Project.V14
{
    public partial class FormMain_UDV : System.Windows.Forms.Form
    {
        public FormMain_UDV()
        {
            InitializeComponent();
        }
        string openFilePath;
        static string OpenFilePath;
        DataService ds = new DataService();
        private void panelTopName_UDV_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonGuide_UDV_Click(object sender, EventArgs e)
        {
            FormGuide_UDV formGuide = new FormGuide_UDV();
            formGuide.ShowDialog();
        }

        private void buttonHelp_UDV_Click(object sender, EventArgs e)
        {
            FormAbout_UDV formAbout = new FormAbout_UDV();
            formAbout.ShowDialog();
        }

        private void buttonClose_UDV_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonTransport_UDV_Click(object sender, EventArgs e)
        {
            FormTransport_UDV formTransport = new FormTransport_UDV();
            formTransport.ShowDialog();
        }

        private void buttonStation_UDV_Click(object sender, EventArgs e)
        {
            FormStation_UDV formStation = new FormStation_UDV();
            formStation.ShowDialog();
        }

        private void buttonMarshrut_UDV_Click(object sender, EventArgs e)
        {
            FormMarshrut_UDV formMarshrut = new FormMarshrut_UDV();
            formMarshrut.ShowDialog();
        }

        private void buttonSearch_UDV_Click(object sender, EventArgs e)
        {

            try
            {
                string marshrutNumber = textBoxMarshrut_UDV.Text.Trim();

                if (string.IsNullOrWhiteSpace(marshrutNumber))
                {
                    MessageBox.Show("Введите номер маршрута", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                if (!int.TryParse(marshrutNumber, out int routeNumber))
                {
                    MessageBox.Show("Номер маршрута должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int[] validnumbers = { 1, 5, 12, 24, 101 };
                if (!validnumbers.Contains(routeNumber))
                {
                    MessageBox.Show("Номер маршрута должен быть 1, 5, 12, 24, 101", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            string nmarshrute = textBoxMarshrut_UDV.Text.Trim();
            string result = ds.SearchMarchrute(nmarshrute);
            textBoxRes_UDV.Text = result;

        }

        private void buttonSave_UDV_Click(object sender, EventArgs e)
        {
            saveFileDialog_UDV.FileName = "OutputFileData.txt";
            saveFileDialog_UDV.ShowDialog();
            string path = saveFileDialog_UDV.FileName;
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            if (fileExists)
            {
                File.Delete(path);
            }
            File.AppendAllText(path, Convert.ToString(textBoxRes_UDV.Text) + Environment.NewLine);
        }

        private void buttonOpenFile_UDV_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string openFilePath = openFileDialog.FileName;

                string file = File.ReadAllText(openFilePath);
                string[] numbers = file.Split(new char[] { ' ' });
                foreach (string number in numbers)
                {
                    if (number == "1" || number == "5" || number == "12" || number == "24" || number == "101")
                    {
                        textBoxMarshrut_UDV.Text = number;
                    }
                }
            }
        }

        private void buttonGrafic_UDV_Click(object sender, EventArgs e)
        {
            FormGrafic formGrafic = new FormGrafic();
            formGrafic.ShowDialog();
        }

        private void buttonStat_UDV_Click(object sender, EventArgs e)
        {
            FormStatistic_UDV formStatistic = new FormStatistic_UDV();
            formStatistic.ShowDialog();
        }
    }
}
