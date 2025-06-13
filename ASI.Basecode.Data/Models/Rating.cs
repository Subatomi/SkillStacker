using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public string userId { get; set; }
        public string trainingId { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
