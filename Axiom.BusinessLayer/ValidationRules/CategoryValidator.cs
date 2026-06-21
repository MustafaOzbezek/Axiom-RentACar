using FluentValidation;
using Axiom.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.ValidationRules
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(x => x.CategoryName).NotEmpty().WithMessage("Kategori adý boþ geçilemez!");
            RuleFor(x => x.CategoryName).MinimumLength(3).WithMessage("Kategori adý en az 3 karakter olmalýdýr!");
            RuleFor(x => x.CategoryName).MaximumLength(30).WithMessage("Kategori adý en fazla 30 karakter olabilir!");
        }
    }
}
