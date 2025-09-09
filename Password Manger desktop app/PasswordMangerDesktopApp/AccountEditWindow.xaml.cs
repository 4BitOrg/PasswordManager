using PasswordMangerDesktopApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using PasswordMangerDesktopApp.Services;

namespace PasswordMangerDesktopApp
{
    /// <summary>
    /// Interaction logic for AccountEditWindow.xaml
    /// </summary>
    public partial class AccountEditWindow : Window
    {
        public AccountModel Account { get; private set; }
        private byte[] _key;
        private byte[] _iv;

        public AccountEditWindow(AccountModel account = null, byte[] key = null, byte[] iv = null)
        {
            InitializeComponent();
            _key = key;
            _iv = iv;
            if (account != null)
            {
                Account = account;
                ServiceBox.Text = account.Service;
                UsernameBox.Text = account.Username;
                NotesBox.Text = account.Notes;
                if (_key != null && _iv != null)
                    PasswordBox.Password = CryptoService.Decrypt(account.Password, _key, _iv);
            }
            else
            {
                Account = new AccountModel();
            }
        }

        public byte[] EncryptedPassword(byte[] key, byte[] iv)
        {
            return CryptoService.Encrypt(PasswordBox.Password, key, iv);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Account.Service = ServiceBox.Text;
            Account.Username = UsernameBox.Text;
            Account.Notes = NotesBox.Text;
            this.DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
