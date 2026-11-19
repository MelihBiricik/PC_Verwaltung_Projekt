using Avalonia.Controls;

namespace PCVerwaltung
{
    public partial class AllListsView : UserControl
    {
        public AllListsView()
        {
            InitializeComponent();
            DataContext = App.Data;
        }
    }
}
