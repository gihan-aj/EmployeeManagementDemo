using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Data.Repositories
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly EmployeeDBEntities _context;

        public HolidayRepository()
        {
            _context = new EmployeeDBEntities();
        }

        public IEnumerable<Holiday> GetAll()
        {
            return _context.Holidays.ToList();
        }

        // --- IDisposable Implementation ---
        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
