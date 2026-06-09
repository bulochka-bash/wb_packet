using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;
using System.Drawing.Printing;

namespace Avtozapchasti
{
    public partial class ShowTables : Form
    {
        int selectedRowIndex;
        string selectedTable;
        bool isHaveChanges = false;
        bool isBeginEditCell = false;
        System.Data.DataTable _dataTableCopy = new System.Data.DataTable();
        Bitmap bmp;
        string idColumnName;

        int i = 0;

        List<string> rowList = new List<string>();
        public ShowTables()
        {
            InitializeComponent();
        }
        public void SetUserName(string name, string dolj)
        {
            Console.WriteLine("gay" + name);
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
                    break;
            }

        }
        private void SwitchTable(string tableName)
        {
            switch (tableName)
            {
                case "Склад":
                    CreateForeignComboColumnInSklad();
                    break;
                case "Заказы":
                    CreateForeignComboColumnsInOrders();
                    break;
            }
        }
        private void CreateForeignComboColumnInSklad()
        {
            if (dataGridView1.Columns.Contains("Запчасть"))
            {
                dataGridView1.Columns.Remove("Запчасть");
            }
            DataGridViewComboBoxColumn productNameCombo = new DataGridViewComboBoxColumn();
            productNameCombo.HeaderText = "Запчасть";
            productNameCombo.Name = "Запчасть";
            productNameCombo.DataSource = GetDataTableFromDB("ID_Запчасти,Название", "Запчасти");
            productNameCombo.DisplayMember = "Название";
            productNameCombo.ValueMember = "ID_Запчасти";
            productNameCombo.DataPropertyName = "ID_Запчасти";
            productNameCombo.MinimumWidth = 200;
            dataGridView1.Columns.Add(productNameCombo);
            dataGridView1.Columns["ID_Запчасти"].Visible = false;
        }
        private void CreateForeignComboColumnsInOrders()
        {
            if (dataGridView1.Columns.Contains("Запчасть"))
            {
                dataGridView1.Columns.Remove("Запчасть");
            }
            DataGridViewComboBoxColumn productNameCombo = new DataGridViewComboBoxColumn();
            productNameCombo.HeaderText = "Запчасть";
            productNameCombo.Name = "Запчасть";
            productNameCombo.DataSource = GetDataTableFromDB("ID_Запчасти,Название", "Запчасти");
            productNameCombo.DisplayMember = "Название";
            productNameCombo.ValueMember = "ID_Запчасти";
            productNameCombo.DataPropertyName = "ID_Запчасти";
            productNameCombo.MinimumWidth = 200;
            dataGridView1.Columns.Add(productNameCombo);
            dataGridView1.Columns["ID_Запчасти"].Visible = false;

            if (dataGridView1.Columns.Contains("Клиент"))
            {
                dataGridView1.Columns.Remove("Клиент");
            }
            DataGridViewComboBoxColumn clientNameCombo = new DataGridViewComboBoxColumn();
            clientNameCombo.HeaderText = "Клиент";
            clientNameCombo.Name = "Клиент";
            clientNameCombo.DataSource = GetDataTableFromDB("ID_Клиента,Фамилия+' '+Имя+' '+Отчество Клиент", "Клиенты");
            clientNameCombo.DisplayMember = "Клиент";
            clientNameCombo.ValueMember = "ID_Клиента";
            clientNameCombo.DataPropertyName = "ID_Клиента";
            clientNameCombo.MinimumWidth = 200;
            dataGridView1.Columns.Add(clientNameCombo);
            dataGridView1.Columns["ID_Клиента"].Visible = false;

            if (dataGridView1.Columns.Contains("Сотрудник"))
            {
                dataGridView1.Columns.Remove("Сотрудник");
            }
            DataGridViewComboBoxColumn employerNameCombo = new DataGridViewComboBoxColumn();
            employerNameCombo.HeaderText = "Сотрудник";
            employerNameCombo.Name = "Сотрудник";
            employerNameCombo.DataSource = GetDataTableFromDB("ID_Сотрудника,Фамилия+' '+Имя+' '+Отчество Сотрудник", "Сотрудники");
            employerNameCombo.DisplayMember = "Сотрудник";
            employerNameCombo.ValueMember = "ID_Сотрудника";
            employerNameCombo.DataPropertyName = "ID_Сотрудника";
            employerNameCombo.MinimumWidth = 200;
            dataGridView1.Columns.Add(employerNameCombo);
            dataGridView1.Columns["ID_Сотрудника"].Visible = false;
        }
        private System.Data.DataTable GetDataTableFromDB(string columnNames, string tableName, string optionalCondition = "")
        {
            try
            {
                DB.OpenConnection();
                System.Data.DataTable dt = new System.Data.DataTable();
                using (SqlCommand cmd = new SqlCommand($"Select {columnNames} From {tableName} {optionalCondition}", DB.GetConnection()))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
                return dt;
            }
            finally
            {
                DB.CloseConnection();
            }

        }
        private void ShowSelectedTable(object sender, EventArgs e)
        {
            var clickedTable = (ToolStripMenuItem)sender;
            selectedTable = clickedTable.Text;
            using (SqlCommand command = new SqlCommand($"Select * From {selectedTable}", DB.GetConnection()))
            {
                DB.OpenConnection();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    using (System.Data.DataTable dtable = new System.Data.DataTable())
                    {
                        dtable.Load(reader);
                        CopyDataTable(dtable);
                        this.dataGridView1.DataSource = dtable;
                        idColumnName = dataGridView1.Columns[0].Name;
                        SwitchTable(selectedTable);
                    }

                }

            }


        }
        private void CopyDataTable(System.Data.DataTable dt)
        {
            _dataTableCopy = dt.Copy();
        }

        private void SaveChanges_Btn_Click(object sender, EventArgs e)
        {
            if (SaveButtonConfirm())
            {
                SaveChanges();
            }
        }
        private void ChangeIsChange(bool isChange)
        {
            isHaveChanges = isChange;
            if (isChange)
            {
                if (!cancelChangesBtn.Enabled)
                {
                    cancelChangesBtn.Enabled = true;
                }
                if (!savaChangesBtn.Enabled)
                {
                    savaChangesBtn.Enabled = true;
                }
            }
            else
            {
                cancelChangesBtn.Enabled = false;
                savaChangesBtn.Enabled = false;
            }
        }
        private void SaveChanges()
        {
            try
            {

                DB.OpenConnection();
                System.Data.DataTable dataTable = new System.Data.DataTable();
                dataTable = dataGridView1.DataSource as System.Data.DataTable;
                CopyDataTable(dataTable);
                using (SqlDataAdapter adapter = new SqlDataAdapter($"select * from {selectedTable}", DB.GetConnection()))
                {
                    SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
                    adapter.Update(dataTable);
                }
                MessageBox.Show("Изменения сохранены", "Сохранение изменений", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataTable.Dispose();
                ChangeIsChange(false);
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (message.Contains("UNIQUE KEY"))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }
            finally
            {
                DB.CloseConnection();
            }
        }
        private bool SaveButtonConfirm()
        {
            var dialogResult = MessageBox.Show("Подтвердить изменения?", "Сохранение Изменений", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.No)
            {
                return false;
            }
            savaChangesBtn.Enabled = false;
            cancelChangesBtn.Enabled = false;
            return true;
        }
        private void deleteRow_Btn_Click(object sender, EventArgs e)
        {

            ConfirmDeleteRow();
        }
        private void ConfirmDeleteRow()
        {
            if (!string.IsNullOrEmpty(selectedTable))
            {
                if (!dataGridView1.CurrentRow.IsNewRow)
                {
                    var rowIndex = dataGridView1.CurrentRow.Index;
                    var result = MessageBox.Show($"Удалить строку {rowIndex + 1}?", "Удаление строки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        dataGridView1.Rows.RemoveAt(rowIndex);
                        ChangeIsChange(true);
                    }
                    else
                    {

                    }
                }
            }
            else
            {
                MessageBox.Show($"Выберите таблицу", "Удаление строки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

        }

        private void filtrationBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedTable))
                {
                    MessageBox.Show("Выберите таблицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                using (SqlCommand command = new SqlCommand($"Select * From {selectedTable} Where {idColumnName} Between {filterStart.Text} and {filterEnd.Text}", DB.GetConnection()))
                {
                    DB.OpenConnection();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        using (System.Data.DataTable dtable = new System.Data.DataTable())
                        {
                            dtable.Load(reader);
                            
                            this.dataGridView1.DataSource = dtable;
                            DB.CloseConnection();
                        }
                    }

                }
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
        private void CancelChanges_Btn_Click(object sender, EventArgs e)
        {
            if (ConfirmCancelButton())
            {
                Undo();
                SwitchTable(selectedTable);
                ChangeIsChange(false);
            }
        }
        private void Undo()
        {
            dataGridView1.CancelEdit();
            cancelChangesBtn.Enabled = false;
            savaChangesBtn.Enabled = false;
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = _dataTableCopy.Copy();
        }
        private bool ConfirmCancelButton()
        {
            var dialogResult = MessageBox.Show("Отменить изменения?", "Сброс Изменений", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.No)
            {
                return false;
            }
            return true;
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
                if (selectedTable != null)
                {
                    Search();
                }
                else
                {
                    MessageBox.Show("Выберите таблицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Введите значение в поиск", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void Search()
        {
            ClearSearchColor();
            using (System.Data.DataTable dataTable = dataGridView1.DataSource as System.Data.DataTable)
            {
                if (!string.IsNullOrEmpty(Searchbox.Text))
                {
                    for (int row = 0; row < dataTable.Rows.Count; row++)
                    {
                        for (int column = 0; column < dataTable.Columns.Count; column++)
                        {
                            var value = dataTable.Rows[row][column];
                            if (value != null)
                            {
                                if (value.ToString().ToLower().Contains(Searchbox.Text.ToLower()))
                                {
                                    dataGridView1[column, row].Style.ForeColor = Color.FromArgb(63, 148, 50);
                                }
                            }
                        }
                    }
                }
            }
        }
        private void ClearSearchColor()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Style.ForeColor == Color.FromArgb(63, 148, 50))
                    {
                        cell.Style.ForeColor = Color.Black;
                    }
                }
            }
        }
        private void addRowBtn_Click(object sender, EventArgs e)
        {
            var newRowIndex = dataGridView1.RowCount - 1;
            dataGridView1.CurrentCell = dataGridView1.Rows[newRowIndex].Cells[1];
            dataGridView1.BeginEdit(true);
            ScrollToNewRow();
        }
        private void ScrollToNewRow()
        {
            dataGridView1.FirstDisplayedScrollingRowIndex = dataGridView1.RowCount - 1;
            dataGridView1.FirstDisplayedScrollingColumnIndex = 0;
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            isBeginEditCell = true;
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isBeginEditCell)
            {
                ChangeIsChange(true);
                isBeginEditCell = false;
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            var row = e.RowIndex + 1;
            var columnName = dataGridView1.CurrentCell.OwningColumn.HeaderText;
            var ex = e.Exception;
            var result = MessageBox.Show($"Строка {row},Столбец {columnName} : {ex.Message} \nОтменить изменения?", "Ошибка", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (result == DialogResult.Yes)
            {
                Undo();
            }
            else
            {
                e.Cancel = true;
            }
        }
        private void StyleDGV(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(230, 233, 238);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            // Шрифты
            System.Drawing.Font headerFont = new System.Drawing.Font("Segoe UI", 11.5f, FontStyle.Bold);
            System.Drawing.Font cellFont = new System.Drawing.Font("Segoe UI", 11f);

            // Заголовки — тёмно-серый фон, белый текст
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 52, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = headerFont;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 44;

            // Ячейки — белый фон, тёмно-серый текст
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(33, 37, 41);
            dgv.DefaultCellStyle.Font = cellFont;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);

            // Чётные строки — светло-серые
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            dgv.RowTemplate.Height = 42;
            dgv.RowHeadersWidth = 28;
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {
            Authorization autorization = new Authorization();
            autorization.Show();
            this.Hide();
        }

        private void ShowTables_Load(object sender, EventArgs e)
        {
            StyleDGV(dataGridView1);
        }

        private void filter_Btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedTable))
            {
                MessageBox.Show("Выберите таблицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            RefreshTable();
        }
        private void RefreshTable()
        {
            try
            {
                using (SqlCommand command = new SqlCommand($"Select * From {selectedTable}", DB.GetConnection()))
                {
                    DB.OpenConnection();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        using (System.Data.DataTable dtable = new System.Data.DataTable())
                        {
                            dtable.Load(reader);

                            this.dataGridView1.DataSource = dtable;

                        }

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DB.CloseConnection();
            }

        }

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedTable))
            {
                MessageBox.Show("Выберите таблицу", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            PrintDataGrid();
        }
        private void PrintDataGrid()
        {
            printPreviewDialog1.Document = printDocument1;
            int height = dataGridView1.Height;
            dataGridView1.Height = dataGridView1.RowCount * dataGridView1.RowTemplate.Height * 2;
            bmp = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bmp, new System.Drawing.Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            dataGridView1.Height = height;
            printPreviewDialog1.ShowDialog();

        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bmp, 0, 0);
        }
    }
}
