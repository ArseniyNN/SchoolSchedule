using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class ClassServices
    {
        private readonly HttpClient _httpClient;
        public ClassServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<ClassDto>> GetClassesAsync()
        {
            var classses = await _httpClient.GetFromJsonAsync<List<ClassDto>>("api/classes");
            return classses ?? new List<ClassDto>();
        }
        public async Task<ClassDto> GetClassByIdAsync(int id)
        {
            var classe = await _httpClient.GetFromJsonAsync<ClassDto>($"api/classes/{id}");
            return classe ?? new ClassDto();
        }
        public async Task AddClassAsync(ClassDto classDto)
        {
            await _httpClient.PostAsJsonAsync("api/classes" , classDto);
        }
        public async Task DeleteClassAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/classes/{id}");
        }
        public async Task UpdateClassAsync(ClassDto classDto)
        {
            await _httpClient.PutAsJsonAsync("api/classes", classDto);
        }
    }
}
