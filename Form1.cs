using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using Course_work.DB_helper;

namespace Course_work
{
    public partial class mainForm : Form
    {
        DbHelper dbHelper;
        public mainForm()
        {
            dbHelper = new DbHelper();
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Income inc = new Income(this);
            inc.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Expenses expenses = new Expenses(this);
            expenses.ShowDialog();
        }
        
        private void tableCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTable = tableCombo.Text;
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    string query = $"SELECT id, Стойност, Описание, Категория, Дата FROM {selectedTable}";
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    dashboardDvg.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    dbHelper.CloseConnection(connection);
                }
            }
        }

        private void MonthlyStats()
        {
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    string incomeQuery = @"SELECT SUM(Стойност) FROM Приходи WHERE strftime('%Y-%m', Дата) = strftime('%Y-%m', 'now')";
                    SQLiteCommand incomeCommand = new SQLiteCommand(incomeQuery, connection);
                    object incomeResult = incomeCommand.ExecuteScalar();
                    decimal totalIncome = incomeResult != DBNull.Value ? Convert.ToDecimal(incomeResult) : 0;

                    string expenseQuery = @"SELECT SUM(Стойност) FROM Разходи WHERE strftime('%Y-%m', Дата) = strftime('%Y-%m', 'now')";
                    SQLiteCommand expenseCommand = new SQLiteCommand(expenseQuery, connection);
                    object expenseResult = expenseCommand.ExecuteScalar();
                    decimal totalExpense = expenseResult != DBNull.Value ? Convert.ToDecimal(expenseResult) : 0;

                    incomeMonthly.Text = totalIncome.ToString();
                    expenseMonthly.Text = totalExpense.ToString();
                }
                catch (Exception) 
                {
                    MessageBox.Show("Грешка при зареждане на статистиката.");
                }
            }
        }
        public void RefreshData()
        {
            tableCombo_SelectedIndexChanged(null, EventArgs.Empty);
            MonthlyStats();
        }
        private void mainForm_Load(object sender, EventArgs e)
        {
            tableCombo_SelectedIndexChanged(null, EventArgs.Empty);
            MonthlyStats();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
