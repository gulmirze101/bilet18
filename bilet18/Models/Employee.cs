using bilet18.Models.Common;
using Newtonsoft.Json.Linq;

namespace bilet18.Models
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public int JobId { get; set; }
        public Job Job { get; set; } = null!;




    }
}
