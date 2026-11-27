using System.Diagnostics.Eventing.Reader;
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
using MySql.Data.MySqlClient;

namespace adatbazisautok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string connectionString = "datasource=localhost;port=3306;username=root;password=;database=autodb;";
            string query = "SELECT * FROM autok";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
            MySqlDataReader reader;
            try
            {
                databaseConnection.Open();
                reader = commandDatabase.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        string rendszam = reader.GetString(0);
                        string marka = reader.GetString(1);
                        string szin = reader.GetString(2);
                        richtextbox.AppendText(rendszam + " " + marka + " " + szin + "\n");
                        richtextbox.AppendText(Environment.NewLine);
                    }
                }
                else
                {
                    richtextbox.AppendText("nincs sor");
                }
                databaseConnection.Close();

            }
            catch (Exception ex)
            {
                richtextbox.AppendText("nagy a baj");
                MessageBox.Show(ex.Message);

            }
        }

        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void markaazonosbutton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string connectionString = "datasource=localhost;port=3306;username=root;password=;database=autodb;";
            string rendszam = rendszamtext.Text;
            string marka = markatext.Text;
            string szin = szintext.Text;
            string query = "INSERT INTO autok (rendszam, marka, szin) VALUES ('" + rendszam + "', '" + marka + "', '" + szin + "')";
            MySqlConnection databaseConnection = new MySqlConnection(connectionString);
            MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection);
            try
            {
                databaseConnection.Open();
                commandDatabase.ExecuteNonQuery();
                databaseConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}