using Microsoft.AspNetCore.Identity;

namespace garmentsiq.IdentityServices
{
    public class IdentityPasswordService
    {
        private readonly PasswordHasher<object> _hasher;

        public IdentityPasswordService()
        {
            _hasher = new PasswordHasher<object>();
        }

        // Hash a plain-text password
        public string HashPassword(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        // Verify a plain-text password against a hashed password
        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var result = _hasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
