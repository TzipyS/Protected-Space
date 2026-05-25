using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Dto.Reviews
{
    public class CreateReviewDto
    {
        public int ShelterId { get; set; }
        public int Rating { get; set; }
        public string Text { get; set; }
    }
}
