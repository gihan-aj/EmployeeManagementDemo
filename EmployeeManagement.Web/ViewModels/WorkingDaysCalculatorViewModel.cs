using EmployeeManagement.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.ViewModels
{
    public class WorkingDaysCalculatorViewModel : IValidatableObject
    {
        // Set defsult dates using constructor
        public WorkingDaysCalculatorViewModel()
        {
            StartDate = DateTime.Today;
            EndDate = DateTime.Today.AddDays(30);
        }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        // [DataType(DataType.Date)] will give a calendar popup using <input type="date">

        // Hold the answer or the error from the service
        public DateTimeServiceResult Result { get; set; }

        // Implement the validate method
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Custom logic for validation
            if(EndDate < StartDate)
            {
                // Error will be shown in the validation summary
                yield return new ValidationResult(
                    "The end date must be on or after the start date.",
                    new[] { "EndDate" }
                ); // To Associate the error with a field.
            }
        }
    }
}