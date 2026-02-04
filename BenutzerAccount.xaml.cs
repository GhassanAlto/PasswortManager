using encryptionLibrary;
using Newtonsoft.Json;
using System.IO;
using System.Windows;
using System.Windows.Controls;


namespace PasswortManager
{
    public partial class BenutzerAccount : Window
    {
        private const string AllUserAccountsFilePath = "AllUserAccountsFilePath.json"; // Dateipfad für alle Benutzer
        private Dictionary<string, List<UserDaten>> allUserDaten; // Dictionary für alle Benutzer und deren LoginDaten
        private string currentUsername; // Aktueller Benutzername
        private List<UserDaten> currentUserPasswords; // Liste der Passworteinträge des aktuellen Benutzers
        private UserDaten selectedEntry; // Ausgewählter Eintrag für die Bearbeitung


        // Konstruktor, der beim Erstellen des Fensters aufgerufen wird
        public BenutzerAccount(string username)
        {
            InitializeComponent();
            currentUsername = username; // Setze den aktuellen Benutzernamen
            WelcomeTextBlock.Content = $"Hallo {currentUsername}!"; // Begrüßungstext anzeigen
            LoadAllUserDaten(); // Alle Benutzerdaten laden
            currentUserPasswords = GetUserPasswords(currentUsername); // Passwörter des aktuellen Benutzers laden
            UpdatePasswordDataGrid(); // DataGrid aktualisieren
            this.Closing += BenutzerAccount_Closing;
        }
        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            PopupWindow popup = new PopupWindow(selectedEntry, currentUsername);
            popup.ShowDialog(); // Öffnet das Fenster als modales Popup
        }
        // Methode zum Laden aller BenutzerDaten aus der zentralen JSON-Datei
        private void LoadAllUserDaten()
        {
            if (File.Exists(AllUserAccountsFilePath)) // Überprüfen, ob die Datei existiert
            {
                var json = File.ReadAllText(AllUserAccountsFilePath); // JSON-Inhalt lesen
                allUserDaten = JsonConvert.DeserializeObject<Dictionary<string, List<UserDaten>>>(json) ?? new Dictionary<string, List<UserDaten>>(); // Deserialisieren
            }
            else
            {
                allUserDaten = new Dictionary<string, List<UserDaten>>(); // Leeres Dictionary erstellen, wenn die Datei nicht existiert
            }
        }

        // Methode, um die Passwörter für einen spezifischen Benutzer zu erhalten
        private List<UserDaten> GetUserPasswords(string username)
        {
            if (allUserDaten.ContainsKey(username))
            {
                return allUserDaten[username]; // Wenn vorhanden, Passwörter für den Benutzer zurückgeben
            }
            else
            {
                return new List<UserDaten>(); // Leere Liste zurückgeben, wenn keine Daten für den Benutzer existieren
            }
        }

        // Ereignis, das ausgelöst wird, wenn der Benutzer auf "Speichern" klickt
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            PasswordDataGrid.SelectedItem = null;
            string website = WebsiteInput.Text;
            string username = UsernameInput.Text;
            string password = PasswordInput.Password;

            // Überprüfen, ob alle Felder ausgefüllt sind
            if (string.IsNullOrWhiteSpace(website) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageTextBlock.Text = "Bitte alle Felder ausfüllen."; // Fehlermeldung anzeigen
                return;
            }

            // Passwort verschlüsseln und Schlüssel und IV generieren
            string base64Key, base64IV;
            string encryptPasswordWithAES           = PasswortVerschluesseln.EncryptPasswordWithAES(password, out base64Key, out base64IV);
            string encryptPasswordWithAESAndSalt    = PasswortVerschluesseln.EncryptPasswordWithAESAndSalt(password, out base64Key, out base64IV, out string salt);
            string hashedPassword                   = PasswortVerschluesseln.HashPasswordWithSalt(password,  out salt);

            // Neues Objekt des Typs UserDaten erstellen
            var newEntry = new UserDaten
            {
                Website = website,
                Username = username,
                Salt = salt,
                EncryptPasswordWithAES = encryptPasswordWithAES,
                EncryptPasswordWithAESAndSalt = encryptPasswordWithAESAndSalt,
                Base64Key = base64Key,
                Base64IV = base64IV,
                HashedPasswordWithSalt = hashedPassword,
            };

