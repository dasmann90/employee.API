using employee.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _dbContext;

        public EmployeeController(EmployeeDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        [HttpGet("getEmployee")]
        public IActionResult GetAllEmployee()
        {
            var result = _dbContext.EmployeeModels.ToList();
            return Ok(result);
        }

        [HttpPost("createNewEmployee")]

        public ActionResult<EmployeeModel> CreateEmployee(EmployeeModel Request)
        {
            _dbContext.EmployeeModels.Add(Request);
            _dbContext.SaveChanges();
            return Created("New Employee has been created", Request);  
        }

       /* [HttpPut("editEmployee")]

         public IActionResult EditEmployeeById(EmployeeModel Request, int EmpId)
         {
             var exitEmployee = _dbContext.EmployeeModels.Find(EmpId);
             if(exitEmployee != null)
             {
                 exitEmployee.empName = Request.empName;
                 exitEmployee.empState = Request.empState;
                 exitEmployee.empEmail = Request.empEmail;
                 exitEmployee.empCity = Request.empCity;
                 exitEmployee.empState = Request.empState;
                 exitEmployee.empMobile  = Request.empMobile;
                 _dbContext.EmployeeModels.Update(exitEmployee);
                 _dbContext.SaveChanges();
                 return Ok(exitEmployee);

             }
             return NotFound("Data not Found");
         }*/

        [HttpPut("editEmployee")]
        public IActionResult EditEmployeeById([FromQuery] EmployeeModel Request, int EmpId)
        {
            var exitEmployee = _dbContext.EmployeeModels
                .SingleOrDefault(x => x.empId == EmpId);

            if (exitEmployee == null)
            {
                return NotFound("Employee not found");
            }

            _dbContext.Entry(exitEmployee).CurrentValues.SetValues(Request);
            _dbContext.SaveChanges();

            return Ok(exitEmployee);
        }

        [HttpDelete("delEmployee")]
        public IActionResult DeleteEmployee([FromQuery] int EmpId)
        {
            var employee = _dbContext.EmployeeModels
                .SingleOrDefault(x => x.empId == EmpId);

            if (employee == null)
            {
                return NotFound(new
                {
                    msg = "Employee not found",
                    employeeId = EmpId
                });
            }

            _dbContext.EmployeeModels.Remove(employee);
            _dbContext.SaveChanges();

            return Ok(new
            {
                msg = "Employee has been deleted successfully",
                employee
            });
        }
    }
}
