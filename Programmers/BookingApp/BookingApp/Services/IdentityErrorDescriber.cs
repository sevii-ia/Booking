//using Microsoft.AspNetCore.Identity;

//namespace BookingApp.Services
//{
//    public class IdentityErrorDescriber : Microsoft.AspNetCore.Identity.IdentityErrorDescriber
//    {
//        public override IdentityError PasswordTooShort(int length)
//         => new IdentityError
//         {
//             Code = nameof(PasswordTooShort),
            //             Description = $"The password must contain at least {length} characters."
//         };

//        public override IdentityError PasswordRequiresDigit()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresDigit),
            //                Description = "The password must contain at least one digit."
//            };

//        public override IdentityError PasswordRequiresNonAlphanumeric()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresNonAlphanumeric),
            //                Description = "The password must contain at least one special character."
//            };

//        public override IdentityError PasswordRequiresUpper()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresUpper),
            //                Description = "The password must contain at least one uppercase letter."
//            };

//        public override IdentityError PasswordRequiresLower()
//            => new IdentityError
//            {
//                Code = nameof(PasswordRequiresLower),
            //                Description = "The password must contain at least one lowercase letter."
//            };

//    }
//}
