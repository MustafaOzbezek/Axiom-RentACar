using FluentValidation;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.ValidationRules
{
    public class CarValidator:AbstractValidator<Car>
    {
        public CarValidator()
        {
            // Plate Number
            RuleFor(x => x.PlateNumber)
                .NotEmpty().WithMessage("Plaka boþ geçilemez")
                .MaximumLength(10).WithMessage("Plaka en fazla 10 karakter olabilir");

            // VIN (Þasi No)
            RuleFor(x => x.VIN)
                .NotEmpty().WithMessage("Þasi numarasý boþ geçilemez")
                .Length(17).WithMessage("Þasi numarasý 17 karakter olmalýdýr");

            // Foreign Keys
            RuleFor(x => x.BrandId)
                .GreaterThan(0).WithMessage("Marka seçimi yapýlmalýdýr");

            RuleFor(x => x.CarModelId)
                .GreaterThan(0).WithMessage("Model seçimi yapýlmalýdýr");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Kategori seçimi yapýlmalýdýr");

            RuleFor(x => x.BranchId)
                .GreaterThan(0).WithMessage("Þube seçimi yapýlmalýdýr");

            // Year
            RuleFor(x => x.Year)
                .InclusiveBetween(1990, DateTime.Now.Year)
                .WithMessage("Araç yýlý geçerli bir deðer olmalýdýr");

            // Kilometer
            RuleFor(x => x.Kilometer)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Kilometre negatif olamaz");

            // Daily Price
            RuleFor(x => x.DailyPrice)
                .GreaterThan(0)
                .WithMessage("Günlük fiyat 0'dan büyük olmalýdýr");

            // Deposit
            RuleFor(x => x.DepositAmount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Depozito negatif olamaz");

            // Image
            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Araç görseli boþ olamaz");

            // Seat Count
            RuleFor(x => x.SeatCount)
                .InclusiveBetween(1, 12)
                .WithMessage("Koltuk sayýsý 1 ile 12 arasýnda olmalýdýr");

            // Luggage
            RuleFor(x => x.LuggageCount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Bagaj sayýsý negatif olamaz");

            // Fuel Type
            RuleFor(x => x.FuelType)
                .NotEmpty().WithMessage("Yakýt tipi boþ geçilemez");

        }
    }
}
