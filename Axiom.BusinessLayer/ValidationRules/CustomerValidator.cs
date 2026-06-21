using FluentValidation;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.ValidationRules
{
    public class CustomerValidator:AbstractValidator<Customer>
    {
        public CustomerValidator()
        {
            // Name
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad alaný boþ býrakýlamaz.")
                .MinimumLength(2).WithMessage("Ad en az 2 karakter olmalýdýr.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

            // Surname
            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage("Soyad alaný boþ býrakýlamaz.")
                .MinimumLength(2).WithMessage("Soyad en az 2 karakter olmalýdýr.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            // Email
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email alaný boþ býrakýlamaz.")
                .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.")
                .MaximumLength(100).WithMessage("Email en fazla 100 karakter olabilir.");

            // Phone
            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarasý boþ býrakýlamaz.")
                .Matches(@"^(\+90|0)?5\d{9}$")
                .WithMessage("Geçerli bir telefon numarasý giriniz.");

            // Identity Number (TCKN)
            RuleFor(x => x.IdentityNumber)
                .NotEmpty().WithMessage("Kimlik numarasý boþ býrakýlamaz.")
                .Length(11).WithMessage("Kimlik numarasý 11 haneli olmalýdýr.")
                .Matches(@"^\d{11}$")
                .WithMessage("Kimlik numarasý sadece rakamlardan oluþmalýdýr.");

            // Driving License Number
            RuleFor(x => x.DrivingLicenseNumber)
                .NotEmpty().WithMessage("Ehliyet numarasý boþ býrakýlamaz.")
                .MinimumLength(5).WithMessage("Ehliyet numarasý en az 5 karakter olmalýdýr.")
                .MaximumLength(20).WithMessage("Ehliyet numarasý en fazla 20 karakter olabilir.");

            // Driving License Date
            RuleFor(x => x.DrivingLicenseDate)
                .NotEmpty().WithMessage("Ehliyet tarihi boþ býrakýlamaz.")
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("Ehliyet tarihi gelecekte olamaz.");
        }
    }
}
