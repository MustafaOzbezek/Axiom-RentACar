using FluentValidation;
using Axiom.EntityLayer.Entities;

namespace Axiom.BusinessLayer.ValidationRules
{
    public class BrandValidator : AbstractValidator<Brand>
    {

        public BrandValidator()
        {
            // Marka adý boþ olamaz
            RuleFor(x => x.BrandName)
                .NotEmpty().WithMessage("Marka adý boþ geçilemez");

            // Minimum karakter
            RuleFor(x => x.BrandName)
                .MinimumLength(2).WithMessage("Marka adý en az 2 karakter olmalýdýr");

            // Maximum karakter
            RuleFor(x => x.BrandName)
                .MaximumLength(30).WithMessage("Marka adý en fazla 30 karakter olabilir");

            // Sadece harf içermesi
            RuleFor(x => x.BrandName)
                .Matches(@"^[a-zA-ZðüþýöçÐÜÞÝÖÇ\s]+$")
                .WithMessage("Marka adý sadece harf içermelidir");

            // Ýlk harf büyük olmalý
            RuleFor(x => x.BrandName)
                .Must(StartWithUpperLetter)
                .WithMessage("Marka adý büyük harfle baþlamalýdýr");

            // Image Url boþ olamaz
            RuleFor(x => x.ImageUrl)
                .NotNull().WithMessage("Marka görseli null olamaz");

            // Url format kontrolü
            RuleFor(x => x.ImageUrl)
                .Must(BeAValidUrl)
                .WithMessage("Geçerli bir görsel URL giriniz");
        }

        private bool StartWithUpperLetter(string brandName)
        {
            if (string.IsNullOrEmpty(brandName))
                return false;

            return char.IsUpper(brandName[0]);
        }

        private bool BeAValidUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }

    }
}