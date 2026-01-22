using bilet18.Models.Common;

namespace bilet18.Models
{
    public class Job : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = [];
    }
}
