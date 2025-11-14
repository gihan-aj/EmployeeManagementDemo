using System;
using System.Collections.Generic;

namespace EmployeeManagement.Data.Repositories
{
    public interface IEmployeeRepository : IDisposable
    {
        IEnumerable<Employee> GetAll();

        Employee GetById(int id);

        void Add(Employee employee);

        void Update(Employee employee);

        void Delete(int id);

        // A method to commit the changes to the DB
        void Save();
    }
}
