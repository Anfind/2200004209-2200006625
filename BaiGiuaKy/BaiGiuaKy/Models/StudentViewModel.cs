using BaiGiuaKy.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http; 
using System.Collections.Generic;

namespace BaiGiuaKy.Models
{
    public class StudentViewModel
    {
        public Student Student { get; set; }

        public List<SelectListItem> Departments { get; set; }

        public IFormFile? Photo { get; set; }  
    }
}
