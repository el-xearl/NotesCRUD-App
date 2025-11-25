using Microsoft.Data.SqlClient;
using System.Data;

namespace notdeneme
{

    public partial class Form1 : Form
    {
        string connectionString = "Server=SERHATOZDAMAR\\SQLEXPRESS;Database=test3;Trusted_Connection=True;";
        
        public Form1()
        {
            InitializeComponent();
            LoadNotes();
         

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            
                using (SqlConnection conn = new SqlConnection("Server=SERHATOZDAMAR\\SQLEXPRESS;Database=test3;Trusted_Connection=True;"))
                {
                    conn.Open();

                    string query = "INSERT INTO Notes (Title, Category, IsImportant) VALUES (@Title, @Category, @IsImportant)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                    cmd.Parameters.Add("@IsImportant", SqlDbType.Bit).Value = checkBox1.Checked ? 1 : 0;

                    cmd.ExecuteNonQuery();
                }

                LoadNotes(); // Listeyi yenile
            

        }
        void LoadNotes()
        {
            lstNotes.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Title FROM Notes ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstNotes.Items.Add(reader["Id"] + " - " + reader["Title"]);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstNotes.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kayýt seç.");
                return;
            }

            string selected = lstNotes.SelectedItem.ToString();
            int id = int.Parse(selected.Split('-')[0].Trim());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Notes WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            LoadNotes();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadNotes();
        }
    }
}
