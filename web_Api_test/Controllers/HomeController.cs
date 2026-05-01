using Microsoft.AspNetCore.Mvc;
using web_Api_test.Model;

namespace web_Api_test.Controllers
{
    /// <summary>
    /// Provides CRUD operations for employees.
    /// </summary>
    /// <remarks>
    /// This controller allows clients to retrieve, create, update, and delete employee records.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly AppDbContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="db">The database context used to access employee data.</param>
        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Retrieves all employees from the database.
        /// </summary>
        /// <returns>A list of all employees.</returns>
        /// <response code="200">Employees retrieved successfully.</response>
        [HttpGet]
        public IActionResult Get_data()
        {
            return Ok(_db.Employees.ToList());
        }

        /// <summary>
        /// Retrieves a specific employee by ID.
        /// </summary>
        /// <param name="id">The ID of the employee to retrieve.</param>
        /// <returns>The employee data if found.</returns>
        /// <response code="200">Employee retrieved successfully.</response>
        /// <response code="404">Employee not found.</response>
        [HttpGet("{id}")]
        public IActionResult Get_data(int id)
        {
            var emp = _db.Employees.Find(id);

            if (emp == null)
                return NotFound();

            return Ok(emp);
        }

        /// <summary>
        /// Adds a new employee to the database.
        /// </summary>
        /// <param name="model">The employee data to create.</param>
        /// <returns>The created employee object.</returns>
        /// <response code="200">Employee added successfully.</response>
        /// <response code="400">Invalid employee data.</response>
        [HttpPost]
        public IActionResult Add(Employee model)
        {
            if (model == null)
                return BadRequest("Model is null");

            _db.Employees.Add(model);
            _db.SaveChanges();

            return Ok(model);
        }

        /// <summary>
        /// Updates an existing employee by ID.
        /// </summary>
        /// <param name="id">The ID of the employee to update.</param>
        /// <param name="model">The new employee data.</param>
        /// <returns>The updated employee object.</returns>
        /// <response code="200">Employee updated successfully.</response>
        /// <response code="404">Employee not found.</response>
        [HttpPut("{id}")]
        public IActionResult Edit(int id, Employee model)
        {
            var emp = _db.Employees.Find(id);

            if (emp == null)
                return NotFound();

            emp.Name = model.Name;
            emp.Jop_Description = model.Jop_Description;

            _db.SaveChanges();

            return Ok(emp);
        }

        /// <summary>
        /// Deletes an employee by ID.
        /// </summary>
        /// <param name="id">The ID of the employee to delete.</param>
        /// <returns>The deleted employee object.</returns>
        /// <response code="200">Employee deleted successfully.</response>
        /// <response code="404">Employee not found.</response>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = _db.Employees.Find(id);

            if (emp == null)
                return NotFound();

            _db.Employees.Remove(emp);
            _db.SaveChanges();

            return Ok(emp);
        }
    }
}