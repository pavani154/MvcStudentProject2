using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcStudentProject2.Models
{
    public class Student
    {
        [Key]
        public int studentid { get; set; }
        [Required,StringLength(50)]
        public string Name { get; set; }
        [Range(18,60)]
        public int Age { get; set; }

        [EmailAddress(ErrorMessage = "Please enter valid email")]
        public string Email { get; set; }
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }


      
    }
}