//using Microsoft.AspNetCore.Identity;

//namespace BookingApp.Services
//{
//    public class IdentityErrorDescriber : Microsoft.AspNetCore.Identity.IdentityErrorDescriber
//    {
//        public override IdentityError PasswordTooShort(int length)
//         => new IdentityError
//         {
//             Code = nameof(PasswordTooShort),
//             Description = $"Пароль має містити щонайменше {length} символів."
//         };

//        public override IdentityError PasswordRequiresDigit()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresDigit),
//                Description = "Пароль має містити хоча б одну цифру."
//            };

//        public override IdentityError PasswordRequiresNonAlphanumeric()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresNonAlphanumeric),
//                Description = "Пароль має містити хоча б один спеціальний символ."
//            };

//        public override IdentityError PasswordRequiresUpper()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresUpper),
//                Description = "Пароль має містити хоча б одну велику літеру."
//            };

//        public override IdentityError PasswordRequiresLower()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresLower),
//                Description = "Пароль має містити хоча б одну малу літеру."
//            };

//    }
//}
