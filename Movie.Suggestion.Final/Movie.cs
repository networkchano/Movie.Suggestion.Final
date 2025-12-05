using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie.Suggestion.Final
{
    
        public class Movie
        {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }
        public bool IsFavorite { get; set; }

        public Movie() { }  // REQUIRED
    }
    }

