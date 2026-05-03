using GloveBox.Converters;
using GloveBox.Services.Interfaces;
using System.Globalization;

namespace GloveBox.Services
{
    public class SettingsService : ISettingsService
    {
        private const string ThemeKey = "app_theme";
        private const string LanguageKey = "app_language";

        public event EventHandler? SettingsChanged;

        private static readonly Dictionary<string, Dictionary<string, string>> _fallback = new()
        {
            ["MyVehicles"] = new() { ["en"] = "My Vehicles", ["bg"] = "Моите Автомобили" },
            ["AddVehicle"] = new() { ["en"] = "+ Add Vehicle", ["bg"] = "+ Добави Автомобил" },
            ["NoVehicles"] = new() { ["en"] = "No vehicles found. Add your first vehicle!", ["bg"] = "Няма автомобили. Добави първия си!" },
            ["Make"] = new() { ["en"] = "Make", ["bg"] = "Марка" },
            ["Model"] = new() { ["en"] = "Model", ["bg"] = "Модел" },
            ["Year"] = new() { ["en"] = "Year", ["bg"] = "Година" },
            ["InitialOdometer"] = new() { ["en"] = "Initial Odometer (km)", ["bg"] = "Начален Одометър (км)" },
            ["SaveVehicle"] = new() { ["en"] = "Save Vehicle", ["bg"] = "Запази Автомобил" },
            ["EditVehicle"] = new() { ["en"] = "Edit Vehicle", ["bg"] = "Редактирай Автомобил" },
            ["DeleteVehicle"] = new() { ["en"] = "Delete Vehicle", ["bg"] = "Изтрий Автомобил" },
            ["DeleteVehicleConfirm"] = new() { ["en"] = "This will also delete all fuel and repair records. Continue?", ["bg"] = "Това ще изтрие и всички записи. Продължи?" },
            ["SaveChanges"] = new() { ["en"] = "Save Changes", ["bg"] = "Запази Промените" },
            ["VehicleDetails"] = new() { ["en"] = "Vehicle Details", ["bg"] = "Детайли за Автомобила" },
            ["FuelRecords"] = new() { ["en"] = "Fuel", ["bg"] = "Гориво" },
            ["RepairRecords"] = new() { ["en"] = "Repairs", ["bg"] = "Ремонти" },
            ["AddFuelRecord"] = new() { ["en"] = "+ Add Fuel Record", ["bg"] = "+ Добави Зареждане" },
            ["AddRepairRecord"] = new() { ["en"] = "+ Add Repair Record", ["bg"] = "+ Добави Ремонт" },
            ["FuelFillUp"] = new() { ["en"] = "Fuel Fill-Up Details", ["bg"] = "Детайли за Зареждане" },
            ["RepairDetails"] = new() { ["en"] = "Repair Details", ["bg"] = "Детайли за Ремонт" },
            ["Date"] = new() { ["en"] = "Date", ["bg"] = "Дата" },
            ["Odometer"] = new() { ["en"] = "Odometer (km)", ["bg"] = "Одометър (км)" },
            ["Liters"] = new() { ["en"] = "Liters", ["bg"] = "Литри" },
            ["PricePerLiter"] = new() { ["en"] = "Price Per Liter", ["bg"] = "Цена на Литър" },
            ["Description"] = new() { ["en"] = "Description", ["bg"] = "Описание" },
            ["Cost"] = new() { ["en"] = "Cost", ["bg"] = "Цена" },
            ["TotalCost"] = new() { ["en"] = "Total Cost", ["bg"] = "Обща Сума" },
            ["ReceiptPhoto"] = new() { ["en"] = "Receipt Photo", ["bg"] = "Снимка на Касова Бележка" },
            ["TakePhoto"] = new() { ["en"] = "📷  Take Photo of Receipt", ["bg"] = "📷  Снимай Касова Бележка" },
            ["PickPhoto"] = new() { ["en"] = "🖼️  Pick from Gallery", ["bg"] = "🖼️  Избери от Галерията" },
            ["NoPhoto"] = new() { ["en"] = "No photo taken yet.", ["bg"] = "Няма направена снимка." },
            ["SaveFuelRecord"] = new() { ["en"] = "Save Fuel Record", ["bg"] = "Запази Зареждане" },
            ["SaveRepairRecord"] = new() { ["en"] = "Save Repair Record", ["bg"] = "Запази Ремонт" },
            ["EditFuelRecord"] = new() { ["en"] = "Edit Fuel Record", ["bg"] = "Редактирай Зареждане" },
            ["EditRepairRecord"] = new() { ["en"] = "Edit Repair Record", ["bg"] = "Редактирай Ремонт" },
            ["DeleteRecord"] = new() { ["en"] = "Delete Record", ["bg"] = "Изтрий Запис" },
            ["DeleteFuelConfirm"] = new() { ["en"] = "Delete this fuel record?", ["bg"] = "Изтрий този запис за зареждане?" },
            ["DeleteRepairConfirm"] = new() { ["en"] = "Delete this repair record?", ["bg"] = "Изтрий този запис за ремонт?" },
            ["NoFuelRecords"] = new() { ["en"] = "No fuel records yet.", ["bg"] = "Няма записи за зареждане." },
            ["NoRepairRecords"] = new() { ["en"] = "No repair records yet.", ["bg"] = "Няма записи за ремонти." },
            ["Settings"] = new() { ["en"] = "Settings", ["bg"] = "Настройки" },
            ["Theme"] = new() { ["en"] = "Theme", ["bg"] = "Тема" },
            ["Language"] = new() { ["en"] = "Language", ["bg"] = "Език" },
            ["Light"] = new() { ["en"] = "Light", ["bg"] = "Светла" },
            ["Dark"] = new() { ["en"] = "Dark", ["bg"] = "Тъмна" },
            ["Delete"] = new() { ["en"] = "Delete", ["bg"] = "Изтрий" },
            ["Cancel"] = new() { ["en"] = "Cancel", ["bg"] = "Откажи" },
            ["EditVehicleBtn"] = new() { ["en"] = "✏️ Edit Vehicle", ["bg"] = "✏️ Редактирай" },
            ["LabelMakeField"] = new() { ["en"] = "Make", ["bg"] = "Марка" },
            ["LabelModelField"] = new() { ["en"] = "Model", ["bg"] = "Модел" },
            ["LabelYearField"] = new() { ["en"] = "Year", ["bg"] = "Година" },
            ["UnitKm"] = new() { ["en"] = "km", ["bg"] = "км." },
            ["UnitL"] = new() { ["en"] = "L", ["bg"] = "л." },
            ["UnitCurrency"] = new() { ["en"] = "€", ["bg"] = "€" },
        };

        private string _langCode = "en";

        public string Theme
        {
            get => Preferences.Get(ThemeKey, "Light");
            set
            {
                Preferences.Set(ThemeKey, value);
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string Language
        {
            get => Preferences.Get(LanguageKey, "English");
            set
            {
                Preferences.Set(LanguageKey, value);
                _langCode = value == "Bulgarian" ? "bg" : "en";
                LocalizedDateConverter.CurrentLanguage = value;
                SettingsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public SettingsService()
        {
            var saved = Language;
            _langCode = saved == "Bulgarian" ? "bg" : "en";
            LocalizedDateConverter.CurrentLanguage = saved;
        }

        public string Translate(string key)
        {
            if (_fallback.TryGetValue(key, out var langs) &&
                langs.TryGetValue(_langCode, out var val))
                return val;
            return key;
        }
    }
}