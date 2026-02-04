namespace PasswortManager
{
    public class User
    {
        // Benutzerklasse mit Eigenschaften für Benutzername und Passwort
        public string? Username { get; set; }

        public string? Salt { get; set; }

        public string? EncryptedPassword { get; set; }

        public string? Base64Key { get; set; }


        public string? Base64IV { get; set; }


    }
}
