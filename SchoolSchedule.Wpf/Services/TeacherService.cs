using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class TeacherService
    {
        private readonly HttpClient _httpClient;
        public TeacherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<TeacherDto>> GetAllTeachersAsync()
        {
            var teachers = await _httpClient.GetFromJsonAsync<List<TeacherDto>>("api/teachers");
            return teachers ?? new List<TeacherDto>();
        }
        public async Task<TeacherDto> GetTeacherByIdAsync(int id)
        {
            var teacher = await _httpClient.GetFromJsonAsync<TeacherDto>($"api/teachers/{id}");
            return teacher ?? new TeacherDto();
        }
        public async Task AddTeacherAsync(TeacherDto teacher)
        {
            await _httpClient.PostAsJsonAsync("api/teachers", teacher);
        }
        public async Task DeleteTeacherAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/teachers/{id}");
        }
        public async Task UpdateTeacherAsync(TeacherDto teacher)
        {
            await _httpClient.PutAsJsonAsync("api/teachers", teacher);
        }
    }
}
