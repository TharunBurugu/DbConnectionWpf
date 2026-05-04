using DbConnectionViaWpf.Db;
using DbConnectionViaWpf.StdModels;
using System.Collections.ObjectModel;
using System.Net;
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

namespace DbConnectionViaWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ViewModel viewModel;
        public MainWindow()
        {
            InitializeComponent();
            var Db = new StdDb();
            viewModel = new ViewModel(Db, this);
            this.DataContext = viewModel;
        }

        

        public void LoadDb()
        {
            using (var db = new StdDb())
            {
                foreach (var data in db.entities.ToList())
                {
                    viewModel.Dbcontext.entities.Add(data);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var std = new StdModel()
            {
                Name = viewModel.Name,
                Address = viewModel.Address,
                Section = viewModel.Section,
                Type = viewModel.Type,
            };

            
            viewModel.Dbcontext.entities.Add(std);
            viewModel.Dbcontext.SaveChanges();

            // Clear input fields 

            viewModel.Name = string.Empty;
            viewModel.Section = 0;
            viewModel.Address = string.Empty;
            viewModel.Type = string.Empty;

            LoadDb();
        }

        //viewModel.Items.Add(lvTextBox.Text);
        //lvTextBox.Clear();
    }

}