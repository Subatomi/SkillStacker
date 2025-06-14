using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Training
    {
        public int TrainingId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverPhotoId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<Rating> Ratings { get; set; }

        //[ForeignKey("AuthorId")]
        public int AuthorId { get; set; }
        public User Author { get; set; }

        //[ForeignKey("CategoryId")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        //[ForeignKey("Topics")]
        public ICollection<Topic> Topics { get; set; }
    }
}
