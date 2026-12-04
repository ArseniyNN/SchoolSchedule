using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class ScheduleService
    {
        private readonly HttpClient _httpClient;
        public ScheduleService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<ScheduleDto>> GetAllSchedulesAsync()
        {
            var schedules = await _httpClient.GetFromJsonAsync<List<ScheduleDto>>("api/schedules");
            return schedules ?? new List<ScheduleDto>();
        }
        public async Task<ScheduleDto> GetScheduleByIdAsync(int id)
        {
            var schedule = await _httpClient.GetFromJsonAsync<ScheduleDto>($"api/schedules/{id}");
            return schedule ?? new ScheduleDto();
        }
        public async Task AddScheduleAsync(ScheduleDto schedule)
        {
            await _httpClient.PostAsJsonAsync("api/schedules", schedule);
        }
        public async Task DeleteScheduleAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/schedules/{id}");
        }
        public async Task UpdateScheduleAsync(ScheduleDto schedule)
        {
            await _httpClient.PutAsJsonAsync("api/Schedules", schedule);
        }
    }
}
