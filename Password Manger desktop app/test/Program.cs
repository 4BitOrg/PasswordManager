using PasswordMangerDesktopApp.Services;
namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string password = "kinder";

            var (hash, salt) = CryptoService.HashPassword(password);

            Console.WriteLine("PasswordHash: 0x" + BitConverter.ToString(hash).Replace("-", ""));
            Console.WriteLine("PasswordSalt: 0x" + BitConverter.ToString(salt).Replace("-", ""));
        }
    }
}
