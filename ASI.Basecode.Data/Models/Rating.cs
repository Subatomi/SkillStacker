using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Rating
    {
        public int RatingId { get; set; }
        public int Ratings { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        //[ForeignKey("TrainingId")]
        public int TrainingId { get; set; }
        public Training Training { get; set; }

        //[ForeignKey("UserId")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
