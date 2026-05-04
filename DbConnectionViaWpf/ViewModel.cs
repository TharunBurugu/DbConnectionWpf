using DbConnectionViaWpf.Db;
using DbConnectionViaWpf.StdModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DbConnectionViaWpf
{
    public class ViewModel : INotifyPropertyChanged
    {


        public ObservableCollection<StdModel> _items;

        public StdDb Dbcontext;

        private string _name;
        private int _section;
        private string _address;
        private string _type;

        public string Name
        {
            get => _name;
            set { _name = value; OnpropertyChanged(nameof(Name)); }
        }

        public int Section
        {
            get => _section;
            set { _section = value; OnpropertyChanged(nameof(Section)); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnpropertyChanged(nameof(Address)); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnpropertyChanged(nameof(Type)); }
        }

        public MainWindow mainForm;
        public ViewModel(StdDb stdDb, MainWindow mainWindow)
        {
            Dbcontext = stdDb;
            this.mainForm = mainWindow;
        }
        

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnpropertyChanged(string prop)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
