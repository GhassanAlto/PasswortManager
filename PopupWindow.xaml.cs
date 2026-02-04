using System.Windows;

namespace PasswortManager
{
    /// <summary>
    /// Interaktionslogik für PopupWindow.xaml
    /// </summary>
    public partial class PopupWindow : Window
    {
        string currentUser;
        UserDaten currentItem;
        public PopupWindow(UserDaten selectedItem, string username)
        {
            InitializeComponent();
            currentItem = selectedItem;
            currentUser = username;
            EditWindow.Title = currentItem.Website;
        }

        private void SaveChenges(object sender, RoutedEventArgs e)
        {
            var benutzer = new BenutzerAccount(currentUser );
            string newWebsite = WebsiteInputNew.Text;
            string newUsername = UsernameInputNew.Text;
            string newPassword = PasswordInputNew.Password;
            benutzer.SaveChanges(currentItem, newWebsite, newUsername, newPassword);
            this.Close();
        }

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            string encryptedPassword = PasswordInputNew.Password;
            string decryptedPassword = PasswordInputNewTB.Text;
            if (PasswordInputNew.Visibility == Visibility.Visible)
            {
                PasswordInputNewTB.Text = encryptedPassword;
                PasswordInputNew.Visibility = Visibility.Collapsed;
                PasswordInputNewTB.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordInputNew.Password = decryptedPassword;
                PasswordInputNewTB.Visibility = Visibility.Collapsed;
                PasswordInputNew.Visibility = Visibility.Visible;
            }

        }

    }
}
