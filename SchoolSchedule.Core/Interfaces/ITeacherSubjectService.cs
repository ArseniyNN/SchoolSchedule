using SchoolSchedule.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolSchedule.Core.Interfaces
{
    public interface ITeacherSubjectService
    {
        Task<TeacherSubject?> GetTeacherSubjectByIdAsync(int Id);
        Task<IEnumerable<TeacherSubject>> GetAllTeacherSubjectsAsync();
        Task AddTeacherSubjectAsync(TeacherSubject teacherSubject);
        Task DeleteTeacherSubjectAsync(int Id);
        Task UpdateTeacherSubjectAsync(TeacherSubject teacherSubject);
    }
}
