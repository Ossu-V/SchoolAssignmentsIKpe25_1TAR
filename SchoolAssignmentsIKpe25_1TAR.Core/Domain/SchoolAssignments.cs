using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolAssignmentsIKpe25_1TAR.Core.Domain
{
    public class SchoolAssignments
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public AssignmentStatus Status { get; set; } = AssignmentStatus.Tegemata;
    }

        public enum AssignmentStatus
        {
            Tegemata,
            Pooleli,
            Valmis
        }
}

