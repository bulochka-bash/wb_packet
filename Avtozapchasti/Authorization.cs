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
        bool isPasswordVisible = false;
        public Authorization()
        {
            InitializeComponent();
        }
        private int SwitchDolj(string doljnost)
        {
            switch (doljnost)
            {
                case "Директор":
                    return -1;
                case "Менеджер":
                    return -1;
                case "Продавец":
                    return -1;
                case "Поставщик":
                    return 1;
                default:
                    return 2;

            }
        }
        private void LogIn_Click(object sender, EventArgs e)
        {
            try
            {
                Auth();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Auth()
        {
            if (IsFieldNullOrEmpty())
            {
                MessageBox.Show("Заполните все поля", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string sqlQuery = GetUserType(userComboBox.Text);
            using (SqlCommand cmd = new SqlCommand(sqlQuery, DB.GetConnection()))
            {
                cmd.Parameters.Add("@log", SqlDbType.NVarChar).Value = Convert.ToString(LoginText.Text);
                cmd.Parameters.Add("@pas", SqlDbType.NVarChar).Value = Convert.ToString(PasswordText.Text);
                DB.OpenConnection();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        if (userComboBox.Text == "Сотрудник")
                        {
                            ShowTables tables = new ShowTables();
                            reader.Read();
                            //string userID = reader.GetValue(reader.GetOrdinal("ID_Сотрудника")).ToString();
                            string doljnost = reader.GetString(reader.GetOrdinal("Должность"));
                            string userName = reader.GetString(reader.GetOrdinal("Имя"));
                            Console.WriteLine(doljnost + " " + userName);
                            tables.SetUserName(userName, doljnost);
                            tables.Level(SwitchDolj(doljnost));

                            tables.Show();
                            this.Hide();
                        }
                        else
                        {
                            reader.Read();
                            int klientId = reader.GetInt32(reader.GetOrdinal("ID_Клиента"));
                            string klientName = reader.GetString(reader.GetOrdinal("Имя"));
                            KlientsForm klients = new KlientsForm();
                            klients.GetKlientId(klientId);
                            klients.SetUserName(klientName);
                            klients.Show();
                            this.Hide();

                        }

                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private bool IsFieldNullOrEmpty()
        {
            bool isNull = false;
            if (string.IsNullOrEmpty(LoginText.Text))
            {
                isNull = true;
            }
            if (string.IsNullOrEmpty(PasswordText.Text))
            {
                isNull = true;
            }
            if (string.IsNullOrEmpty(userComboBox.Text))
            {
                isNull = true;
            }
            return isNull;
        }
        private string GetUserType(string userTypeText)
        {
            switch (userTypeText)
            {
                case "Сотрудник":
                    return "Select ID_Сотрудника,Имя,Должность From Сотрудники Where Логин = @log and Пароль = @pas";
                case "Клиент":
                    return "Select ID_Клиента,Имя From Клиенты Where Логин = @log and Пароль = @pas";
                default:
                    return null;
            }
        }

        private void togglePasswordVisible_Click(object sender, EventArgs e)
        {  
            if (isPasswordVisible)
            {
                isPasswordVisible = false;
                PasswordText.UseSystemPasswordChar = true;
                passwordVisibleToggle.Image = Properties.Resources.closedEye;
            }
            else
            {
                isPasswordVisible = true;
                PasswordText.UseSystemPasswordChar = false;
                passwordVisibleToggle.Image = Properties.Resources.openEye;
            }
        }
    }
}
