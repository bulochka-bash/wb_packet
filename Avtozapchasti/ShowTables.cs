using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;

namespace Avtozapchasti
{
    public partial class ShowTables : Form
    {
        int selectedRowIndex;
        string selectedTable;

        DB db = new DB();
        SqlDataAdapter adapter = new SqlDataAdapter();
        System.Data.DataTable dtable = new System.Data.DataTable();
        string idColumnName;

        int i = 0;

        List<string> rowList = new List<string>();
        bool allowTabChange = false;
        public ShowTables()
        {
            InitializeComponent();
        }
        public void SetUserName(string name, string dolj)
        {
            UserNameLabel.Text = "Здравствуйте " + dolj + "," + name;
        }

        public void Level(int level)
        {

            switch (level)
            {
                case 0:
                    редактированиеДанныхToolStripMenuItem.Enabled = false;
                    break;
                case 1:
                    сотрудникиToolStripMenuItem.Enabled = false;
                    заказыToolStripMenuItem.Enabled = false;
                    клиентыToolStripMenuItem.Enabled = false;
                    tabControl1.TabPages.RemoveAt(0);
                    tabControl1.TabPages.RemoveAt(1);
                    tabControl1.TabPages.RemoveAt(1);
                    break;
            }

        }

        private void ShowSelectedTable(object sender, EventArgs e)
        {
            var clickedTable = (ToolStripMenuItem)sender;
            selectedTable = clickedTable.Text;
            SqlCommand command = new SqlCommand($"Select * From {selectedTable}", db.GetConnection());
            adapter.SelectCommand = command;
            dtable.Rows.Clear();
            dtable.Columns.Clear();
            adapter.Fill(dtable);
            db.OpenConnection();
            this.dataGridView1.DataSource = dtable;
            db.CloseConnection();
            idColumnName = dataGridView1.Columns[0].Name;
            ChangeTabPage();

        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTable == "Сотрудники")
                {
                    SqlCommand command = new SqlCommand(
    "INSERT INTO Сотрудники (Фамилия, Имя, Отчество, Телефон, Зарплата,Должность, Email, Логин, Пароль) " +
    "VALUES (@Фамилия, @Имя, @Отчество, @Телефон, @Зарплата,@Должность, @Почта, @Логин, @Пароль)", db.GetConnection());

                    command.Parameters.Add("@Фамилия", SqlDbType.NVarChar).Value = Convert.ToString(empLastName.Text);
                    command.Parameters.Add("@Имя", SqlDbType.NVarChar).Value = Convert.ToString(empName.Text);
                    command.Parameters.Add("@Отчество", SqlDbType.NVarChar).Value = Convert.ToString(empFirstName.Text);
                    command.Parameters.Add("@Телефон", SqlDbType.NVarChar).Value = Convert.ToString(empPhone.Text);
                    command.Parameters.Add("@Зарплата", SqlDbType.Int).Value = Convert.ToInt32(empSalary.Text);
                    command.Parameters.Add("@Должность", SqlDbType.NVarChar).Value = Convert.ToString(empDolj.Text);
                    command.Parameters.Add("@Почта", SqlDbType.NVarChar).Value = Convert.ToString(empEmail.Text);
                    command.Parameters.Add("@Логин", SqlDbType.NVarChar).Value = Convert.ToString(empLog.Text);
                    command.Parameters.Add("@Пароль", SqlDbType.NVarChar).Value = Convert.ToString(empPass.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Склад")
                {
                    SqlCommand command = new SqlCommand(
    "INSERT INTO Склад (ID_Запчасти, Количество, Цена) " +
    "VALUES (@ID_Запчасти, @Количество, @Цена)", db.GetConnection());

                    command.Parameters.Add("@ID_Запчасти", SqlDbType.Int).Value = Convert.ToInt32(skladZapchast.Text);
                    command.Parameters.Add("@Количество", SqlDbType.Int).Value = Convert.ToInt32(skladCount.Text);
                    command.Parameters.Add("@Цена", SqlDbType.Int).Value = Convert.ToInt32(skladCost.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Клиенты")
                {
                    SqlCommand command = new SqlCommand(
     "INSERT INTO Клиенты (Фамилия, Имя, Отчество, Телефон, Email, Логин, Пароль) " +
     "VALUES (@Фамилия, @Имя, @Отчество, @Телефон, @Email, @Логин, @Пароль)", db.GetConnection());

                    command.Parameters.Add("@Фамилия", SqlDbType.NVarChar).Value = Convert.ToString(klientLastName.Text);
                    command.Parameters.Add("@Имя", SqlDbType.NVarChar).Value = Convert.ToString(klientName.Text);
                    command.Parameters.Add("@Отчество", SqlDbType.NVarChar).Value = Convert.ToString(klientFirstName.Text);
                    command.Parameters.Add("@Телефон", SqlDbType.NVarChar).Value = Convert.ToString(klientPhone.Text);
                    command.Parameters.Add("@Email", SqlDbType.NVarChar).Value = Convert.ToString(klientEmail.Text);
                    command.Parameters.Add("@Логин", SqlDbType.NVarChar).Value = Convert.ToString(klientLogin.Text);
                    command.Parameters.Add("@Пароль", SqlDbType.NVarChar).Value = Convert.ToString(klientPassword.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Заказы")
                {
                    SqlCommand command = new SqlCommand(
    "INSERT INTO Заказы (ID_Запчасти, ID_Клиента, ID_Сотрудника, Сумма) " +
    "VALUES (@ID_Запчасти, @ID_Клиента, @ID_Сотрудника, @Сумма)", db.GetConnection());

                    command.Parameters.Add("@ID_Запчасти", SqlDbType.Int).Value = Convert.ToInt32(zakazZapchast.Text);
                    command.Parameters.Add("@ID_Клиента", SqlDbType.Int).Value = Convert.ToInt32(zakazKlient.Text);
                    command.Parameters.Add("@ID_Сотрудника", SqlDbType.Int).Value = Convert.ToInt32(zakazEmp.Text);
                    command.Parameters.Add("@Сумма", SqlDbType.Int).Value = Convert.ToInt32(zakazCost.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Запчасти")
                {
                    SqlCommand command = new SqlCommand(
    "INSERT INTO Запчасти (Название) " +
    "VALUES (@Название)", db.GetConnection());

                    command.Parameters.Add("@Название", SqlDbType.NVarChar).Value = Convert.ToString(zapchastiName.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedTable == "Сотрудники")
                {
                    SqlCommand command = new SqlCommand($"UPDATE Сотрудники SET Фамилия=@Фамилия, Имя=@Имя, Отчество=@Отчество, Телефон=@Телефон, Зарплата=@Зарплата,Должность=@Должность, Email=@Почта, Логин=@Логин, Пароль=@Пароль WHERE {idColumnName} = {selectedRowIndex.ToString()}", db.GetConnection());

                    command.Parameters.Add("@Фамилия", SqlDbType.NVarChar).Value = Convert.ToString(empLastName.Text);
                    command.Parameters.Add("@Имя", SqlDbType.NVarChar).Value = Convert.ToString(empName.Text);
                    command.Parameters.Add("@Отчество", SqlDbType.NVarChar).Value = Convert.ToString(empFirstName.Text);
                    command.Parameters.Add("@Телефон", SqlDbType.NVarChar).Value = Convert.ToString(empPhone.Text);
                    command.Parameters.Add("@Зарплата", SqlDbType.Int).Value = Convert.ToInt32(empSalary.Text);
                    command.Parameters.Add("@Должность", SqlDbType.NVarChar).Value = Convert.ToString(empDolj.Text);
                    command.Parameters.Add("@Почта", SqlDbType.NVarChar).Value = Convert.ToString(empEmail.Text);
                    command.Parameters.Add("@Логин", SqlDbType.NVarChar).Value = Convert.ToString(empLog.Text);
                    command.Parameters.Add("@Пароль", SqlDbType.NVarChar).Value = Convert.ToString(empPass.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Склад")
                {
                    SqlCommand command = new SqlCommand($"Update Склад Set ID_Запчасти=@ID_Запчасти, Количество=@Количество, Цена=@Цена WHERE {idColumnName} = {selectedRowIndex.ToString()} ", db.GetConnection());

                    command.Parameters.Add("@ID_Запчасти", SqlDbType.Int).Value = Convert.ToInt32(skladZapchast.Text);
                    command.Parameters.Add("@Количество", SqlDbType.Int).Value = Convert.ToInt32(skladCount.Text);
                    command.Parameters.Add("@Цена", SqlDbType.Int).Value = Convert.ToInt32(skladCost.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Клиенты")
                {
                    SqlCommand command = new SqlCommand($"Update Клиенты Set Фамилия=@Фамилия,Имя=@Имя,Отчество=@Отчество,Телефон=@Телефон , Email=@Email,Логин =@Логин, Пароль=@Пароль  WHERE {idColumnName} = {selectedRowIndex.ToString()} ", db.GetConnection());

                    command.Parameters.Add("@Фамилия", SqlDbType.NVarChar).Value = Convert.ToString(klientLastName.Text);
                    command.Parameters.Add("@Имя", SqlDbType.NVarChar).Value = Convert.ToString(klientName.Text);
                    command.Parameters.Add("@Отчество", SqlDbType.NVarChar).Value = Convert.ToString(klientFirstName.Text);
                    command.Parameters.Add("@Телефон", SqlDbType.NVarChar).Value = Convert.ToString(klientPhone.Text);
                    command.Parameters.Add("@Email", SqlDbType.NVarChar).Value = Convert.ToString(klientEmail.Text);
                    command.Parameters.Add("@Логин", SqlDbType.NVarChar).Value = Convert.ToString(klientLogin.Text);
                    command.Parameters.Add("@Пароль", SqlDbType.NVarChar).Value = Convert.ToString(klientPassword.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Заказы")
                {
                    SqlCommand command = new SqlCommand($"Update Заказы Set ID_Запчасти=@ID_Запчасти, ID_Клиента=@ID_Клиента, ID_Сотрудника=@ID_Сотрудника, Сумма=@Сумма  WHERE {idColumnName} = {selectedRowIndex.ToString()} ", db.GetConnection());

                    command.Parameters.Add("@ID_Запчасти", SqlDbType.Int).Value = Convert.ToInt32(zakazZapchast.Text);
                    command.Parameters.Add("@ID_Клиента", SqlDbType.Int).Value = Convert.ToInt32(zakazKlient.Text);
                    command.Parameters.Add("@ID_Сотрудника", SqlDbType.Int).Value = Convert.ToInt32(zakazEmp.Text);
                    command.Parameters.Add("@Сумма", SqlDbType.Int).Value = Convert.ToInt32(zakazCost.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (selectedTable == "Запчасти")
                {
                    SqlCommand command = new SqlCommand($"Update Запчасти Set Название =@Название WHERE {idColumnName} = {selectedRowIndex.ToString()}  ", db.GetConnection());

                    command.Parameters.Add("@Название", SqlDbType.NVarChar).Value = Convert.ToString(zapchastiName.Text);
                    db.OpenConnection();
                    SqlDataReader sqlReader = command.ExecuteReader();
                    db.CloseConnection();
                    MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand command = new SqlCommand($"Delete From {selectedTable} Where {idColumnName} = @id", db.GetConnection());
                command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(DeleteBox.Text); 
                db.OpenConnection();
                SqlDataReader sqlReader = command.ExecuteReader();
                db.CloseConnection();
                MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void RefreshTable()
        {
            SqlCommand command = new SqlCommand($"Select * From {selectedTable}", db.GetConnection());
            adapter.SelectCommand = command;
            dtable.Rows.Clear();
            dtable.Columns.Clear();
            adapter.Fill(dtable);
            db.OpenConnection();
            this.dataGridView1.DataSource = dtable;
            db.CloseConnection();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                selectedRowIndex = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                SetValuesInTextBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка cell", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void filtrationBtn_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand command = new SqlCommand($"Select * From {selectedTable} Where {idColumnName} Between {filterStart.Text} and {filterEnd.Text}", db.GetConnection());
                adapter.SelectCommand = command;
                dtable.Rows.Clear();
                dtable.Columns.Clear();
                adapter.Update(dtable);
                adapter.Fill(dtable);
                db.OpenConnection();
                this.dataGridView1.DataSource = dtable;
                db.CloseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void редактированиеДанныхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (updateDeletePanel.Visible)
            {
                updateDeletePanel.Visible = false;
            }
            else
            {
                updateDeletePanel.Visible = true;
            }
        }
        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!allowTabChange)
            {
                e.Cancel = true;
            }
        }
        private void RefreshTableBtn_Click(object sender, EventArgs e)
        {
            RefreshTable();
        }
        private void ChangeTabPage()
        {
            allowTabChange = true;
            switch (selectedTable)
            {
                case "Сотрудники":
                    tabControl1.SelectedTab = tabControl1.TabPages["empPage"];
                    break;
                case "Склад":
                    tabControl1.SelectedTab = tabControl1.TabPages["skladPage"];
                    break;
                case "Клиенты":
                    tabControl1.SelectedTab = tabControl1.TabPages["klientsPage"];
                    break;
                case "Заказы":
                    tabControl1.SelectedTab = tabControl1.TabPages["zakaziPage"];
                    break;
                case "Запчасти":
                    tabControl1.SelectedTab = tabControl1.TabPages["zapchastiPage"];
                    break;
            }
            allowTabChange = false;
        }
        private void SetValuesInTextBoxes()
        {
            GetRowByID(selectedRowIndex.ToString(), selectedTable);
            switch (selectedTable)
            {
                case "Сотрудники":
                    empLastName.Text = rowList[1];
                    empName.Text = rowList[2];
                    empFirstName.Text = rowList[3];
                    empPhone.Text = rowList[4];
                    empSalary.Text = rowList[5];
                    empDolj.Text = rowList[6];
                    empEmail.Text = rowList[7];
                    empLog.Text = rowList[8];
                    empPass.Text = rowList[9];
                    break;
                case "Склад":
                    skladZapchast.Text = rowList[1];
                    skladCount.Text = rowList[2];
                    skladCost.Text = rowList[3];
                    break;
                case "Заказы":
                    zakazZapchast.Text = rowList[1];
                    zakazKlient.Text = rowList[2];
                    zakazEmp.Text = rowList[3];
                    zakazCost.Text = rowList[4];
                    break;
                case "Клиенты":
                    klientLastName.Text = rowList[1];
                    klientName.Text = rowList[2];
                    klientFirstName.Text = rowList[3];
                    klientPhone.Text = rowList[4];
                    klientEmail.Text = rowList[5];
                    klientLogin.Text = rowList[6];
                    klientPassword.Text = rowList[7];
                    break;
                case "Запчасти":
                    zapchastiName.Text = rowList[1];
                    break;
            }
            DeleteBox.Text = selectedRowIndex.ToString();
        }
        private void GetRowByID(string rowId, string selectedTable)
        {

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter();
                System.Data.DataTable dtable = new System.Data.DataTable();
                SqlCommand command = new SqlCommand($"Select * From {selectedTable} Where {idColumnName} = {rowId}", db.GetConnection());
                adapter.SelectCommand = command;
                dtable.Rows.Clear();
                dtable.Columns.Clear();
                adapter.Fill(dtable);
                rowList.Clear();
                for (int i = 0; i < dtable.Columns.Count; i++)
                {
                    rowList.Add(dtable.Rows[0][i].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка list", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void SaveDocument(DataGridView DGV, string filename)
        {

            string[] Alphabit = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                              "N", "O","P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

            string Range_Letter = Alphabit[DGV.Columns.Count];
            string Range_Row = (DGV.Rows.Count + 1).ToString();


            Excel.Application oApp;
            Excel.Worksheet oSheet;
            Excel.Workbook oBook;

            oApp = new Excel.Application();
            oBook = oApp.Workbooks.Add();
            oSheet = (Excel.Worksheet)oBook.Worksheets.get_Item(1);


            for (int x = 0; x < DGV.Columns.Count; x++)
            {
                // creating Columns :
                oSheet.Cells[1, x + 2] = DGV.Columns[x].HeaderText;
            }


            for (int i = 0; i < DGV.Columns.Count; i++)
            {
                for (int j = 0; j < DGV.Rows.Count; j++)
                {
                    // creating rows :
                    oSheet.Cells[j + 2, i + 2] = DGV.Rows[j].Cells[i].Value;
                }
            }

            //Add some formatting
            Range rng1 = oSheet.get_Range("B1", Range_Letter + "1");
            rng1.Font.Size = 14;
            rng1.Font.Bold = true;
            rng1.Font.Name = "Arial";
            rng1.Cells.Borders.LineStyle = XlLineStyle.xlDouble;
            rng1.Cells.Borders.Color = System.Drawing.Color.Black;
            rng1.Font.Color = System.Drawing.Color.Black;
            rng1.HorizontalAlignment = XlHAlign.xlHAlignCenter;
            rng1.Interior.Color = System.Drawing.Color.LightGray;

            Range rng2 = oSheet.get_Range("B2", Range_Letter + Range_Row);
            rng2.WrapText = false;
            rng2.Font.Size = 12;
            rng1.Font.Name = "Arial";
            rng2.Cells.Borders.LineStyle = XlLineStyle.xlContinuous;
            rng2.Cells.Borders.Color = System.Drawing.Color.Black;
            rng2.VerticalAlignment = XlVAlign.xlVAlignCenter;
            rng2.Interior.Color = System.Drawing.Color.Azure;
            rng2.EntireColumn.AutoFit();
            rng2.EntireRow.AutoFit();

            oBook.SaveAs(filename);
            oBook.Close();
            oApp.Quit();

        }
        private void сохранитьТаблицуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Title = "Export To Excel";
            sfd.Filter = "To Excel (Xlsx)|*.xlsx";
            sfd.FileName = "tables";
            if (selectedTable != null)
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    SaveDocument(dataGridView1, sfd.FileName);
                }
            }
            else
            {
                MessageBox.Show("Невыбрана ни одна таблица", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SearchBtn_Click(object sender, EventArgs e)
        {
            if (Searchbox.Text != "")
            {
                for (int i = 0; i < dataGridView1.ColumnCount; i++)
                {
                    for (int j = 0; j < dataGridView1.RowCount - 1; j++)
                    {
                        dataGridView1[i, j].Style.BackColor = Color.White;
                        dataGridView1[i, j].Style.ForeColor = Color.Black;
                    }
                }

                for (int i = 0; i < dataGridView1.ColumnCount; i++)
                {
                    for (int j = 0; j < dataGridView1.RowCount - 1; j++)
                    {
                        if (dataGridView1[i, j].Value.ToString().IndexOf(Searchbox.Text) != -1)
                        {
                            dataGridView1[i, j].Style.BackColor = Color.White;
                            dataGridView1[i, j].Style.ForeColor = Color.Red;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Введите значение в поиск", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void zapchastiPage_Click(object sender, EventArgs e)
        {

        }
    }
}
