using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace WPFJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string FilePath = "person.json";
        public MainWindow()
        {
            InitializeComponent();
        }

        public void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var person = new Person()
                {
                    Name = NameTextBox.Text,
                    // if age = ? age -- if age else 0 
                    Age = int.TryParse(AgeTextBox.Text, out int age) ? age : 0,
                    Email = EmailTextBox.Text,


                };
                //serialize objet to Json  -  desterilized json to object 


                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                };

                string jsonString = JsonSerializer.Serialize(person, options);
                File.WriteAllText(FilePath, jsonString);

                JsonOutputTextBox.Text = jsonString;
                StatusTextBox.Text = $"Saved to {FilePath}";
                StatusTextBox.Foreground = Brushes.Green;



            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong");
                Console.WriteLine(ex);
                StatusTextBox.Foreground = Brushes.Red;
            }

        }

        public void LoadButtonClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    StatusTextBox.Text = "No save file found";
                    StatusTextBox.Foreground = Brushes.Orange;
                    return;
                }
                //DeSerialize 
                string jsonString = File.ReadAllText(FilePath);
                var person = JsonSerializer.Deserialize<Person>(jsonString);

                if (person != null)
                {
                    NameTextBox.Text = person.Name;
                    AgeTextBox.Text = person.Age.ToString();
                    EmailTextBox.Text = person.Email;

                    JsonOutputTextBox.Text = jsonString;
                    StatusTextBox.Text = $"Loaded from {FilePath}";
                }

            }
            catch (Exception ex)
            {
                StatusTextBox.Text = $"Error {ex.Message}";

                StatusTextBox.Foreground = Brushes.Red;
            }

        }

        public void ClearButtonClick(object sender, RoutedEventArgs e)
        {
            //found through x:name
            NameTextBox.Clear();
            AgeTextBox.Clear();
            EmailTextBox.Clear();
            JsonOutputTextBox.Clear();
            StatusTextBox.Text = string.Empty;
        }


    }
}