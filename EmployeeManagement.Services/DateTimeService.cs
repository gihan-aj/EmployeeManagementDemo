using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Services.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Services
{
    public class DateTimeService : IDateTimeService
    {
        private readonly IHolidayRepository _holidayRepository;
        private readonly ICacheProvider _cacheProvider;

        private const string HolidaysCacheKey = "HolidaysList";

        public DateTimeService()
        {
            _holidayRepository = new HolidayRepository();
            _cacheProvider = new MemoryCacheProvider();
        }

        public DateTimeServiceResult CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            // Validation
            // Start date should be a week day
            if(startDate.DayOfWeek == DayOfWeek.Saturday || startDate.DayOfWeek == DayOfWeek.Sunday)
            {
                return new DateTimeServiceResult
                {
                    IsSuccess = false,
                    ErrorMessage = "The starting day cannot be a weekend day."
                };
            }

            // End date must be after start day
            if(endDate < startDate)
            {
                return new DateTimeServiceResult
                {
                    IsSuccess = false,
                    ErrorMessage = "The end date must be on or after the start date."
                };
            }

            // Get holidays
            // CachedLong -> Because they won't change frequently.
            // Store in a Hash set for faster lookups
            var holidays = _cacheProvider.CachedLong(HolidaysCacheKey, () =>
            {
                // This code runs only if holidays are no in the cache.
                // LINQ is used to get the date from holiday list and stored in a hash set.
                return new HashSet<DateTime>(
                    _holidayRepository.GetAll().Select(h => h.HolidayDate)
                );
            });

            // --- Calculation Logic ---
            int workingDays = 0;

            // Loop from start date to the end date one day at a time
            for(DateTime currentDate = startDate; currentDate <= endDate; currentDate = currentDate.AddDays(1))
            {
                // Check if the date is a weekend date
                if(currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    // Skip to next iteration
                    continue;
                }

                // Check if it is a holiday
                // Hash set is good for "Contains" checks
                if (holidays.Contains(currentDate))
                {
                    continue;
                }

                // If it is a not a weekend or holiday it is a working day
                workingDays++;
            }

            // Return the successful result
            return new DateTimeServiceResult
            {
                IsSuccess = true,
                WorkingDays = workingDays
            };
        }
    }
}
