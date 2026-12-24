using System.Windows;

namespace Ascon.Pilot.SDK.GraphicLayerSample
{
    public partial class GraphicLayerElementSettingsView
    {
        public GraphicLayerElementSettingsView()
        {
            InitializeComponent();
        }

        private void OnSaveButtonClicked(object sender, RoutedEventArgs e)
        {
            if (DataContext is GraphicLayerElementSettingsModel model)
            {
                var includeStamp = true;
                model.SaveSettings(PathButtonEdit.Text, TxbScale.Text, TxbAngle.Text, includeStamp);
                Close();
            }
        }

        private void OnCancelButtonClicked(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}