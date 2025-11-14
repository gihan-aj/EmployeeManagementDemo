using System;
using System.Collections.Generic;

namespace EmployeeManagement.Data.Repositories
{
    public interface IHolidayRepository : IDisposable
    {
        IEnumerable<Holiday> GetAll();
    }
}
