using System.Collections.ObjectModel;
using System.Windows;

namespace PasswortManager
{
    public partial class PasswordInfo : Window
    {
        // Diese ObservableCollection wird zur Anzeige der Eigenschaften und Werte verwendet
        public ObservableCollection<PasswordInfoItem> PasswordInfoItems { get; set; }

        public PasswordInfo(UserDaten entry)
        {
            InitializeComponent();

            // Fülle die Liste mit den Eigenschaften von UserDaten
            PasswordInfoItems = new ObservableCollection<PasswordInfoItem>
            {
                new PasswordInfoItem { Name = "Salt",                           Value = entry.Salt },
                new PasswordInfoItem { Name = "Encrypted Password",             Value = entry.EncryptPasswordWithAES},
                new PasswordInfoItem { Name = "Encrypted Password (with Salt)", Value = entry.EncryptPasswordWithAESAndSalt },
                new PasswordInfoItem { Name = "Key",                            Value = entry.Base64Key },
                new PasswordInfoItem { Name = "IV",                             Value = entry.Base64IV },
                new PasswordInfoItem { Name = "Hashed Password (with Salt)",    Value = entry.HashedPasswordWithSalt }
            };

            // Setze den DataContext, um die Datenbindung zu ermöglichen
            DataContext = this;
            PasswordInfoWindow.Title = entry.Website ;
        }
    }
}
