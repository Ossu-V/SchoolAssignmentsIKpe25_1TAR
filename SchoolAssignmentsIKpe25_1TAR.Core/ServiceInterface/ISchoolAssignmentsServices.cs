using SchoolAssignmentsIKpe25_1TAR.Core.Domain;
using SchoolAssignmentsIKTpe25_1TAR.Core.Dto;

namespace SchoolAssignmentsIKpe25_1TAR.Core.ServiceInterface
{
    public interface ISchoolAssignmentsServices
    {

        Task<SchoolAssignments> Create(SchoolAssignmentDto dto);
        Task<SchoolAssignments> Details(Guid id);
        Task<SchoolAssignments> Update(SchoolAssignmentDto dto);
        Task<SchoolAssignments> Delete(Guid id);
        Task<List<SchoolAssignments>> GetAll();
        Task<SchoolAssignments?> ChangeStatus(Guid id, AssignmentStatus status);
        Task<List<SchoolAssignments>> GetUpcoming(int days);
    }
}