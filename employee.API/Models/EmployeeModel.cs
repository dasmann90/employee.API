using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace employee.API.Models
{
    [Table("employeeMaster_tbl")]
    public class EmployeeModel
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int empId { get; set; }
        [MaxLength(50)]
        [Required]
        public string empName { get; set; } = string.Empty;
        [MaxLength(10)]
        [MinLength(10)]
        [Required]
        public string empMobile { get; set; } = string.Empty;
        [MaxLength(50)]
        [Required]
        public string empEmail { get; set; } = string.Empty;
        [MaxLength(50)]
        public string empCity { get; set; } = string.Empty;
        [MaxLength(50)]
        public string empState { get; set; } = string.Empty;
        [MaxLength(500)]
        public string address { get; set; } = string.Empty;

    }
}








