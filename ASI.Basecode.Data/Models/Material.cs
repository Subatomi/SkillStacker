using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string materialId { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string fileId { get; set; }
        public string type { get; set; }
        public string topicId { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}
