using encryptionLibrary;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PasswortManager
{
    public partial class MainWindow : Window
    {
        private const string UsersFilePath = "users.json"; // Dateipfad für die Benutzerdatei
        private const string AllUserAccountsFilePath = "AllUserAccountsFilePath.json"; // Pfad zur zentralen Datei, die alle Benutzerdaten speichert
        private ObservableCollection<User> users; // Liste, um die Benutzer zu speichern

        public MainWindow()
        {
            InitializeComponent();
            LoadUsers(); // Benutzer aus der JSON-Datei laden
            UsersToComboBox(); // Benutzer in die ComboBox einfügen
            ShowLoginField();
        }
       
        // Methode zum Laden der Benutzer aus der JSON-Datei
        private void LoadUsers()
        {
            if (File.Exists(UsersFilePath))
            {
                var json = File.ReadAllText(UsersFilePath); // JSON-Inhalt lesen
                // Benutzer deserialisieren oder leere Liste erstellen, wenn keine vorhanden ist
                //users = JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
                users = JsonConvert.DeserializeObject<ObservableCollection<User>>(json) ?? [];
            }
            else users = new ObservableCollection<User>(); // Leere Liste erstellen, wenn die Datei nicht existiert
        }

        #region Anmelde-Bereich 

        // Methode, die aufgerufen wird, wenn der Anmeldebutton geklickt wird
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserComboBox.SelectedItem == null)
            {
                ResultTextBlock.Content = "Wähle einen Benutzer aus der Liste aus!";
                return;
            }
            string username = UserComboBox.SelectedItem.ToString();
            string password ;
            password = (LoginPasswordInput.Visibility == Visibility.Visible)
             ? LoginPasswordInput.Password
             : LoginPasswordInputTB.Text;

            // Validierung der Eingaben
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ResultTextBlock.Content = "Benutzername und Passwort dürfen nicht leer sein."; // Fehlermeldung bei leerer Eingabe
                return;
            }

            // Überprüfen der Anmeldeinformationen
            if (ValidateLogin(username, password))
            {
                ResultTextBlock.Content = "Anmeldung erfolgreich!";               // Erfolgreiche Anmeldung
                BenutzerAccount benutzerAccount = new BenutzerAccount(username);    // Neues Fenster für Benutzerkonto öffnen
                benutzerAccount.Show();  // Benutzerkonto-Fenster anzeigen
                this.Close();           // Schließt das Hauptfenster (MainWindow)
            }
            else ResultTextBlock.Content = "Ungültige Anmeldeinformationen."; // Fehlermeldung bei falschen Anmeldedaten
        }

        // Methode zur Validierung der Anmeldeinformationen
        private bool ValidateLogin(string username, string password)
        {
            // Sucht den ersten Benutzer in der Liste 'users', dessen Benutzernamen mit dem angegebenen 'username' übereinstimmt
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null) return false; // Benutzer existiert nicht

            // Entschlüsseln des gespeicherten Passworts mit Salt (2 Rückgabewerte)
            (string decryptedPassword, string _) = PasswortVerschluesseln.DecryptPasswordWithAESAndSalt(user.EncryptedPassword, user.Base64Key, user.Base64IV);

            return decryptedPassword == password; // True, wenn die Passwörter übereinstimmen
        }
        #endregion

        #region Registrierungs-Bereich

        // Methode zum Registrieren eines neuen Benutzers
        private void BtnRegistrieren_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginUsernameInput.Text; 
            string password, passwordAgain;

            // Passwort und Passwort-Wiederholung basierend auf der Sichtbarkeit des PasswordBox oder TextBox abrufen
            password = (LoginPasswordInput.Visibility == Visibility.Visible)
            ? LoginPasswordInput.Password
            : LoginPasswordInputTB.Text;
            passwordAgain = (LoginPasswordInputAgain.Visibility == Visibility.Visible)
            ? LoginPasswordInputAgain.Password
            : LoginPasswordInputAgainTB.Text;

            // Validierung der Eingaben - Benutzername und Passwörter dürfen nicht leer sein
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordAgain))
            {
                ResultTextBlock.Content = "Benutzername und Passwort dürfen nicht leer sein.";
                return;
            }
            // Überprüfung, ob die Passwörter übereinstimmen
            if (password != passwordAgain)
            {
                ResultTextBlock.Content = "Passwörter stimmen nicht überein.";
                return;
            }
            // Überprüfung der Passwortstärke (Länge, Groß-/Kleinschreibung, Zahlen)
            if (!ValidatePasswordStrength(password)) return;

            // Benutzer registrieren und Überprüfung, ob der Benutzername bereits existiert
            if (RegisterUser(username, password))
            {
                ShowLoginField();
                UsersToComboBox(); // ComboBox aktualisieren
                ClearInputFields();
                ResultTextBlock.Content = "Registrierung erfolgreich! Du kannst dich jetzt anmelden."; // Erfolgreiche Registrierung
            }
            else ResultTextBlock.Content = "Registrierung fehlgeschlagen. Benutzername möglicherweise bereits vergeben."; // Fehlermeldung
        }

        // Methode zur Validierung der Passwortstärke
        private bool ValidatePasswordStrength(string password)
        {
            if (password.Length < 8 || !password.Any(char.IsDigit) || 
                !password.Any(char.IsUpper) ||  !password.Any(char.IsLower) )               // !password.Any(char.IsAsciiLetterOrDigit)
            {
                ResultTextBlock.Content = "Passwort muss mindestens 8 Zeichen lang sein und sowohl \nGroß- als auch Kleinbuchstaben sowie Zahlen enthalten.";
                return false;
            }
            return true;
        }

        // Methode zur Registrierung eines neuen Benutzers
        private bool RegisterUser(string username, string password)
        {
            if (users.Any(u => u.Username == username))  return false; // Benutzername ist bereits vergeben

            // Passwort verschlüsseln und zugehörige Schlüssel (Salt, IV) generieren
            string encryptedPassword = PasswortVerschluesseln.EncryptPasswordWithAESAndSalt(
                password, out string base64Key, out string base64IV, out string base64Salt);

            // Neuen Benutzer erstellen
            var newUser = new User
            {
                Username = username,
                Salt = base64Salt,
                EncryptedPassword = encryptedPassword,
                Base64Key = base64Key,
                Base64IV = base64IV
            };

            users.Add(newUser); // Benutzer zur Liste hinzufügen
            SaveUsers(); // Änderungen speichern
            return true; // Registrierung erfolgreich
        }

        // Methode zum Speichern der Benutzer in die JSON-Datei
        private void SaveUsers()
        {
            var json = JsonConvert.SerializeObject(users, Formatting.Indented); // Benutzer in JSON-Format umwandeln
            File.WriteAllText(UsersFilePath, json); // JSON-Daten in die Datei schreiben
        }
        #endregion

        #region User-Bereich
        // Event-Handler, der ausgeführt wird, wenn die Auswahl in der Benutzeroptionen-Liste geändert wird
        private void UserOptions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (UserOptions.SelectedItem is ListBoxItem selectedItem)
            {
                string selectedOption = selectedItem.Content.ToString();

                switch (selectedOption)
                {
                    case "Anmelden":
                        ShowLoginField(); // Login-Feld anzeigen
                        break;

                    case "Registrieren":
                        ShowRegisterField(); // Registrier-Feld anzeigen
                        break;

                    case "Benutzer bearbeiten":
                        ShowUserField();// Benutzerbearbeitungs-Feld anzeigen
                        break;

                    case "Account löschen":
                        DeleteUserField();// Benutzer-Lösch-Feld anzeigen
                        break;
                }
                UserOptions.SelectedItem = null;
                UserOptions.Visibility = Visibility.Hidden;
            }
        }

        // Event-Handler zum Anzeigen oder Verbergen der Benutzeroptionen
        private void BtnShowUserOptions_Click(object sender, RoutedEventArgs e)
        {
            // Zeigt oder versteckt die Benutzeroptionen basierend auf der aktuellen Sichtbarkeit
            UserOptions.Visibility = (UserOptions.Visibility == Visibility.Visible) ? Visibility.Collapsed : Visibility.Visible;

        }

        // Methode zum Speichern der Änderungen eines Benutzers (Benutzername und/oder Passwort)
        private void BtnSaveUserChanges(object sender, RoutedEventArgs e)
        {
            if (UserComboBox.SelectedItem == null)
            {
                SeltectedUserLabel.Content = string.Empty;
                ResultTextBlock.Content = "Wähle zuerst einen Benutzer aus der Liste aus.";
                return;
            }

            string currentUsername = UserComboBox.SelectedItem.ToString(); // Ausgewählten Benutzername abrufen

            string currentPassword = GetCurrentPassword();


            // Benutzer mit dem aktuellen Benutzernamen suchen
            var user = users.FirstOrDefault(u => u.Username == currentUsername);

            string newPassword = GetNewPassword();

            string newUsername = string.IsNullOrEmpty(LoginUsernameInput.Text) ? currentUsername : LoginUsernameInput.Text;


            if (!ValidatePasswordStrength(newPassword)) return;

            // Überprüfen, ob das aktuelle Passwort eingegeben wurde
            if (string.IsNullOrEmpty(currentPassword))
            {
                ResultTextBlock.Content = "Das aktuelle Passwort muss eingegeben werden.";
                return;
            }
            // Entschlüsseln des gespeicherten Passworts, um die Identität zu überprüfen
            var (decryptedPassword, _) = PasswortVerschluesseln.DecryptPasswordWithAESAndSalt(user.EncryptedPassword, user.Base64Key, user.Base64IV);
            
            if (decryptedPassword != currentPassword)
            {
                ResultTextBlock.Content = "Falsches Passwort.";
                return;
            }

            string encryptedPassword, base64Key, base64IV, base64Salt;

            if (!string.IsNullOrEmpty(newPassword))
            {
                encryptedPassword = PasswortVerschluesseln.EncryptPasswordWithAESAndSalt(newPassword, out  base64Key, out  base64IV, out  base64Salt);
            }
            else
            {
                encryptedPassword = user.EncryptedPassword;
                base64Key = user.Base64Key;
                base64IV = user.Base64IV;
                base64Salt = user.Salt;
            }

            // Benutzername aktualisieren
            user.Username = newUsername;
            user.EncryptedPassword = encryptedPassword;
            user.Base64Key = base64Key;
            user.Base64IV = base64IV;
            user.Salt  = base64Salt;
            
            ClearInputFields();
            ResultTextBlock.Content = "Daten erfolgreich aktuallisiert.";
            SaveUsers();// Änderungen speichern, wenn etwas geändert wurde
            if (currentUsername != newUsername)
            {
                UpdateUsernameInAccountData(currentUsername, newUsername);
                UsersToComboBox();
            }
        }

        private string GetCurrentPassword()
        {
            return (LoginPasswordInput.Visibility == Visibility.Visible) ? LoginPasswordInput.Password : LoginPasswordInputTB.Text;
        }

        private string GetNewPassword()
        {
            return (LoginPasswordInputAgain.Visibility == Visibility.Visible) ? LoginPasswordInputAgain.Password : LoginPasswordInputAgainTB.Text;
        }

        // Methode zum Löschen eines Benutzers
        private void DeleteAccount(object sender, RoutedEventArgs e)
        {
            if (UserComboBox.SelectedItem == null)
            {
                SeltectedUserLabel.Content = string.Empty;
                ResultTextBlock.Content = "Wähle zuerst einen Benutzer aus der Liste aus.";
                return;
            }
            string username = UserComboBox.SelectedItem.ToString(); // Benutzernamen abrufen
            string password, passwordAgain; 

            password = (LoginPasswordInput.Visibility == Visibility.Visible)
            ? LoginPasswordInput.Password
            : LoginPasswordInputTB.Text;
            passwordAgain = (LoginPasswordInputAgain.Visibility == Visibility.Visible)
            ? LoginPasswordInputAgain.Password
            : LoginPasswordInputAgainTB.Text;
            // Überprüfen, ob der Benutzername leer ist
            if (UserComboBox.SelectedItem == null)
            {
                ResultTextBlock.Content = "Wähle einen Benutzer aus der Liste aus!";
                return;
            }

            // Überprüfen, ob das Passwort leer ist
            if (string.IsNullOrWhiteSpace(password))
            {
                ResultTextBlock.Content = "Bitte das Passwort eingeben.";
                return;
            }

            // Benutzer in der Liste suchen
            var user = users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                // Fehlermeldung anzeigen, wenn Benutzer nicht existiert
                ResultTextBlock.Content = "Benutzer existiert nicht.";
                return;
            }

            // Entschlüsseln des gespeicherten Passworts
            var (decryptedPassword, _) = PasswortVerschluesseln.DecryptPasswordWithAESAndSalt(user.EncryptedPassword, user.Base64Key, user.Base64IV);

            if (password != passwordAgain)
            {
                ResultTextBlock.Content = "Passwörter stimmen nicht überein.";
                return;
            }
            // Wenn das eingegebene Passwort korrekt ist, Benutzer löschen
            if (decryptedPassword == password)
            {
                MessageBoxResult result = MessageBox.Show("Bist du sicher, dass du diesen Eintrag löschen möchtest?",
                                                        "Löschen bestätigen",
                                                        MessageBoxButton.YesNo,
                                                        MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    users.Remove(user); // Benutzer aus der Liste entfernen
                    SaveUsers(); // Änderungen speichern
                    DeleteUserDataInAccount(username); // Benutzerdaten in der zentralen Datei löschen
                    UsersToComboBox(); // ComboBox aktualisieren
                    ClearInputFields();
                    ResultTextBlock.Content = "Benutzer gelöscht."; // Rückmeldung anzeigen
                }
                else ResultTextBlock.Content = "Löschvorgang abgebrochen.";

            }
            else
            {
                // Fehlermeldung anzeigen, wenn das Passwort falsch ist
                ResultTextBlock.Content = "Das eingegebene Passwort ist falsch.";
            }
        }

        // Methode zum Löschen der Benutzerdaten in der zentralen Benutzerdatei
        private static void DeleteUserDataInAccount(string username)
        {
            // Laden der zentralen Passwortdatei
            if (File.Exists(AllUserAccountsFilePath))
            {
                var json = File.ReadAllText(AllUserAccountsFilePath); // JSON-Inhalt lesen
                var allUserDaten = JsonConvert.DeserializeObject<Dictionary<string, List<UserDaten>>>(json) ?? new Dictionary<string, List<UserDaten>>();

                // Benutzerdaten aus dem Dictionary entfernen
                if (allUserDaten.ContainsKey(username))
                {
                    allUserDaten.Remove(username); // Benutzerdaten löschen

                    // Geändertes Dictionary speichern
                    var updatedJson = JsonConvert.SerializeObject(allUserDaten, Formatting.Indented); // Änderungen in JSON umwandeln
                    File.WriteAllText(AllUserAccountsFilePath, updatedJson); // JSON in die Datei schreiben
                }
            }
        }

        // Aktualisiert den Benutzernamen auch in der zentralen Benutzerdatei
        private void UpdateUsernameInAccountData(string oldUsername, string newUsername)
        {
            if (File.Exists(AllUserAccountsFilePath))
            {
                var json = File.ReadAllText(AllUserAccountsFilePath); // JSON-Inhalt lesen
                var allUserDaten = JsonConvert.DeserializeObject<Dictionary<string, List<UserDaten>>>(json) ?? new Dictionary<string, List<UserDaten>>();

                // Wenn der alte Benutzername existiert, ändern wir ihn
                if (allUserDaten.ContainsKey(oldUsername))
                {
                    var userData = allUserDaten[oldUsername];
                    allUserDaten.Remove(oldUsername);
                    allUserDaten[newUsername] = userData; // Benutzerdaten mit neuem Benutzernamen speichern

                    // Änderungen zurück in die Datei schreiben
                    var updatedJson = JsonConvert.SerializeObject(allUserDaten, Formatting.Indented);
                    File.WriteAllText(AllUserAccountsFilePath, updatedJson);
                }
            }
        }
        #endregion

        #region Sichtbarkeit

        // Methode zum Anzeigen des Anmeldefensters
        private void ShowLoginField()
        {
            ClearInputFields();
            ResultTextBlock.Content = "Wähle einen Benutzer aus der Liste aus!";

            UserNameField.Visibility = Visibility.Collapsed;

            PasswortLabel.Content = "Passwort:";
            PasswordField.Visibility = Visibility.Visible;


            ComboBoxField.Visibility = Visibility.Visible;
            PasswordAgainField.Visibility = Visibility.Collapsed;

            BtnAnmelden.Visibility          = Visibility.Visible;
            BtnRegistrieren.Visibility      = Visibility.Collapsed;
            BtnDelete.Visibility            = Visibility.Collapsed;
            BtnSaveChanges.Visibility       = Visibility.Collapsed;

        }

        // Methode zum Anzeigen des Registrierungsfensters
        private void ShowRegisterField()
        {
            ClearInputFields();
            ResultTextBlock.Content = "Gebe einen Benutzernamen und ein Passwort ein.";
            LoginUsernameInput.IsReadOnly = false;

            BunutzernameLabel.Content = "Benutzername:";
            PasswortAgainLabel.Content = "Passwort wiederholen";

            UserNameField.Visibility = Visibility.Visible;

            PasswortLabel.Content = "Passwort:";
            PasswordField.Visibility = Visibility.Visible;


            ComboBoxField.Visibility = Visibility.Collapsed;
            PasswordAgainField.Visibility = Visibility.Visible;
            LoginPasswordInput.Visibility = Visibility.Visible;
            LoginPasswordInputAgain.Visibility = Visibility.Visible;
            LoginPasswordInputTB.Visibility = Visibility.Collapsed;
            LoginPasswordInputAgainTB.Visibility = Visibility.Collapsed;


            BtnAnmelden.Visibility = Visibility.Collapsed;
            BtnRegistrieren.Visibility = Visibility.Visible;
            BtnSaveChanges.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
        }

        // Methode zum Anzeigen des Benutzerverwaltungsfeldes
        private void ShowUserField()
        {
            ClearInputFields();
            ResultTextBlock.Content = "Wähle einen Benutzer aus der Liste aus!";
            LoginUsernameInput.IsReadOnly = false;

            BunutzernameLabel.Content = "Benutzername (neu):";
            PasswortAgainLabel.Content = "Passwort (neu)";
            UserNameField.Visibility = Visibility.Visible;

            PasswortLabel.Content = "Passwort (aktuell):";
            PasswordField.Visibility = Visibility.Visible;
            PasswordAgainField.Visibility = Visibility.Visible;

            ComboBoxField.Visibility = Visibility.Visible;
            LoginPasswordInput.Visibility = Visibility.Visible;
            LoginPasswordInputAgain.Visibility = Visibility.Visible;
            LoginPasswordInputTB.Visibility = Visibility.Collapsed;
            LoginPasswordInputAgainTB.Visibility = Visibility.Collapsed;
            BtnAnmelden.Visibility = Visibility.Collapsed;
            BtnRegistrieren.Visibility = Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Collapsed;
            BtnSaveChanges.Visibility = Visibility.Visible;
        }

        private void DeleteUserField()
        {
            ClearInputFields();
            ResultTextBlock.Content = "Wähle einen Benutzer aus der Liste aus!";

            BunutzernameLabel.Content = "Benutzername:";
            UserNameField.Visibility = Visibility.Collapsed;

            PasswortLabel.Content = "Passwort";
            PasswordField.Visibility = Visibility.Visible;


            ComboBoxField.Visibility = Visibility.Visible;
            PasswordAgainField.Visibility = Visibility.Visible;
            PasswortAgainLabel.Content = "Passwort wiederholen:";

            LoginPasswordInput.Visibility  = Visibility.Visible;
            LoginPasswordInputAgain.Visibility = Visibility.Visible;
            LoginPasswordInputTB.Visibility = Visibility.Collapsed;
            LoginPasswordInputAgainTB.Visibility = Visibility.Collapsed;
            BtnAnmelden.Visibility = Visibility.Collapsed;
            BtnRegistrieren.Visibility = Visibility.Collapsed;
            BtnSaveChanges.Visibility= Visibility.Collapsed;
            BtnDelete.Visibility = Visibility.Visible;
        }
        #endregion

        #region Hilfsmethoden
        // Methode zum Befüllen der ComboBox mit Benutzernamen
        private void UsersToComboBox()
        {
            // Benutzernamen in die ComboBox einfügen (ItemsSource auf die Liste der Benutzernamen setzen)
            UserComboBox.ItemsSource = users.Select(u => u.Username).ToList();
        }

        // Ereignis, das ausgelöst wird, wenn die Auswahl in der ComboBox geändert wird
        private void UserComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ResultTextBlock.Content = string.Empty;
            if (UserComboBox.SelectedItem != null)
            {
                string selctedUser = UserComboBox.SelectedItem.ToString();
                SeltectedUserLabel.Content = $"Benutzername: {selctedUser} ";

            }
            else
            {
                ClearInputFields();
            }
        }

        private void ClearInputFields()
        {
            UserComboBox.SelectedItem = null;
            UserOptions.SelectedItem = null;
            ResultTextBlock.Content = string.Empty;
            SeltectedUserLabel.Content= string.Empty;

            LoginUsernameInput.Clear();
            LoginPasswordInput.Clear();
            LoginPasswordInputTB.Clear();
            LoginPasswordInputAgain.Clear();
            LoginPasswordInputAgainTB.Clear();
        }

        private void Label_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ClearInputFields();
            ShowLoginField();
        }

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {

            string encryptedPassword = LoginPasswordInput.Password;
            string decryptedPassword = LoginPasswordInputTB.Text;
            if (LoginPasswordInput.Visibility == Visibility.Visible)
            {
                LoginPasswordInputTB.Text = encryptedPassword;
                LoginPasswordInput.Visibility = Visibility.Collapsed;
                LoginPasswordInputTB.Visibility = Visibility.Visible;
            }
            else
            {
                LoginPasswordInput.Password = decryptedPassword;
                LoginPasswordInputTB.Visibility = Visibility.Collapsed;
                LoginPasswordInput.Visibility = Visibility.Visible;
            }

        }

        private void BtnShowPasswordAgain_Click(object sender, RoutedEventArgs e)
        {
            string encryptedPassword2 = LoginPasswordInputAgain.Password;
            string decryptedPassword2 = LoginPasswordInputAgainTB.Text;
            if (LoginPasswordInputAgain.Visibility == Visibility.Visible)
            {
                LoginPasswordInputAgainTB.Text = encryptedPassword2;
                LoginPasswordInputAgain.Visibility = Visibility.Collapsed;
                LoginPasswordInputAgainTB.Visibility = Visibility.Visible;
            }
            else
            {
                LoginPasswordInputAgain.Password = decryptedPassword2;
                LoginPasswordInputAgain.Visibility = Visibility.Visible;
                LoginPasswordInputAgainTB.Visibility = Visibility.Collapsed;
            }
        }

        #endregion
    }
}
