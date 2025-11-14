using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Data
{
    // Buddy class to add validation rules
    internal class EmployeeMetaData
    {
        [Required(ErrorMessage = "The employee name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [MaxLength(100, ErrorMessage = "Email cannot be longer than 100 characters.")]
        public string Email {  get; set; }

        [Display(Name = "Job Title")]
        [MaxLength(100, ErrorMessage = "Job Title cannot be longer than 100 characters.")]
        public string JobTitle { get; set; }
    }

    // Tells .NET to "merge" this class with
    // the auto generated Employee.cs class
    [MetadataType(typeof(EmployeeMetaData))]
    public partial class Employee
    {
        // This class is intentionally left empty.
        // Its only job is to link the auto-generated
        // Employee class to EmployeeMetadata.
    }
}
