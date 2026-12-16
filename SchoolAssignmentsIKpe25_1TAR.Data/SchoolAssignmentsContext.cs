using Microsoft.EntityFrameworkCore;
using SchoolAssignmentsIKpe25_1TAR.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolAssignmentsIKpe25_1TAR.Data
{
    public class SchoolAssignmentsContext : DbContext
    {
        public SchoolAssignmentsContext(DbContextOptions<SchoolAssignmentsContext> options) : base(options)
        { }

        public DbSet<SchoolAssignments> SchoolAssignments { get; set; }
    }
}
