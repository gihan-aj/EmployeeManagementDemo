using EmployeeManagement.Data;
using EmployeeManagement.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace EmployeeManagement.Web.Controllers
{
    public class EmployeesController : Controller
    {
        // Instance of the service
        private readonly IEmployeeService _employeeService;

        public EmployeesController()
        {
            // For complex apps -> needs to use Dependency Injection
            _employeeService = new EmployeeService();
        }

        // Action method
        // Handles get requests for .../Employess/Index
        // GET: Employees
        public ActionResult Index()
        {
            // Ask the service for the data
            IEnumerable<Employee> employees = _employeeService.GetAllEmployees();
            // Pass the list to the view
            return View(employees);
            // MVC Framework looks for a file at Views/Employees/Index.cshtml.
            // The employees list is passed to that view as its "Model"
        }

        // GET: /Employees/Create
        // Display the empty form
        public ActionResult Create()
        {
            // Views/Employees/Create.cshtml
            return View();
        }

        // POST: /Employees/Create
        // Receives the form data when user clicks "Save"
        // 'ValidateAntiForgeryToken' helps prevent Cross-Site Request Forgery attacks.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee employee)
        {
            // Check for data validation
            if (ModelState.IsValid)
            {
                _employeeService.CreateEmployee(employee);
                // After saving, redirect the user back to the main list
                return RedirectToAction("Index");
            }

            // If data is bad, send the data back to show typed data with validation errors
            return View(employee);
        }

        // GET: /Employees/Edit/{id}
        // Edit specific employee
        public ActionResult Edit(int? id)
        {
            if(id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Bad Request.");
            }

            // Find the empployee
            Employee employee = _employeeService.GetEmployeeById(id.Value);

            if(employee == null)
            {
                // If not found, return a 404 error
                return HttpNotFound();
            }

            // Pass the found employee to the view
            return View(employee);
        }

        // POST: /Employees/Edit/{id}
        // Received the submitted past data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                // update and redirect
                _employeeService.UpdateEmployee(employee);
                return RedirectToAction("Index");
            }

            // If data bas, return data back to the form
            return View(employee);
        }

        // GET: /Employees/Delete/{id}
        // Shows a confirmation page
        public ActionResult Delete(int? id)
        {
            if(id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = _employeeService.GetEmployeeById(id.Value);

            if(employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }

        // POST: /Employees/Delete/{id}
        // Called when the user confirmes the delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            _employeeService.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

        // GET: ?Employees/Details/{id}
        // A read-only view of a single employee
        public ActionResult Details(int? id)
        {
            if(id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Employee ID is not found.");
            }

            Employee employee = _employeeService.GetEmployeeById(id.Value);
            if(employee == null)
            {
                return HttpNotFound("Employee is not found.");
            }

            return View(employee);
        }
    }
}