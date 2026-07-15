using Course_work.DB_helper;
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Course_work
{
    public partial class Expenses : Form
    {
        private int selectedExpenseId = -1;
        private mainForm mainForm;
        private DbHelper dbHelper;
        public Expenses(mainForm parrentForm)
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
                    string query = "SELECT id, Стойност, Описание, Категория, Дата FROM Разходи";
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    expenseDvg.DataSource = dataTable;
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
            if (string.IsNullOrWhiteSpace(expenseAmountTb.Text) || string.IsNullOrWhiteSpace(expenseDescriptionTb.Text) ||
                expensesCategory.SelectedItem == null || expenseDatePicker.Value == null)
            {
                MessageBox.Show("Моля попълнете всички полета");
                return false;
            }

            if (!double.TryParse(expenseAmountTb.Text, out _))
            {
                MessageBox.Show("Моля въведете валидна стойност на разхода.");
                return false;
            }

            return true;
        }
        private void AddEntry()
        {
            double expenseAmount = double.Parse(expenseAmountTb.Text);
            string expenseDescription = expenseDescriptionTb.Text;
            string expenseCategory = expensesCategory.SelectedItem?.ToString();
            string expenseDate = expenseDatePicker.Value.ToString("yyyy-MM-dd");

            string query = "INSERT INTO Разходи (Стойност, Описание, Категория, Дата) " +
                           "VALUES (@expenseAmount, @expenseDescription, @expenseCategory, @expenseDate)";
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@expenseAmount", expenseAmount);
                        command.Parameters.AddWithValue("@expenseDescription", expenseDescription);
                        command.Parameters.AddWithValue("@expenseCategory", expenseCategory);
                        command.Parameters.AddWithValue("@expenseDate", expenseDate);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Разхода е добавен успешно.");
                        }
                        else
                        {
                            MessageBox.Show("Неуспешно добавяне на разхода.");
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
        private void EditEntry()
        {
            if (selectedExpenseId == -1)
            {
                MessageBox.Show("Не е избран разход за промяна");
                return;
            }

            double expenseAmount = double.Parse(expenseAmountTb.Text);
            string expenseDescription = expenseDescriptionTb.Text;
            string expenseCategory = expensesCategory.SelectedItem?.ToString();
            string expenseDate = expenseDatePicker.Value.ToString("yyyy-MM-dd");

            string query = "UPDATE Разходи SET Стойност = @expenseAmount, Описание = @expenseDescription, "+
                "Категория = @expenseCategory, Дата = @expenseDate WHERE id = @id";
            using (SQLiteConnection connection = dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@expenseAmount", expenseAmount);
                        command.Parameters.AddWithValue("@expenseDescription", expenseDescription);
                        command.Parameters.AddWithValue("@expenseCategory", expenseCategory);
                        command.Parameters.AddWithValue("@expenseDate", expenseDate);
                        command.Parameters.AddWithValue("@id", selectedExpenseId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Разхода е променен успешно.");
                        }
                        else
                        {
                            MessageBox.Show("Неуспешна промяна на разхода.");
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
        private void editEntryBtn_Click(object sender, EventArgs e)
        {
            if (selectedExpenseId == -1) 
            {
                MessageBox.Show("Моля изберете разход, който да промените");
                return;
            }

            if (ValidateInputs())
            {
                EditEntry(); 
                LoadData();
                ClearFields();
                mainForm.RefreshData();

            }
        }
        private void expenseDvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = expenseDvg.Rows[e.RowIndex];
                selectedExpenseId = Convert.ToInt32(row.Cells["id"].Value);
                expenseAmountTb.Text = row.Cells["Стойност"].Value.ToString();
                expenseDescriptionTb.Text = row.Cells["Описание"].Value.ToString();
                expensesCategory.SelectedItem = row.Cells["Категория"].Value.ToString();
                DateTime expenseDate = Convert.ToDateTime(row.Cells["Дата"].Value);
                expenseDatePicker.Value = expenseDate;
            }
        }
        private void ClearFields()
        {
            expenseAmountTb.Clear();
            expenseDescriptionTb.Clear();
            expensesCategory.SelectedItem= null;
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void deleteEntrybtn_Click(object sender, EventArgs e)
        {
            DeleteEntry();
            LoadData();
            ClearFields();
            mainForm.RefreshData();

        }
        private void DeleteEntry()
        {
            if (selectedExpenseId == -1)
            {
                MessageBox.Show("Не сте избрали разход, който да изтриете");
                return;
            }
            int id = int.Parse(selectedExpenseId.ToString());
            using(SQLiteConnection connection= dbHelper.GetConnection())
            {
                try
                {
                    dbHelper.OpenConnection(connection);
                    string query = "DELETE FROM Разходи WHERE id = @Id";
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

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
