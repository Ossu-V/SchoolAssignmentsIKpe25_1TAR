using SchoolAssignmentsIKpe25_1TAR.Core.Domain;

namespace SchoolAssignmentsIKpe25_1TAR.Models.SchoolAssginment
{
    public class AssignmentDeleteViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Subject { get; set; }
        public DateTime DueDate { get; set; }
        public AssignmentStatus Status { get; set; }
    }
}
