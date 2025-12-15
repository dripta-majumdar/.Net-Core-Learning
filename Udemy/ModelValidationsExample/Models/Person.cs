using System.ComponentModel.DataAnnotations;
using ModelValidationsExample.CustomValidators;
namespace ModelValidationsExample.Models
{
    public class Person
    {
        [Required(ErrorMessage ="Person name can't be empty")]
        [Display(Name="Person Name")]
        [StringLength(40, MinimumLength =3, ErrorMessage ="{0} length should be between 3 and 40")]
        [RegularExpression("^[A-Za-z .]$")] // Means the PersonName should contain only these characters in it, i.e., Capital A-Z and a-z , space and .
        public string? PersonName { get; set; }
        [EmailAddress(ErrorMessage ="Email Address should be in correct format")]
        public string? Email { get; set;}
        [Phone]
        public string? Phone { get; set; }
        [Required(ErrorMessage ="{0} can't be blank")]
        public string? Password { get; set; }
        [Compare("Password", ErrorMessage ="{0} & Password not matching")]
        public string? ConfirmPassword { get; set; }
        [Range(10, 999.99, ErrorMessage ="{0} range should be between 10 and 999.99")]
        public double? Price { get; set; }

        [MinimumYearValidatorAttribute(2005)]
        public DateTime? DateOfBirth { get; set; }

        public override string ToString()
        {
            return $"Person object- person name: {PersonName}, Email: {Email}, Phone: {Phone}, Password: {Password}, ConfirmPassword: {ConfirmPassword}, Price: {Price}";
        }




    }
}
