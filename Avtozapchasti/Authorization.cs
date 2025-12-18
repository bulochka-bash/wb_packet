using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Avtozapchasti
{
    public partial class Authorization : Form
    {
        DB db = new DB();

        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable dtable = new DataTable();
        public Authorization()
        {
            InitializeComponent();
        }
        private void LogIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (EnterComboBox.Text == "Сотрудник")
                {
                    ShowTables showTables = new ShowTables();
                    try
                    {
                        SqlCommand command = new SqlCommand("Select Имя,Должность From Сотрудники Where Логин=@a and Пароль=@d", db.GetConnection());
                        command.Parameters.Add("@a", SqlDbType.NVarChar).Value = Convert.ToString(LoginText.Text);
                        command.Parameters.Add("@d", SqlDbType.NVarChar).Value = Convert.ToString(PasswordText.Text);
                        adapter.SelectCommand = command;
                        adapter.Fill(dtable);
                        showTables.SetUserName(dtable.Rows[0]["имя"].ToString(), dtable.Rows[0]["Должность"].ToString());
                        if (dtable.Rows.Count > 0)
                        {

                            if (dtable.Rows[0]["Должность"].ToString() == "Директор")
                            {
                                showTables.Show();
                                Hide();
                            }
                            else if (dtable.Rows[0]["Должность"].ToString() == "Менеджер")
                            {
                                showTables.Show();
                                Hide();
                                showTables.Level(1);
                            }
                            else if (dtable.Rows[0]["Должность"].ToString() == "Продавец")
                            {
                                showTables.Show();
                                Hide();
                                showTables.Level(0);
                            }
                            else if (dtable.Rows[0]["Должность"].ToString() == "Поставщик")
                            {
                                showTables.Show();
                                Hide();
                                showTables.Level(0);
                            }

                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Входные данные имеют неверный формат или неверны", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                if (EnterComboBox.Text == "Клиент")
                {
                    
                    try
                    {
                        KlientsForm klients = new KlientsForm();
                        SqlCommand command = new SqlCommand("Select ID_Клиента,Имя From Клиенты Where Логин=@a and Пароль=@d", db.GetConnection());
                        command.Parameters.Add("@a", SqlDbType.NVarChar).Value = Convert.ToString(LoginText.Text);
                        command.Parameters.Add("@d", SqlDbType.NVarChar).Value = Convert.ToString(PasswordText.Text);
                        adapter.SelectCommand = command;
                        adapter.Fill(dtable);
                        if (dtable.Rows.Count > 0)
                        {
                            klients.SetUserName(dtable.Rows[0][1].ToString());
                            klients.GetKlientId(Convert.ToInt32(dtable.Rows[0][0]));
                            klients.Show();
                            Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Входные данные имеют неверный формат или неверны", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if(string.IsNullOrEmpty(EnterComboBox.Text))
                {
                    MessageBox.Show("Входные данные имеют неверный формат или неверны", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            

        }
    }
}
