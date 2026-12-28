using Microsoft.AspNetCore.Identity;

namespace MyjniaReczna.Services
{
    public class PolishIdentityErrors : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new IdentityError { Code = "DuplicateUserName", Description = "Konto z tym adresem e-mail już istnieje" };
        }

        public override IdentityError InvalidUserName(string? userName)
        {
            return new IdentityError { Code = "InvalidUserName", Description = "Adres e-mail zawiera niedozwolone znaki" };
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError { Code = "PasswordRequiresDigit", Description = "Hasło musi zawierać cyfrę" };
        }

        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError { Code = "PasswordRequiresLower", Description = "Hasło musi zawierać małą literę" };
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError { Code = "PasswordRequiresUpper", Description = "Hasło musi zawierać wielką literę" };
        }
    }
}
