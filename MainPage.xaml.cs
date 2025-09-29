using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ReproRemainingItemsThresholdMiscount
{
    public partial class MainPage : ContentPage
    {

        public ObservableCollection<int> Items { get; set; } = [0,0,0];

        public MainPage()
        {
            InitializeComponent();
        }

        private void CollectionView_RemainingItemsThresholdReached(object sender, EventArgs e)
        {
            Items.Add(0);
        }
    }
}
