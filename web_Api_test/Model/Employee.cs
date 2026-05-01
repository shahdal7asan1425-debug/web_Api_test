using System.ComponentModel.DataAnnotations;

namespace web_Api_test.Model
{
    /// <summary>
    /// Represents an employee entity in the system.
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Gets or sets the unique identifier of the employee.
        /// </summary>
        [Key]
        public int Employee_Id { get; set; }

        /// <summary>
        /// Gets or sets the employee name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the employee job description.
        /// </summary>
        public string Jop_Description { get; set; }
    }
}

