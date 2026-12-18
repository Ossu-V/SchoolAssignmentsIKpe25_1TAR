using SchoolAssignmentsIKpe25_1TAR.Core.Domain;
using System.ComponentModel.DataAnnotations;

namespace SchoolAssignmentsIKpe25_1TAR.Models.SchoolAssginment
{
    public class AssignmentUpdateViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Subject { get; set; }
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }
        public AssignmentStatus Status { get; set; }
    }
}
