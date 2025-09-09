namespace PasswordMangerApi.Models
{
    public class MasterUser
    {
        public int Id { get; set; }
        public byte[] MasterPasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] Salt { get; set; } = Array.Empty<byte>();

    }
}
