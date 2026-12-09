using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pr32_pract8trpo_borov
{
    public class TimeValidation : ValidationRule
    {

        public override ValidationResult Validate(object value, CultureInfo cultureInfo) 
        {

            DateTime dateTime;

            if (value == null)
            {

                return new ValidationResult(false, "Заполните поле");

            }

            dateTime = (DateTime)value;

            if (dateTime > DateTime.Today)
            {

                return new ValidationResult(false, "дата не может быть больше сегодняшней");

            }


            return ValidationResult.ValidResult;



        }


    }
}