            currentUserPasswords.Add(newEntry); // Neues Passwort zur Liste des aktuellen Benutzers hinzufügen
            allUserDaten[currentUsername] = currentUserPasswords; // Passwörter des Benutzers in der Gesamtliste aktualisieren
            SaveAllUserPasswords(); // Alle Passwörter speichern
            UpdatePasswordDataGrid(); // DataGrid aktualisieren
            ClearInputFields(); // Eingabefelder zurücksetzen
            MessageTextBlock.Text = "LoginDaten erfolgreich gespeichert."; // Fehlermeldung anzeigen

        }

        // Methode zum Speichern aller Benutzerpasswörter in die zentrale JSON-Datei
        private void SaveAllUserPasswords()
        {
            var json = JsonConvert.SerializeObject(allUserDaten, Formatting.Indented); // In JSON umwandeln
            File.WriteAllText(AllUserAccountsFilePath, json); // In die Datei schreiben
        }

        // Methode zur Aktualisierung des DataGrids mit den Passwörtern des aktuellen Benutzers
        private void UpdatePasswordDataGrid()
        {
            PasswordDataGrid.ItemsSource = null;
            PasswordDataGrid.ItemsSource = currentUserPasswords; // Daten des aktuellen Benutzers in das DataGrid laden
        }

        // Ereignis, das ausgelöst wird, wenn der Benutzer die Auswahl im DataGrid ändert
        private void PasswordDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MessageTextBlock.Text = string.Empty; // Text zurücksetzen
            ClearInputFields();

            if (PasswordDataGrid.SelectedItem is UserDaten entry) // Wenn der ausgewählte Eintrag ein UserDaten-Objekt ist
            {
                selectedEntry = entry; // Setze selectedEntry auf den ausgewählten Eintrag
                MessageTextBlock.Text = string.Empty; // Rückmeldung an den Benutzer
            }
            HideAllPassword();
        }

        private void HideAllPassword()
        {
            foreach (UserDaten item in PasswordDataGrid.Items)
            {
                item.DecryptedPassword = null;
            }
        }

        // Ereignis, das ausgelöst wird, wenn der Benutzer auf die Schaltfläche "Löschen" klickt
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordDataGrid.SelectedItem is UserDaten selectedEntry) // Überprüfen, ob ein Eintrag ausgewählt ist
            {
                // Bestätigungs-MessageBox anzeigen
                MessageBoxResult result = MessageBox.Show("Bist du sicher, dass du diesen Eintrag löschen möchtest?",
                                                          "Löschen bestätigen",
                                                          MessageBoxButton.YesNo,
                                                          MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes) // Wenn der Benutzer "Ja" auswählt
                {
                    currentUserPasswords.Remove(selectedEntry); // Eintrag aus der Liste entfernen
                    allUserDaten[currentUsername] = currentUserPasswords; // Benutzerpasswörter in der Gesamtliste aktualisieren
                    SaveAllUserPasswords(); // Änderungen speichern
                    UpdatePasswordDataGrid(); // DataGrid aktualisieren
                    MessageTextBlock.Text = "Daten erfolgreich gelöscht!";
                }
                else
                {
                    PasswordDataGrid.SelectedItem = null;
                    MessageTextBlock.Text = "Löschvorgang abgebrochen.";
                }
            }
            else
            {
                MessageTextBlock.Text = "Wähle den Eintrag aus, den du löschen willst."; // Rückmeldung anzeigen
            }
        }

        // Ereignis, das ausgelöst wird, wenn der Benutzer auf die Schaltfläche "Passwort anzeigen" klickt
        private void ShowPasswordDataGrid(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            if (selectedEntry != null)
            {
                if (selectedEntry.DecryptedPassword == null)
                {
                    var (plaintextPassword, salt) = PasswortVerschluesseln.DecryptPasswordWithAESAndSalt(selectedEntry.EncryptPasswordWithAESAndSalt, selectedEntry.Base64Key, selectedEntry.Base64IV);
                    selectedEntry.DecryptedPassword = plaintextPassword;
                }
                else selectedEntry.DecryptedPassword = null;
            }
        }

        // Methode zum Zurücksetzen der Eingabefelder
        private void ClearInputFields()
        {
            WebsiteInput.Clear();
            UsernameInput.Clear();
            PasswordInput.Clear();
            PasswordInputTB.Clear();
            PasswordInput.Visibility = Visibility.Visible;
            PasswordInputTB.Visibility = Visibility.Hidden;
        }

        private void Abmelden_Click(object sender, RoutedEventArgs e)
        {
            HideAllPassword();
            SaveAllUserPasswords();
            var mainWindow = new MainWindow();
            mainWindow.Show(); // Hauptfenster anzeigen
            this.Close(); // Aktuelles Fenster schließen
        }

        public void SaveChanges(UserDaten selectedItem, string newWebsite, string newUsername, string newPassword)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("Erorr");
                return; 
            }
            if (!string.IsNullOrEmpty(newWebsite) || !string.IsNullOrEmpty(newUsername) || !string.IsNullOrEmpty(newPassword) )
            {
                MessageBoxResult result = MessageBox.Show("Bist du sicher, dass du die Änderung speichern möchtest?",
                                                        "Speichern bestätigen",
                                                        MessageBoxButton.YesNo,
                                                        MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    // Eingaben aus den Textfeldern holen
                    string website, username, password;

                    // Validieren, ob die Website ausgefüllt ist
                    website = string.IsNullOrWhiteSpace(newWebsite) ? selectedItem.Website : newWebsite;

                    // Validieren, ob der Benutzername ausgefüllt ist
                    username = string.IsNullOrWhiteSpace(newUsername) ? selectedItem.Username : newUsername;

                    password = string.IsNullOrWhiteSpace(newPassword) ? selectedItem.Username : newUsername;


                    password = string.IsNullOrWhiteSpace(newPassword) ? selectedItem.Username : newPassword;


                    // Prüfen, ob das Passwort geändert wurde
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        // Neues verschlüsseltes Passwort generieren
                        string encryptPasswordWithAESAndSalt = PasswortVerschluesseln.EncryptPasswordWithAESAndSalt(
                            newPassword, out string base64Key, out string base64IV, out string salt);

                        // Passwort aktualisieren
                        selectedItem.Salt = salt;
                        selectedItem.EncryptPasswordWithAESAndSalt = encryptPasswordWithAESAndSalt;
                        selectedItem.Base64Key = base64Key;
                        selectedItem.Base64IV = base64IV;
                    }

                    // UserDaten aktualisieren
                    selectedItem.Website = website;
                    selectedItem.Username = username;
                    selectedItem.DecryptedPassword = null;

                    // Benutzerpasswörter aktualisieren und speichern
                    allUserDaten[currentUsername] = currentUserPasswords;
                    SaveAllUserPasswords();         // Änderungen in die JSON-Datei speichern
                    UpdatePasswordDataGrid();       // DataGrid aktualisieren

                    // Rückmeldung an den Benutzer
                    MessageTextBlock.Text = "LoginDaten erfolgreich aktualisiert!";
                }

                else
                {
                    MessageTextBlock.Text = "Speichervorgang abgebrochen.";
                }
            }
        }

        private void WelcomeTextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordDataGrid.SelectedItem = null;
            ClearInputFields();
            MessageTextBlock.Text = "Neue LoginDaten erfassen";

        }

        private void TextChanged(object sender, TextChangedEventArgs e)
        {
            HideAllPassword();
            PasswordDataGrid.SelectedItem = null;
            MessageTextBlock.Text = "Neue LoginDaten erfassen";
        }

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {

            string encryptedPassword = PasswordInput.Password;
            string decryptedPassword = PasswordInputTB.Text;
            if (PasswordInput.Visibility == Visibility.Visible)
            {
                PasswordInputTB.Text = encryptedPassword;
                PasswordInput.Visibility = Visibility.Collapsed;
                PasswordInputTB.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordInput.Password = decryptedPassword;
                PasswordInputTB.Visibility = Visibility.Collapsed;
                PasswordInput.Visibility = Visibility.Visible;
            }

        }

        private void BenutzerAccount_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            HideAllPassword();
            SaveAllUserPasswords();
        }

        private void BtnPasswordInfo(object sender, RoutedEventArgs e)
        {
            var passwortInfo = new PasswordInfo(selectedEntry);
            passwortInfo.ShowDialog();
        }
    }

}

