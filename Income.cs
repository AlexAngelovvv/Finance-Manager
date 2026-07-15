using Course_work.DB_helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Course_work
{
    public partial class Income : Form
    {
        private int selectedIncomeId = -1;
        DbHelper dbHelper;
        private mainForm mainForm;
        public Income(mainForm parrentForm)
        {
            dbHelper = new DbHelper();
            InitializeComponent();
            LoadData();
            mainForm = parrentForm;
        }
        private void LoadData()
        {
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    string query = "SELECT id, Стойност, Описание, Категория, Дата FROM Приходи";
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    incomeDvg.DataSource = dataTable;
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
        private void OnlyNumbers(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            else if (e.KeyChar == '.')
            {
                if (textBox != null && textBox.Text.Contains("."))
                {
                    e.Handled = true;
                }
            }
            else if (textBox != null && textBox.Text.Contains("."))
            {
                int indexOfDecimal = textBox.Text.IndexOf('.');
                if (textBox.SelectionStart > indexOfDecimal && textBox.Text.Substring(indexOfDecimal + 1).Length >= 2)
                {
                    e.Handled = true;
                }
            }
        }
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(incomeAmountTb.Text) || string.IsNullOrWhiteSpace(incomeDescriptionTb.Text) ||
                incomesCategory.SelectedItem == null || incomeDatePicker.Value == null)
            {
                MessageBox.Show("Моля попълнете всички полета");
                return false;
            }

            if (!double.TryParse(incomeAmountTb.Text, out _))
            {
                MessageBox.Show("Моля въведете валидна сума за прихода.");
                return false;
            }

            return true;
        }
        private void addEntryBtn_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                AddEntry();
                LoadData();
                ClearFields();
                mainForm.RefreshData();
            }
        }
        private void AddEntry()
        {
            double incomeAmount = double.Parse(incomeAmountTb.Text);
            string incomeDescription = incomeDescriptionTb.Text;
            string incomeCategory = incomesCategory.SelectedItem?.ToString();
            string incomeDate = incomeDatePicker.Value.ToString("yyyy-MM-dd");

            string query = "INSERT INTO Приходи (Стойност, Описание, Категория, Дата) " +
                           "VALUES (@incomeAmount, @incomeDescription, @incomeCategory, @incomeDate)";
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@incomeAmount", incomeAmount);
                        command.Parameters.AddWithValue("@incomeDescription", incomeDescription);
                        command.Parameters.AddWithValue("@incomeCategory", incomeCategory);
                        command.Parameters.AddWithValue("@incomeDate", incomeDate);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Expense added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add the expense.");
                        }
                    }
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
        private void EditEntry()
        {
            if (selectedIncomeId == -1)
            {
                MessageBox.Show("Не сте избрали приход за промяна.");
                return;
            }

            double incomeAmount = double.Parse(incomeAmountTb.Text);
            string incomeDescription = incomeDescriptionTb.Text;
            string incomeCategory = incomesCategory.SelectedItem?.ToString();
            string incomeDate = incomeDatePicker.Value.ToString("yyyy-MM-dd"); // Get the selected date

            string query = "UPDATE Приходи SET Стойност = @incomeAmount, Описание = @incomeDescription, " +
                "Категория = @incomeCategory, Дата = @incomeDate WHERE id = @id";
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@incomeAmount", incomeAmount);
                        command.Parameters.AddWithValue("@incomeDescription", incomeDescription);
                        command.Parameters.AddWithValue("@incomeCategory", incomeCategory);
                        command.Parameters.AddWithValue("@incomeDate", incomeDate); // Update the date
                        command.Parameters.AddWithValue("@id", selectedIncomeId); // Use the 'id' to identify the record

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Приходът е променен успешно");
                        }
                        else
                        {
                            MessageBox.Show("Неуспешна промяна на прихода");
                        }
                    }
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
        private void DeleteEntry()
        {
            if (selectedIncomeId == -1)
            {
                MessageBox.Show("Не сте избрали приход, който да изтриете");
                return;
            }
            int id = int.Parse(selectedIncomeId.ToString());
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    string query = "DELETE FROM Приходи WHERE id = @Id";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Изтриването е успешно");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    dbHelper.CloseConnection(connection);
                }
            }
        }
        private void ClearFields()
        {
            incomeAmountTb.Clear();
            incomeDescriptionTb.Clear();
            incomesCategory.SelectedItem = null;
        }
        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void editEntryBtn_Click(object sender, EventArgs e)
        {
            if (selectedIncomeId == -1)
            {
                MessageBox.Show("Моля, изберете приход, който да промените");
                return;
            }

            if (ValidateInputs())
            {
                EditEntry(); // Update the selected expense
                LoadData();
                ClearFields();
                mainForm.RefreshData();

            }
        }
        private void expenseDvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = incomeDvg.Rows[e.RowIndex];
                selectedIncomeId = Convert.ToInt32(row.Cells["id"].Value);
                incomeAmountTb.Text = row.Cells["Стойност"].Value.ToString();
                incomeDescriptionTb.Text = row.Cells["Описание"].Value.ToString();
                incomesCategory.SelectedItem = row.Cells["Категория"].Value.ToString();
                DateTime expenseDate = Convert.ToDateTime(row.Cells["Дата"].Value);
                incomeDatePicker.Value = expenseDate; 
            }
        }

        private void deleteEntrybtn_Click(object sender, EventArgs e)
        {
            DeleteEntry();
            LoadData();
            ClearFields();
            mainForm.RefreshData();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
