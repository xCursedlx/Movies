using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Models
{
    public class Movie
    {
        public int Id { get; set; }                    
        public string Title { get; set; }               // (Entry)
        public int Year { get; set; }                    // (Entry)
        
        public double Rating { get; set; }               // (Slider)
        public bool IsReleased { get; set; }             // (Switch)
        public int Duration { get; set; }                 // (Stepper)
        public string Genre { get; set; }                 //  (Picker)
        public int DirectorId { get; set; }              // Связь с режиссером по Id
        public Director Director { get; set; }

        public string DirectorName => Director?.Name ?? "Неизвестен";
        
    }

}
