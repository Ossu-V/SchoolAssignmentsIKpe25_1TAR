using SchoolAssignmentsIKpe25_1TAR.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolAssignmentsIKTpe25_1TAR.Core.Dto
{
    public class SchoolAssignmentDto
    {
        public Guid? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public AssignmentStatus Status { get; set; }
    }
}