using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr32_pract8trpo_borov
{
    public class TipValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {

            var opisanie = (value ?? "").ToString().Trim();

            if (opisanie.Length > 100 )
            {
                return new ValidationResult(false, "не должно быть больше 100 символов");
            }


            return ValidationResult.ValidResult;


        }




    }
}
