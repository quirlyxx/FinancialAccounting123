using FinancialAccounting.BLL;
using FinancialAccounting.DAL;
using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;

namespace FinancialAccounting
{
    public partial class Form1 : Form
    {
        UserSettings? userSettings;
        IDataProvider sld;
        public Form1()
        {
            InitializeComponent();
            this.Init();
            this.FillTableIn();
            this.FillTableOut();
            this.SetCaption();

            // Підписка на події редагування для обох таблиць
            this.dgrv_in.CellEndEdit += new DataGridViewCellEventHandler(this.dgrv_in_CellEndEdit);
            this.dgrv_out.CellEndEdit += new DataGridViewCellEventHandler(this.dgrv_out_CellEndEdit);
        }

        private void Init()
        {
            userSettings = Settings.LoadSetting();
            if (userSettings == null)
            {
                userSettings = new UserSettings("database.json");
                Settings.SaveSetting(userSettings);
            }
            sld = userSettings.GetDataProvider();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Finance finance = new Finance()
            {
                Id = Guid.NewGuid(),
                Description = txt_in_comment.Text,
                Amount = Convert.ToDecimal(txt_in_suma.Text),
                Date = dateTimePicker1.Value,
                Type = true
            };
            if (finance.Amount > 0)
            {
                sld.SaveData(finance);
                FillTableIn();
            }
            else
            {
                MessageBox.Show("Сума повинна бути більшою за 0", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        //Заповнення таблиці доходів
        private void FillTableIn()
        {
            dgrv_in.Rows.Clear();
            List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dgrv_in.Rows.Add();
                dgrv_in.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dgrv_in.Rows[i].Cells["Description"].Value = finance.Description;
                dgrv_in.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dgrv_in.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
        }
        //Заповнення таблиці видатків
        private void FillTableOut()
        {
            List<Finance>? finances = sld.LoadData(false);
            dgrv_out.Rows.Clear();
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dgrv_out.Rows.Add();
                dgrv_out.Rows[i].Cells["IdOut"].Value = finance.Id.ToString();
                dgrv_out.Rows[i].Cells["DescriptionOut"].Value = finance.Description;
                dgrv_out.Rows[i].Cells["AmountOut"].Value = finance.Amount.ToString();
                dgrv_out.Rows[i].Cells["DateOut"].Value = finance.Date.ToString();
                i++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FillTableIn();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int currentRowIndex = dgrv_in.CurrentCell.RowIndex;
            if (currentRowIndex >= 0)
            {
                Guid? Id = Guid.Parse(dgrv_in.Rows[currentRowIndex].Cells["Id"].Value.ToString());
                if (Id == null)
                {
                    return;
                }
                DialogResult result = MessageBox.Show("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    sld.Delete(Id);
                    FillTableIn();
                }
            }

        }

        private void btn_out_add_Click(object sender, EventArgs e)
        {
            Finance finance = new Finance()
            {
                Id = Guid.NewGuid(),
                Description = txt_out_coment.Text,
                Amount = Convert.ToDecimal(txt_out_suma.Text),
                Date = dateTimePicker2.Value,
                Type = false
            };
            if (finance.Amount > 0)
            {
                sld.SaveData(finance);
                FillTableOut();
            }
            else
            {
                MessageBox.Show("Сума повинна бути більшою за 0", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btn_out_refresh_Click(object sender, EventArgs e)
        {
            FillTableOut();
        }

        private void btn_out_delete_Click(object sender, EventArgs e)
        {
            int currentRowIndex = dgrv_out.CurrentCell.RowIndex;
            if (currentRowIndex >= 0)
            {
                Guid Id = Guid.Parse(dgrv_out.Rows[currentRowIndex].Cells["IdOut"].Value.ToString());
                DialogResult result = MessageBox.Show("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    sld.Delete(Id);
                    FillTableOut();
                }
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Ви дійсно хочете вийти?", "Підтвердження виходу", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
               Application.Exit();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
            //DialogResult result = MessageBox.Show("Ви дійсно хочете вийти?", "Підтвердження виходу", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            //if (result != DialogResult.Yes)
            //{
            //    e.Cancel = true;
            //}
        }
        //OpenFileDialog
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDilog = new OpenFileDialog();
            openFileDilog.Filter = "JSON files (*.json)|*.json|XML file (*.xml)|*.xml|TXT file (*.txt)|*.txt";
            if (openFileDilog.ShowDialog() == DialogResult.OK)
            {
                sld.FilePath = openFileDilog.FileName;
                userSettings.DatabasePath = sld.FilePath;
                Settings.SaveSetting(userSettings);
                sld = userSettings.GetDataProvider();
                this.SetCaption();
                FillTableIn();
                FillTableOut();
            }
        }
        //SaveFileDialog
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "JSON files (*.json)|*.json|XML file (*.xml)|*.xml|TXT file (*.txt)|*.txt";
            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                sld.FilePath = saveFile.FileName;
                userSettings.DatabasePath = sld.FilePath;
                Settings.SaveSetting(userSettings);
                sld = userSettings.GetDataProvider();
                this.SetCaption();
                FillTableIn();
                FillTableOut();
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportInFrm reportIn = new ReportInFrm(sld);
            reportIn.ShowDialog();
        }
        private void SetCaption()
        {
            this.Text = "Персональний облік фінансів - " + sld.FilePath;
        }
        private bool ValidateDate(DateTime date, out string errorMessage)
        {
            errorMessage = string.Empty;


            if (date > DateTime.Now)
            {
                errorMessage = "Дата не може бути з майбутнього";
                return false;
            }

            if (date.Year < 2000)
            {
                errorMessage = "Дата занадто стара";
                return false;
            }

            return true;
        }

        private void dgrv_in_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            DataGridViewRow row = dgrv_in.Rows[e.RowIndex];


            if (e.ColumnIndex == dgrv_in.Columns["Date"].Index)
            {

                if (!DateTime.TryParse(row.Cells["Date"].Value?.ToString(), out DateTime date))
                {
                    MessageBox.Show("Некоректна дата", "Помилка");
                    FillTableIn();
                    return;
                }


                if (!ValidateDate(date, out string errorMessage))
                {
                    MessageBox.Show(errorMessage, "Помилка");
                    FillTableIn();
                    return;
                }
            }


            if (e.ColumnIndex == dgrv_in.Columns["Amount"].Index)
            {
                if (!decimal.TryParse(row.Cells["Amount"].Value?.ToString(), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Сума повинна бути числом більшим за 0", "Помилка");
                    FillTableIn();
                    return;
                }
            }


            List<Finance>? finances = HelperApp.GetFinancesFromTable(dgrv_in, true, "Id", "Description", "Amount", "Date");
            HelperApp.ClearFile(sld.FilePath);
            sld.SaveData(finances);
        }

        private void dgrv_out_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgrv_out.Rows[e.RowIndex];

            if (e.ColumnIndex == dgrv_out.Columns["DateOut"].Index)
            {
                if (!DateTime.TryParse(row.Cells["DateOut"].Value?.ToString(), out DateTime date))
                {
                    MessageBox.Show("Некоректна дата", "Помилка");
                    FillTableOut();
                    return;
                }

                if (!ValidateDate(date, out string errorMessage))
                {
                    MessageBox.Show(errorMessage, "Помилка");
                    FillTableOut();
                    return;
                }
            }

            if (e.ColumnIndex == dgrv_out.Columns["AmountOut"].Index)
            {
                if (!decimal.TryParse(row.Cells["AmountOut"].Value?.ToString(), out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Сума повинна бути числом більшим за 0", "Помилка");
                    FillTableOut();
                    return;
                }
            }

            try
            {
                List<Finance>? finances = HelperApp.GetFinancesFromTable(dgrv_out, false, "IdOut", "DescriptionOut", "AmountOut", "DateOut");
                if (finances == null)
                {
                    FillTableOut();
                    return;
                }

                HelperApp.ClearFile(sld.FilePath);
                sld.SaveData(finances);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при оновленні даних: {ex.Message}", "Помилка");
                FillTableOut();
            }
        }




    }
}
