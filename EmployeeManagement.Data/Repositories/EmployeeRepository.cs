using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        // This is the DbContext (the connection to the DB)
        private readonly EmployeeDBEntities _context;

        public EmployeeRepository()
        {
            // When a new repository is created,
            // it creates a new DbContext instance.
            _context = new EmployeeDBEntities();
        }
        public IEnumerable<Employee> GetAll()
        {
            // EF LINQ
            return _context.Employees.ToList();
        }
        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }

        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
        }
        public void Update(Employee employee)
        {
            if(_context.Employees.Any(em => em.Id == employee.Id))
            {
                // Mark the entity as modified
                _context.Entry(employee).State = System.Data.Entity.EntityState.Modified;
            }
        }

        public void Delete(int id)
        {
            var employeeToRemove = _context.Employees.Find(id);
            if(employeeToRemove != null)
            {
                _context.Employees.Remove(employeeToRemove);
            }
        }

        public void Save()
        {
            // Commit all changes to the database
            _context.SaveChanges();
        }

        // --- IDisposable Implementation ---
        // Standard pattern Cleaing up the db context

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
