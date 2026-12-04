using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class TeacherSubjectService
    {
        private readonly HttpClient _httpClient;
        public TeacherSubjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<TeacherSubjectDto>> GetAllTeacherSubjectsAsync()
        {
            var teacherSubjests = await _httpClient.GetFromJsonAsync<List<TeacherSubjectDto>>("api/teacherSubjects");
            return teacherSubjests ?? new List<TeacherSubjectDto>();
        }
        public async Task<TeacherSubjectDto> GetTeacherSubjectByIdAsync(int id)
        {
            var teacherSubject = await _httpClient.GetFromJsonAsync<TeacherSubjectDto>($"api/teacherSubjects/{id}");
            return teacherSubject ?? new TeacherSubjectDto();
        }
        public async Task AddTeacherSubjectAsync(TeacherSubjectDto teacherSubject)
        {
            await _httpClient.PostAsJsonAsync("api/teacherSubjects", teacherSubject);
        }
        public async Task DeleteTeacherSubjectAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/teacherSubjects/{id}");
        }
        public async Task UpdateTeacherSubjectAsync(TeacherSubjectDto teacherSubject)
        {
            await _httpClient.PutAsJsonAsync("api/teacherSubjects", teacherSubject);
        }
    }
}
