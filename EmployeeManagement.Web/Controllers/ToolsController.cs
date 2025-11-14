using EmployeeManagement.Services;
using EmployeeManagement.Web.ViewModels;
using System.Web.Mvc;

namespace EmployeeManagement.Web.Controllers
{
    public class ToolsController : Controller
    {
        private readonly IDateTimeService _dateTimeService;

        public ToolsController()
        {
            _dateTimeService = new DateTimeService();
        }

        // GET: /Tools/WorkingDaysCalculator
        // Shows the empty form
        [HttpGet]
        public ActionResult WorkingDaysCalculator()
        {
            var model = new WorkingDaysCalculatorViewModel();
            return View(model);
        }
        
        // POST: /Tools/WorkingDaysCalculator
        // Called when user clicked calculate
        [HttpPost]
        public ActionResult WorkingDaysCalculator(WorkingDaysCalculatorViewModel model)
        {
            // Check the model is valid before calculation
            if (ModelState.IsValid)
            {
                // Get  the result using the service
                model.Result = _dateTimeService.CalculateWorkingDays(model.StartDate, model.EndDate);
            }

            // Return the same view with the Result
            return View(model);
        }
    }
}