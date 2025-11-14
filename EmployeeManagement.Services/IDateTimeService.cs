using System;

namespace EmployeeManagement.Services
{
    public class DateTimeServiceResult
    {
        public int WorkingDays { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }

    public interface IDateTimeService
    {
        DateTimeServiceResult CalculateWorkingDays(DateTime startDate, DateTime endDate);
    }
}
