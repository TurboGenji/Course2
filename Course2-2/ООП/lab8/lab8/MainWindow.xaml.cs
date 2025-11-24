using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace lab8
{


    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper()
        {
            _connectionString = "Server=LALL\\SQLEXPRESS;Database=OOPCourse;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public void AddItem(Item item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var cmd = new SqlCommand(
                            "INSERT INTO Items (Name, Price, Photo) VALUES (@Name, @Price, @Photo)",
                            connection, transaction);
                        cmd.Parameters.AddWithValue("@Name", item.Name);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Photo", item.PhotoName ?? (object)DBNull.Value);

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                    }
                }
            }
        }

        public DataTable GetItems(string? orderby = null)
        {
            var dt = new DataTable();
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    if (!string.IsNullOrEmpty(orderby))
                    {
                        orderby = "ORDER BY " + orderby;
                    }
                    var query = $"SELECT * FROM Items {orderby}";
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        var reader = cmd.ExecuteReader();
                        dt.Load(reader);
                    }
                }
                catch {
                    var query = "create table Items(" +
                        "Name varchar(50) primary key" +
                        ")";
                    var cmd = new SqlCommand(query, connection);
                    cmd.ExecuteNonQuery();
                }
                return dt;
            }
        }

        public void UpdateItem(Item item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var cmd = new SqlCommand(
                            "UPDATE Items SET FDescription = @FDescription, Price = @Price, PhotoName = @Photo WHERE Name = @Name",
                            connection, transaction);
                        cmd.Parameters.AddWithValue("@Name", item.Name);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@FDescription", item.FDescription);
                        cmd.Parameters.AddWithValue("@PhotoName", item.PhotoName ?? (object)DBNull.Value);

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                    }
                }
            }
        }

        public void DeleteItem(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var cmd = new SqlCommand(
                            "DELETE FROM Items WHERE Id = @Id",
                            connection, transaction);
                        cmd.Parameters.AddWithValue("@Id", id);

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                    }
                }
            }
        }
        public DataTable? lab8(double price)
        {
            using (var connection = new SqlConnection(_connectionString)) {
                connection.Open();
                try
                {
                    var dt = new DataTable();
                    var cmd = new SqlCommand("lab8");
                    cmd.Parameters.AddWithValue("@price", price);
                    var reader = cmd.ExecuteReader();
                    dt.Load(reader);
                    return dt;
                }
                catch { }
            }
            return null;
        }
    }


    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DatabaseHelper db;

        public MainWindow()
        {
            InitializeComponent();
            db = new DatabaseHelper();
            LoadItems();
        }

        private void LoadItems()
        {
            DataTable itemsTable = db.GetItems();
            ItemsDataGrid.ItemsSource = itemsTable.DefaultView;
        }
    }
}