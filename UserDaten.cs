using System.ComponentModel;
using System.Windows;

namespace PasswortManager
{
    // Klasse zur Speicherung von Benutzerpasswortdaten
    public class UserDaten : INotifyPropertyChanged
    {
        // Die Website, für die das Passwort gespeichert ist
        private string? website;
        public string? Website
        {
            get => website;
            set
            {
                website = value;
                OnPropertyChanged(nameof(Website));
            }
        }

        // Der Benutzername
        private string? username;
        public string? Username
        {
            get => username;
            set
            {
                username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        // Das Salz, das zur Erzeugung des gehashten Passworts verwendet wurde
        private string? salt;
        public string? Salt
        {
            get => salt;
            set
            {
                salt = value;
                OnPropertyChanged(nameof(Salt));
            }
        }

        // Das verschlüsselte Passwort
        private string? encryptPasswordWithAES;
        public string? EncryptPasswordWithAES
        {
            get => encryptPasswordWithAES;
            set
            {
                encryptPasswordWithAES = value;
                OnPropertyChanged(nameof(EncryptPasswordWithAES));
            }
        }

        // Das verschlüsselte Passwort mit Salz
        private string? encryptPasswordWithAESAndSalt;
        public string? EncryptPasswordWithAESAndSalt
        {
            get => encryptPasswordWithAESAndSalt;
            set
            {
                encryptPasswordWithAESAndSalt = value;
                OnPropertyChanged(nameof(EncryptPasswordWithAESAndSalt));
            }
        }

        // Der Schlüssel, der für die Verschlüsselung des Passworts verwendet wird
        private string? base64Key;
        public string? Base64Key
        {
            get => base64Key;
            set
            {
                base64Key = value;
                OnPropertyChanged(nameof(Base64Key));
            }
        }

        // Der Initialisierungsvektor, der bei der Verschlüsselung verwendet wird
        private string? base64IV;
        public string? Base64IV
        {
            get => base64IV;
            set
            {
                base64IV = value;
                OnPropertyChanged(nameof(Base64IV));
            }
        }

        // Entschlüsseltes Passwort 
        private string? decryptedPassword;
        public string? DecryptedPassword
        {
            get => decryptedPassword;
            set
            {
                decryptedPassword = value;
                OnPropertyChanged(nameof(DecryptedPassword));
            }
        }

        private string? hashedPasswordWithSalt;
        public string? HashedPasswordWithSalt
        {
            get => hashedPasswordWithSalt;
            set
            {
                hashedPasswordWithSalt = value;
                OnPropertyChanged(nameof(HashedPasswordWithSalt));
            }
        }


        // Benachrichtigt die UI über Änderungen
        public event PropertyChangedEventHandler? PropertyChanged;

        // Hilfsmethode, um das PropertyChanged-Event auszulösen
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
