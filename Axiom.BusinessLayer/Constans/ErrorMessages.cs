using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Axiom.BusinessLayer.Constans
{
    public class ErrorMessages
    {
        public const string CustomerNameRequired = "Müþteri adý boþ býrakýlamaz.";
        public const string CustomerSurnameRequired = "Müþteri soyadý boþ býrakýlamaz.";
        public const string InvalidEmail = "Geçerli bir email adresi giriniz.";
        public const string InvalidPhone = "Telefon numarasý geçersiz.";
        public const string IdentityNumberInvalid = "Kimlik numarasý 11 haneli olmalýdýr.";
        public const string DrivingLicenseRequired = "Ehliyet numarasý boþ býrakýlamaz.";
        public const string DrivingLicenseDateInvalid = "Ehliyet tarihi gelecekte olamaz.";

    }
}
