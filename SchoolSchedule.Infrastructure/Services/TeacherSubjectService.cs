using Microsoft.EntityFrameworkCore;
using SchoolSchedule.Core.Entities;
using SchoolSchedule.Core.Interfaces;
using SchoolSchedule.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Infrastructure.Services
{
    public class TeacherSubjectService : ITeacherSubjectService
    {
        private readonly IRepository<TeacherSubject> _repository;
        private readonly AppDbContext _context;
            public TeacherSubjectService(IRepository<TeacherSubject> repository , AppDbContext context)
            {
            _context = context;
            _repository = repository;
            }
        public async Task<TeacherSubject?> GetTeacherSubjectByIdAsync(int id)
        {
            var ts = await _repository.GetByIdAsync(id);
            if(ts != null)
            {
                return ts;
            }
            else
            {
                return null;
            }
        }
        public async Task<IEnumerable<TeacherSubject>> GetAllTeacherSubjectsAsync()
        {
            var teacherSubjects = await _context.TeacherSubjects.Include(ts =>ts.Teacher).Include(ts => ts.Subject).ToListAsync();
            return teacherSubjects;
        }
        public async Task AddTeacherSubjectAsync(TeacherSubject teacherSubject)
        {
            if(teacherSubject != null)
            {
                await _repository.AddAsync(teacherSubject);
            }
        }
        public async Task UpdateTeacherSubjectAsync(TeacherSubject teacherSubject)
        {
            if(teacherSubject != null)
            {
                await _repository.UpdateAsync(teacherSubject);
            }
        }
        public async Task DeleteTeacherSubjectAsync(int id)
        {
            if(id >= 0)
            {
                await _repository.DeleteAsync(id);
            }
        }
    }
}
