using System.ComponentModel.DataAnnotations;

namespace ModelValidationsExample.CustomValidators
{
    public class MinimumYearValidatorAttribute: ValidationAttribute
    {
        public int? MinimumYear { get; set; } //Created a property so that we don't have to provide fixed value from here like 2000 or anything. So that we can set the value from the Person class itself like this ---> [MinimumYearValidatorAttribute(2005)]
        public string DefaultErrorMessage { get; set; } = "Year should not be less than {0}"; // {0} here means MinimumYear
        //Paramterless constructor
        public MinimumYearValidatorAttribute()
        {

        }
        //Parameterised Constructor
        public MinimumYearValidatorAttribute(int minimumYear) // This constructor we are using in the Person class for validating the DateOfBirth
        {
            MinimumYear = minimumYear;
        }
        
        //Below is the custom validator
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) //here the "value" represents the value of the "DateOfBirth" property in the Person class
        {
            //return base.IsValid(value);
            if (value != null)
            {
                DateTime date = (DateTime)value;
                if (date.Year >= MinimumYear) // Here we are making the 
                {
                    //return new ValidationResult("Minimum year allowed is 2000");
                    return new ValidationResult(string.Format(ErrorMessage ?? DefaultErrorMessage, MinimumYear));// ?? means if 1st valu(i.e. ErrorMessage) is null then 2nd value(i.e., DefaultErrorMessage) will execute.
                }//Also since we have not put any kind of ErrorMessage on the [MinimumYearValidatorAttribute] in the person class for the DateOfBirth so the "DefaultMessage" will run
                else return ValidationResult.Success;
            }
            return null;
        }
    }
}
