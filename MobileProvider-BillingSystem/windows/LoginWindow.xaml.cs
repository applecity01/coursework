using System.Windows;

namespace MobileProvider_BillingSystem.windows
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }
        public bool IsSurnameCaps = true;
        private void txtSurname_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string Surname = txtSurname.Text;
            bool IsCaps = char.IsUpper(Surname[0]);
           IsSurnameCaps = IsCaps;
            
            
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string Surnamee = txtSurname.Text;
            string Name = txtName.Text;
            string Pass = txtPassport.Text;
            string Login =txtRegLogin.Text;
            string Password = txtRegPassword.Password;

            if (string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password))
            {

                ErrorMessage.Text = "* Поля Логин и Пароль не должны быть пустыми";
                ErrorMessage.FontSize= 10;
                ErrorMessage.Foreground = System.Windows.Media.Brushes.Red;
            }
            if (!IsSurnameCaps)
            {
             
                SurnameError.Text = "Фамилия не может начинаться с маленькой буквы";
                SurnameError.FontSize = 9;
                SurnameError.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

    }
}