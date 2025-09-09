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

namespace PasswordMangerDesktopApp
{
    /// <summary>
    /// Interaction logic for DashboardWindow.xaml
    /// </summary>
    public partial class DashboardWindow : Window
    {
        private readonly ApiService _apiService;
        private List<AccountModel> _accounts;

        // Encryption Key & IV used for decrypting password (same as server)
        private readonly byte[] _key = Encoding.UTF8.GetBytes("1234567890123456"); 
        private readonly byte[] _iv = Encoding.UTF8.GetBytes("6543210987654321");  

        public DashboardWindow(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
            LoadAccounts();
        }

        private async void LoadAccounts()
        {
            _accounts = await _apiService.GetAccountsAsync();
            AccountsDataGrid.ItemsSource = _accounts;
        }

        // Add
        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var win = new AccountEditWindow();
            if (win.ShowDialog() == true)
            {
                var newAccount = win.Account;
                newAccount.Password = win.EncryptedPassword(_key, _iv);
                await _apiService.AddAccountAsync(newAccount);
                LoadAccounts();
            }
        }

        // Edit
        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (AccountsDataGrid.SelectedItem is AccountModel selected)
            {
                var win = new AccountEditWindow(selected, _key, _iv);
                if (win.ShowDialog() == true)
                {
                    var updated = win.Account;
                    updated.Password = win.EncryptedPassword(_key, _iv);
                    await _apiService.UpdateAccountAsync(selected.Id, updated);
                    LoadAccounts();
                }
            }
        }

        // Delete
        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (AccountsDataGrid.SelectedItem is AccountModel selected)
            {
                if (System.Windows.MessageBox.Show("Are you sure?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    await _apiService.DeleteAccountAsync(selected.Id);
                    LoadAccounts();
                }
            }
        }

        // Copy Password
        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            if (AccountsDataGrid.SelectedItem is AccountModel selected)
            {
                string password = PasswordMangerDesktopApp.Services.CryptoService.Decrypt(selected.Password, _key, _iv);
                Clipboard.SetText(password);
                System.Windows.MessageBox.Show("Password copied to clipboard!");
            }
        }
    }
}

