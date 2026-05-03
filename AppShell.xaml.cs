using GloveBox.Views;

namespace GloveBox
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("AddVehiclePage", typeof(AddVehiclePage));
            Routing.RegisterRoute("EditVehiclePage", typeof(EditVehiclePage));
            Routing.RegisterRoute("VehicleDetailPage", typeof(VehicleDetailPage));
            Routing.RegisterRoute("AddFuelRecordPage", typeof(AddFuelRecordPage));
            Routing.RegisterRoute("EditFuelRecordPage", typeof(EditFuelRecordPage));
            Routing.RegisterRoute("AddRepairRecordPage", typeof(AddRepairRecordPage));
            Routing.RegisterRoute("EditRepairRecordPage", typeof(EditRepairRecordPage));
            Routing.RegisterRoute("SettingsPage", typeof(SettingsPage));
            Routing.RegisterRoute("PhotoViewerPage", typeof(PhotoViewerPage));
        }
    }
}
