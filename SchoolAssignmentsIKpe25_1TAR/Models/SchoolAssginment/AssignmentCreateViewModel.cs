using System.ComponentModel.DataAnnotations;

namespace SchoolAssignmentsIKpe25_1TAR.Models.SchoolAssginment
{
    public class AssignmentCreateViewModel
    {
        public string? Title { get; set; }
        public string? Subject { get; set; }
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Today;
    }
}
