using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Enums.Validator
{
    public class ValidEnumAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public ValidEnumAttribute(Type enumType)
        {
            if (!enumType.IsEnum)
                throw new ArgumentException("Type must be an enum.");

            _enumType = enumType;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || !Enum.IsDefined(_enumType, value))
            {
                var validValues = string.Join(", ",
                    Enum.GetValues(_enumType)
                        .Cast<Enum>()
                        .Select(v => $"{Convert.ToInt32(v)} - {GetDisplayName(v)}"));

                return new ValidationResult(
                    $"{validationContext.DisplayName} has an invalid value. Allowed values are ({validValues})."
                );
            }

            return ValidationResult.Success;
        }

        private static string GetDisplayName(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
                                 .Cast<DisplayAttribute>()
                                 .FirstOrDefault();
            return attribute?.Name ?? value.ToString();
        }
    }

}
