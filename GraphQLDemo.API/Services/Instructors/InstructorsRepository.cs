using GraphQLDemo.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.API.Services.Instructors
{
    public class InstructorsRepository
    {
        private readonly IDbContextFactory<SchoolDbContext> _contextFactory;

        public InstructorsRepository(IDbContextFactory<SchoolDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        //public async Task<IEnumerable<CourseDTO>> GetAll()
        //{
        //    using (SchoolDbContext context = _contextFactory.CreateDbContext())
        //    {
        //        return await context.Courses!.ToListAsync();
        //    }
        //}

        public async Task<InstructorDTO> GetById(Guid instructorId)
        {
            using (SchoolDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Instructors!.FirstOrDefaultAsync(x => x.Id == instructorId);
            }
        }

        public async Task<IEnumerable<InstructorDTO>> GetManyByIds(IReadOnlyList<Guid> instructorIds)
        {
            using (SchoolDbContext context = _contextFactory.CreateDbContext())
            {
                return await context.Instructors!.Where(i => instructorIds.Contains(i.Id)).ToListAsync();
            }
        }

        //public async Task<CourseDTO> Create(CourseDTO course)
        //{
        //    using (SchoolDbContext context = _contextFactory.CreateDbContext())
        //    {
        //        context.Courses!.Add(course);
        //        await context.SaveChangesAsync();
        //        return course;
        //    }
        //}

        //public async Task<CourseDTO> Update(CourseDTO course)
        //{
        //    using (SchoolDbContext context = _contextFactory.CreateDbContext())
        //    {
        //        context.Courses!.Update(course);
        //        await context.SaveChangesAsync();
        //        return course;
        //    }
        //}

        //public async Task<bool> Delete(Guid id)
        //{
        //    using (SchoolDbContext context = _contextFactory.CreateDbContext())
        //    {
        //        CourseDTO course = new CourseDTO() { Id = id };
        //        context.Courses!.Remove(course);
        //        return await context.SaveChangesAsync() > 0;
        //    }
        //}
    }
}
