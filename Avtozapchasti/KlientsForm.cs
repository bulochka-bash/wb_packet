using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Avtozapchasti
{
    public partial class KlientsForm : Form
    {
        DB db = new DB();
        SqlDataAdapter adapter = new SqlDataAdapter();
        System.Data.DataTable dtable = new System.Data.DataTable();
        int selectedRowIndex = 0;
        string zapchastCost;
        int zakazCostAll;
        int zakazCountAll;
        int clientId;
        
        public KlientsForm()
        {
            InitializeComponent();
            LoadData();
        }
        public void SetUserName(string name)
        {
            KlientUserNameLabel.Text = "Здравстуйте, " + name;
        }
        public void GetKlientId(int id)
        {
            clientId = id;
        }
        private void LoadData()
        {
            SqlCommand command = new SqlCommand("Select * From Запчасти", db.GetConnection());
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
                SetValuesInLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка cell", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void SetValuesInLabels()
        {
            try
            {
                using (SqlCommand command = new SqlCommand($"Select * From Запчасти Where ID_Запчасти = {selectedRowIndex}", db.GetConnection()))
                {
                    db.OpenConnection();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                zakazId.Text = "ID: "+reader.GetValue(0).ToString();
                                zakazName.Text = "Название: "+reader.GetString(1);
                                GetZapchastInfo(selectedRowIndex);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Не найдено данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    db.CloseConnection();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateZakaz(object sender, EventArgs e)
        {
            try
            {
                if(selectedRowIndex == 0)
                {
                    MessageBox.Show("Выберите запчасть", "Ошибка ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                SqlCommand command = new SqlCommand(
                "INSERT INTO Заказы (ID_Запчасти, ID_Клиента, Сумма) " +
                "VALUES (@ID_Запчасти, @ID_Клиента, @Сумма)", db.GetConnection());

                command.Parameters.Add("@ID_Запчасти", SqlDbType.Int).Value = selectedRowIndex;
                command.Parameters.Add("@ID_Клиента", SqlDbType.Int).Value = clientId;
                command.Parameters.Add("@Сумма", SqlDbType.Int).Value = GetZakazSumm();
                db.OpenConnection();
                SqlDataReader sqlReader = command.ExecuteReader();
                db.CloseConnection();
                MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateSklad();
                SetValuesInLabels();
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message, "Ошибка ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetZakazSumm()
        {
            return zakazCostAll * Convert.ToInt32(zakazCountToBuy.Text);
        }
        
        private void UpdateSklad()
        {
            SqlCommand command = new SqlCommand($"Update Склад Set  Количество=@Количество WHERE ID_Запчасти = {selectedRowIndex.ToString()} ", db.GetConnection());

            command.Parameters.Add("@Количество", SqlDbType.Int).Value = GetSkladCountAfterBuy();
            db.OpenConnection();
            SqlDataReader sqlReader = command.ExecuteReader();
            db.CloseConnection();
            MessageBox.Show("Данные обновлены", "Обновление данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private int GetSkladCountAfterBuy()
        {
            int skladZapchastCount = 0;
            try
            {
                using (SqlCommand command = new SqlCommand($"Select Количество From Склад Where ID_Запчасти = {selectedRowIndex}", db.GetConnection()))
                {
                    db.OpenConnection();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                skladZapchastCount = reader.GetInt32(0) - Convert.ToInt32(zakazCountToBuy.Text);
                                if (skladZapchastCount < 0)
                                {
                                    skladZapchastCount = reader.GetInt32(0);
                                    MessageBox.Show("Нельзя купить больше чем есть на складе");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Не найдено данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    db.CloseConnection() ;

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return skladZapchastCount;
        }
        private void GetZapchastInfo(int zapchastId)
        {
            try
            {
                using (SqlCommand command = new SqlCommand($"Select Количество,Цена From Склад Where ID_Запчасти = {zapchastId}", db.GetConnection()))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                
                                zakazCountAll = reader.GetInt32(0);
                                zakazCostAll = reader.GetInt32(1);
                                zakazCount.Text = "Количество на складе: " + reader.GetValue(0).ToString();
                                zakazCost.Text = "Цена: " + reader.GetValue(1).ToString();
                               
                            }
                        }
                        else
                        {
                            MessageBox.Show("Не найдено данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KlientsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
