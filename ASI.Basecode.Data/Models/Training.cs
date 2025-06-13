using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Training
    {
        public int Id { get; set; }
        public string trainingId { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string coverPhotoId { get; set; }
        public string authorId { get; set; }
        public string categoryId { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
