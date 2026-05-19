using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Avtozapchasti
{
    public partial class KlientsForm : Form
    {

        int productID;
        int clientID;
        double productCost;
        double orderCost;
        int selectedProductCount;

        int firstItemPostionX = 620;
        int lastItemPostionX = 850;
        int selectedTabIndex = 0;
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
            clientID = id;
        }
        private void LoadData()
        {
            try
            {
                using (SqlCommand command = new SqlCommand($"select Запчасти.*,Склад.Количество,Склад.Цена\r\nfrom Запчасти join Склад\r\non Запчасти.ID_Запчасти = Склад.ID_Запчасти", DB.GetConnection()))
                {
                    DB.OpenConnection();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        using (System.Data.DataTable dtable = new System.Data.DataTable())
                        {
                            dtable.Load(reader);
                            this.dataGridView1.Columns.Clear();
                            this.dataGridView1.DataSource = dtable;
                            LoadClientOrders();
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
        private void LoadClientOrders()
        {
            using (SqlCommand command = new SqlCommand("select ID_Заказа,Запчасти.Название , Клиенты.Фамилия + ' ' +Клиенты.Имя+ ' '+Клиенты.Отчество as Клиент,Сотрудники.Фамилия + ' ' +Сотрудники.Имя+ ' '+Сотрудники.Отчество as Сотрудник,Заказы.Сумма \r\n" +
                "from Заказы join Запчасти\r\non Заказы.ID_Запчасти = Запчасти.ID_Запчасти\r\njoin Клиенты\r\non Клиенты.ID_Клиента = Заказы.ID_Клиента \r\n" +
                "join Сотрудники\r\non Сотрудники.ID_Сотрудника = Заказы.ID_Сотрудника\r\nWhere Клиенты.ID_Клиента = @clientID ", DB.GetConnection()))
            {
                command.Parameters.Add("@clientID",SqlDbType.Int).Value = Convert.ToInt32(clientID);
                DB.OpenConnection();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    using (System.Data.DataTable dtable = new System.Data.DataTable())
                    {
                        dtable.Load(reader);
                        this.myOrdersDataGrid.Columns.Clear();
                        this.myOrdersDataGrid.DataSource = dtable;
                    }

                }

            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                var row = e.RowIndex;
                productID = Convert.ToInt32(dataGridView1["ID_Запчасти", row].Value);
                var name = dataGridView1["Название", row].Value.ToString();
                var count = dataGridView1["Количество", row].Value.ToString();
                productCost = Convert.ToDouble(dataGridView1["Цена", row].Value);

                zakazId.Text = "ID_Запчасти: " + productID.ToString();
                zakazName.Text = "Запчасть: " + name;
                zakazCost.Text = "Цена: " + productCost.ToString() + " ₽";
                zakazCount.Text = "Количество на складе: " + count;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка cell", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private double GetOrderCost()
        {
            return productCost * selectedProductCount;
        }
        private void UpdateSklad()
        {
            using (SqlCommand cm = new SqlCommand($"UPDATE Склад SET Количество = Количество - {selectedProductCount} WHERE ID_Запчасти = {productID}",DB.GetConnection()))
            {
                int changedRows = cm.ExecuteNonQuery();
            }
        }
        private void CreateZakazBtn_Click(object sender, EventArgs e)
        {
            try
            {
                selectedProductCount = Convert.ToInt32(orderCountToBuy.Text);
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Заказы (ID_Запчасти,ID_Клиента,ID_Сотрудника,Сумма) VALUES (@productID,@clientID,null,@orderCost)",DB.GetConnection()))
                {
                    cmd.Parameters.Add("@productID", SqlDbType.Int).Value = productID;
                    cmd.Parameters.Add("@clientID", SqlDbType.Int).Value = clientID;
                    cmd.Parameters.Add("@orderCost", SqlDbType.Decimal).Value = GetOrderCost();
                    DB.OpenConnection();
                    UpdateSklad();
                    int changedRows = cmd.ExecuteNonQuery();
                    if (changedRows > 0)
                    {
                        MessageBox.Show("Заказ оформлен", "Оформление заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Произошла ошибка", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    DB.CloseConnection();
                }

            }
            catch (Exception ex)
            {
                var message = ex.Message;
                if (message.Contains("CHECK"))
                {
                    MessageBox.Show("Нельзя купить товаров больше чем есть на складе", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                DB.CloseConnection();
            }

        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Authorization autorization = new Authorization();
            autorization.Show();
            this.Hide();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedTabIndex = tabControl1.SelectedIndex;
            SeparatorAnimation();
        }
        async private void SeparatorAnimation()
        {
            var Xposition = separatorLine.Location.X;
            var Yposition = separatorLine.Location.Y;
            var t =26;
            if (selectedTabIndex == 1)
            {
                while (Xposition < lastItemPostionX)
                {
                    Xposition += t;
                    separatorLine.Location = new Point(Xposition, Yposition);
                    await Task.Delay(TimeSpan.FromMilliseconds(0.5));
                }
            }
            else if (selectedTabIndex == 0) 
            {
                while (Xposition > firstItemPostionX)
                {
                    Xposition -= t;
                    separatorLine.Location = new Point(Xposition, Yposition);
                    await Task.Delay(TimeSpan.FromMilliseconds(0.5));
                }
            }
            
        }
    }
}
