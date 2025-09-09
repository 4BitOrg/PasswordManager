using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using PasswordMangerDesktopApp.Models;
namespace PasswordMangerDesktopApp
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://localhost:7194/api/"); 
        }

        // Auth
        public async Task<string> LoginAsync(string password)
        {
            var response = await _client.PostAsJsonAsync("auth/login", password);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // CRUD Accounts
        public async Task<List<AccountModel>> GetAccountsAsync()
        {
            return await _client.GetFromJsonAsync<List<AccountModel>>("accounts");
        }

        public async Task<AccountModel> AddAccountAsync(AccountModel account)
        {
            var response = await _client.PostAsJsonAsync("accounts", account);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AccountModel>();
        }

        public async Task<AccountModel> UpdateAccountAsync(int id, AccountModel account)
        {
            var response = await _client.PutAsJsonAsync($"accounts/{id}", account);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AccountModel>();
        }

        public async Task DeleteAccountAsync(int id)
        {
            var response = await _client.DeleteAsync($"accounts/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
