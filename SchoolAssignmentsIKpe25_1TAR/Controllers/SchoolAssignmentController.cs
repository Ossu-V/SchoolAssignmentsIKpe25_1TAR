using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using SchoolAssignmentsIKpe25_1TAR.Core.ServiceInterface;
using SchoolAssignmentsIKpe25_1TAR.Data;
using SchoolAssignmentsIKpe25_1TAR.Models.SchoolAssginment;
using SchoolAssignmentsIKTpe25_1TAR.Core.Dto;
using SchoolAssignmentsIKpe25_1TAR.Core.Domain;


namespace SchoolAssignmentsIKtpe25_1TAR.Controllers
{
    public class SchoolAssignmentController : Controller
    {
        private readonly ISchoolAssignmentsServices _assignmentService;
        private readonly SchoolAssignmentsContext _context;

        public SchoolAssignmentController
            (
                ISchoolAssignmentsServices assignmentService,
                SchoolAssignmentsContext context
            )
        {
            _assignmentService = assignmentService;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(bool onlyUpcoming = false)
        {
            var query = _context.SchoolAssignments.AsQueryable();

            if (onlyUpcoming)
            {
                query = query
                    .Where(x => x.DueDate >= DateTime.Now)
                    .OrderBy(x => x.DueDate);
            }

            var result = query
                .Select(x => new AssignmentIndexViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Subject = x.Subject,
                    DueDate = x.DueDate,
                    Status = x.Status
                });

            return View("AssignmentIndex", result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            AssignmentCreateViewModel vm = new();

            return View("AssignmentCreate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AssignmentCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("AssignmentCreate", vm);
            }

            var dto = new SchoolAssignmentDto
            {
                Id = Guid.NewGuid(),
                Title = vm.Title,
                Subject = vm.Subject,
                DueDate = vm.DueDate,
                Status = AssignmentStatus.Tegemata
            };

            var result = await _assignmentService.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var assignment = await _assignmentService.Details(id);

            if (assignment == null)
            {
                return NotFound();
            }

            var vm = new AssignmentDetailsViewModel
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Subject = assignment.Subject,
                DueDate = assignment.DueDate,
                Status = assignment.Status
            };

            return View("AssignmentDetails", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var assignment = await _assignmentService.Details(id);

            if (assignment == null)
            {
                return NotFound();
            }

            var vm = new AssignmentUpdateViewModel
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Subject = assignment.Subject,
                DueDate = assignment.DueDate,
                Status = assignment.Status
            };

            return View("AssignmentUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(AssignmentUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View("AssignmentUpdate", vm);
            }

            var dto = new SchoolAssignmentDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Subject = vm.Subject,
                DueDate = vm.DueDate,
                Status = vm.Status
            };

            var result = await _assignmentService.Update(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var assignment = await _assignmentService.Details(id);

            if (assignment == null)
            {
                return NotFound();
            }

            var vm = new AssignmentDeleteViewModel
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Subject = assignment.Subject,
                DueDate = assignment.DueDate,
                Status = assignment.Status
            };

            return View("AssignmentDelete", vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var result = await _assignmentService.Delete(id);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(Guid id, AssignmentStatus status)
        {
            await _assignmentService.ChangeStatus(id, status);
            return RedirectToAction(nameof(Index));
        }

    }
}
