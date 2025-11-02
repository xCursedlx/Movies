using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Models
{
    public class Director
    {
        public int Id { get; set; }                     
        public string? Name { get; set; }                  
        public int BirthYear { get; set; }                
        public bool IsActive { get; set; }               
        public int NumberOfAwards { get; set; }          
        public string? MainGenre { get; set; }             
    }

}
