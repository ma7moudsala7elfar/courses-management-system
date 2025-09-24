using MVC6.BLL.Services.Interfaces;
using MVC6.BLL.ViewModels;
using MVC6.BLL.ViewModels.CoursesVM;
using MVC6.DAL.Models;
using MVC6.DAL.Repositories.Interfaces;

namespace MVC6.BLL.Services
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork unitOfWork;
        public CourseService(IUnitOfWork unitOfWork) { 
            this.unitOfWork = unitOfWork;
        
        }
        public IEnumerable<Course> GetAll()
        {
            return unitOfWork.Courses.GetAll().Select(c => new Course
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category
            }).ToList();

        }


        public PagedResultVM<CourseVM> GetAllPaged(string? courseName, Categories? courseCategory, int page, int pageSize)
        {
            var courses = unitOfWork.Courses.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(courseName))
            {
                courses = courses.Where(c => c.Name.ToLower().Contains(courseName.ToLower()));
            }
            if (courseCategory.HasValue)
            {
                courses = courses.Where(c => c.Category == courseCategory.Value);
            }

            var pagedCourses = courses
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CourseVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Category = c.Category
                })
                .ToList();

            return new PagedResultVM<CourseVM>
            {
                Items = pagedCourses,
                Page = page,
                PageSize = pageSize,
                TotalCount = courses.Count()
            };
        }


        public CourseDetailsVM? GetCourseDetails(int id)
        {
            var course = unitOfWork.Courses.GetCourseWithInsreuctorsById(id);
            if (course == null) return null;
            return new CourseDetailsVM
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                instructorName = course?.Instructor?.FirstName + " " + course?.Instructor?.LastName,
                Specialization = course?.Instructor?.Specialization
            };
            
        }

        public void Create(CreateCourseVM vm)
        {
            var course = new Course
            {
                Name = vm.Name,
                Description = vm.Description,
                Category = vm.Category,
                InstructorId = vm.InstructorId
            };
            unitOfWork.Courses.Add(course);
            unitOfWork.Complete();
        }

        public void Update(UpdateCourseVM vm)
        {
            var course = new Course
            {
                Id = vm.Id,
                Name = vm.Name,
                Description = vm.Description,
                Category = vm.Category,
                InstructorId = vm.InstructorId

            };
            unitOfWork.Courses.Update(course);
            unitOfWork.Complete();
        }

        public void Delete(int id)
        {
            unitOfWork.Courses.Delete(id);
            unitOfWork.Complete();
        }


        public bool IsCourseNameUnique(string name, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return !unitOfWork.Courses.GetAll().Any(c => c.Name == name && c.Id != excludeId.Value);
            }
            return !unitOfWork.Courses.GetAll().Any(c => c.Name == name);
        }


        public UpdateCourseVM? GetUpdateFormData(int id)
        {
            var course = unitOfWork.Courses.GetById(id);
            if (course == null)  return null; 

             return new UpdateCourseVM
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                InstructorId = course.InstructorId
            };
        }
    }
}
