using FluentValidation;
using ProjectTracker.Business.DTOs;

namespace ProjectTracker.Business.Validators
{
    /// <summary>
    /// Validator for ProjectDto
    /// </summary>
    public class ProjectValidator : AbstractValidator<ProjectDto>
    {
        public ProjectValidator()
        {
            RuleFor(x => x.ProjectName)
                .NotEmpty().WithMessage("Proje adı zorunludur")
                .MaximumLength(200).WithMessage("Proje adı en fazla 200 karakter olabilir");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Başlangıç tarihi zorunludur");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate)
                .When(x => x.EndDate.HasValue)
                .WithMessage("Bitiş tarihi başlangıç tarihinden sonra olmalıdır");

            RuleFor(x => x.Budget)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Budget.HasValue)
                .WithMessage("Bütçe negatif olamaz");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Proje durumu zorunludur")
                .IsInEnum().WithMessage("Geçersiz proje durumu");

            RuleFor(x => x.CompletionPercentage)
                .InclusiveBetween(0, 100)
                .WithMessage("Tamamlanma yüzdesi 0 ile 100 arasında olmalıdır");
        }
    }
}