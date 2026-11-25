using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class SubjectService
    {
        private readonly HttpClient _httpClient;
        public SubjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<SubjectDto>> GetAllSubjectsAsync()
        {
            var subjects = await _httpClient.GetFromJsonAsync<List<SubjectDto>>("api/subjects");
            return subjects ?? new List<SubjectDto>();
        }
        public async Task<SubjectDto> GetSubjectByIdAsync(int id)
        {
            var subject = await _httpClient.GetFromJsonAsync<SubjectDto>($"api/subjects/{id}");
            return subject ?? new SubjectDto();
        }
        public async Task AddSubjectAsync(SubjectDto subject)
        {
            await _httpClient.PostAsJsonAsync("api/subjects", subject);
        }
        public async Task DeleteSubjectAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/subjects/{id}");
        }
        public async Task UpdateSubjectAsync(SubjectDto subject)
        {
            await _httpClient.PutAsJsonAsync("api/subjects", subject);
        }
    }
}
