using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordMangerDesktopApp.Models
{
    public class AccountModel
    {
        public int Id { get; set; }
        public string Service { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public byte[] Password { get; set; } = Array.Empty<byte>();
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
