using Bogus;
using GraphQLDemo.API.DTOs;
using GraphQLDemo.API.Models;
using GraphQLDemo.API.Services.Courses;

namespace GraphQLDemo.API.Schema.Queries
{
    public class Query
    {
        private readonly CoursesRepository _coursesRepository;

        public Query(CoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }

        public async Task<IEnumerable<CourseType>> GetCourses()
        {
            var courseDTOs = await _coursesRepository.GetAll();

            return courseDTOs.Select(c => new CourseType()
            {
                Id = c.Id,
                Name = c.Name,
                Subject = c.Subject,
                InstructorId = c.InstructorId,
            });
        }   

        public async Task<CourseType> GetCourseByIdAsync(Guid id)
        {
            CourseDTO coureDTO = await _coursesRepository.GetById(id);
            return new CourseType()
            {
                Id = coureDTO.Id,
                Name = coureDTO.Name,
                Subject = coureDTO.Subject,
                InstructorId= coureDTO.InstructorId,
            };
        }

        [GraphQLDeprecated("This query is deprecated")]
        public string Instructions => "Instructions";
    }
}
