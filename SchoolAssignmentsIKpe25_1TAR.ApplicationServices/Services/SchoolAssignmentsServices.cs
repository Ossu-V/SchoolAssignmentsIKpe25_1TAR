using Microsoft.EntityFrameworkCore;
using SchoolAssignmentsIKpe25_1TAR.Core.Domain;
using SchoolAssignmentsIKpe25_1TAR.Core.ServiceInterface;
using SchoolAssignmentsIKpe25_1TAR.Data;
using SchoolAssignmentsIKTpe25_1TAR.Core.Dto;


namespace SchoolAssignmentsIKpe25_1TAR.ApplicationServices.Services
{
    public class SchoolAssignmentsServices : ISchoolAssignmentsServices
    {
        private readonly SchoolAssignmentsContext _context;

        public SchoolAssignmentsServices
            (
                SchoolAssignmentsContext context
            )
        {
            _context = context;
        }

        public async Task<SchoolAssignments> Create(SchoolAssignmentDto dto)
        {
            Validate(dto);

            if (dto.DueDate.Date < DateTime.Today)
            {
                throw new ArgumentException("Tähtaeg ei tohi olla minevikus.");
            }

            SchoolAssignments assignment = new SchoolAssignments();

            assignment.Id = Guid.NewGuid();
            assignment.Title = dto.Title;
            assignment.Subject = dto.Subject;
            assignment.DueDate = dto.DueDate;
            assignment.Status = AssignmentStatus.Tegemata;

            await _context.SchoolAssignments.AddAsync(assignment);
            await _context.SaveChangesAsync();

            return assignment;
        }

        public async Task<SchoolAssignments?> Details(Guid id)
        {
            var result = await _context.SchoolAssignments
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task<SchoolAssignments?> Update(SchoolAssignmentDto dto)
        {
            Validate(dto);

            var assignment = await _context.SchoolAssignments
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (assignment == null)
            {
                return null;
            }

            assignment.Title = dto.Title;
            assignment.Subject = dto.Subject;
            assignment.DueDate = dto.DueDate;
            assignment.Status = dto.Status;

            _context.SchoolAssignments.Update(assignment);
            await _context.SaveChangesAsync();

            return assignment;
        }

        public async Task<SchoolAssignments?> Delete(Guid id)
        {
            var result = await _context.SchoolAssignments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null)
            {
                return null;
            }

            _context.SchoolAssignments.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }

        private static void Validate(SchoolAssignmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new ArgumentException("Pealkiri on kohustuslik.");
            }

            if (string.IsNullOrWhiteSpace(dto.Subject))
            {
                throw new ArgumentException("Aine on kohustuslik.");
            }

            if (dto.DueDate == default)
            {
                throw new ArgumentException("Tähtaeg on kohustuslik.");
            }
        }

        public Task<List<SchoolAssignments>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<SchoolAssignments?> ChangeStatus(Guid id, AssignmentStatus status)
        {
            throw new NotImplementedException();
        }

        public Task<List<SchoolAssignments>> GetUpcoming(int days)
        {
            throw new NotImplementedException();
        }
    }
}