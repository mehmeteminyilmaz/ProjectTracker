using FluentValidation;
using ProjectTracker.Business.DTOs;

namespace ProjectTracker.Business.Validators
{
    public class RegisterValidator : AbstractValidator<RegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Kullanıcı adı zorunludur")
                .Length(3, 50).WithMessage("Kullanıcı adı 3 ile 50 karakter arasında olmalıdır")
                .Matches(@"^[a-zA-Z0-9_]+$")
                    .WithMessage("Kullanıcı adı yalnızca harf, rakam ve alt çizgi içerebilir");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad soyad zorunludur")
                .Length(2, 100).WithMessage("Ad soyad 2 ile 100 karakter arasında olmalıdır");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi zorunludur")
                .EmailAddress().WithMessage("Geçersiz e-posta adresi formatı");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre zorunludur")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Lütfen şifrenizi doğrulayın")
                .Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor");

            // RoleId validation: 2=ProjectManager, 3=Developer, 4=Pending
            // Note: RoleId is now set automatically by UserService based on invitation token
            // 4 (Pending) is the default for users without invitation
            RuleFor(x => x.RoleId)
                .InclusiveBetween(2, 4).WithMessage("Geçersiz rol seçimi");
        }
    }
}
