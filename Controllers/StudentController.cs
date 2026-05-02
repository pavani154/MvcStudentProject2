using MvcStudentProject2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Cache;
using System.Web;
using System.Web.Mvc;

namespace MvcStudentProject2.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Details()
        {
            Student objs = new Student()
            {
                studentid = 0,
                Name = "Johnanthan Samual",
                Age = 20,
                Email = "JoshnanthanSamual@gmail.com",
                EnrollmentDate = new DateTime(2023, 1, 1)
            };
            return View(objs);
        }
        public ActionResult ListStudent()
        {
            List<Student> objstu = new List<Student>()
            {
                new Student()
                {
                    studentid=101,
                    Name="Lakshmi",
                    Age=27,
                    Email="Lakshmi@gmail.com",
                    EnrollmentDate=new DateTime(2023, 6, 10)
                },
                new Student(){studentid=102,Name="Suresh",Age=23,Email="Suresh@gmail.com", EnrollmentDate=new DateTime(2022,2,23)} ,
                 new Student(){studentid=103,Name="Deekshitha",Age=23,Email="Deekshitha@gmail.com",EnrollmentDate=new DateTime(2021,7,8)} ,
                new Student(){studentid=104,Name="Abc",Age=26,Email="Abc@gmail.com",EnrollmentDate=new DateTime(2022,10,28)} , new Student(){studentid=105,Name="Xyz",Age=22,Email="Xyz@gmail.com",EnrollmentDate=new DateTime(2022,11,17)} ,
               
            };
            return View(objstu);
        }
    }
}