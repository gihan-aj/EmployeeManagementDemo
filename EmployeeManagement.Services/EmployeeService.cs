using EmployeeManagement.Data;
using EmployeeManagement.Data.Repositories;
using EmployeeManagement.Services.Caching;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        // Dependency on the repository
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ICacheProvider _cacheProvider;

        // A constant for the cache key
        private const string EmployeeListCacheKey = "EmployeeList";

        public EmployeeService()
        {
            // Direct injection
            _employeeRepository = new EmployeeRepository();
            _cacheProvider = new MemoryCacheProvider();
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            // lambda expression  for the delegate function
            return _cacheProvider.Cached(EmployeeListCacheKey, () =>
            {
                // Only runs if the list is not in the cache
                // .ToList() to execute the query and actual list gets cached.
                return _employeeRepository.GetAll().ToList();
            });
        }

        public Employee GetEmployeeById(int id)
        {
            return _employeeRepository.GetById(id);
        }

        public void CreateEmployee(Employee employee)
        {
            // Add the employee
            _employeeRepository.Add(employee);
            // Save the changes
            _employeeRepository.Save();
            // Clear the cache after the change
            _cacheProvider.ClearCache(EmployeeListCacheKey);
        }

        public void UpdateEmployee(Employee employee)
        {
            _employeeRepository.Update(employee);
            _employeeRepository.Save();
            _cacheProvider.ClearCache(EmployeeListCacheKey);
        }

        public void DeleteEmployee(int id)
        {
            _employeeRepository.Delete(id);
            _employeeRepository.Save();
            _cacheProvider.ClearCache(EmployeeListCacheKey);
        }
    }
}
