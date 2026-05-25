using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto.Reviews
{
    public class ReviewDto
    {
        public int Id { get; set; }

        public int Rating { get; set; }
        public string Text { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<string> Images { get; set; }
    
    }
}
