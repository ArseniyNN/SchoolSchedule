using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class ScheduleGeneratorService
    {
        private readonly HttpClient _httpClient;
        public ScheduleGeneratorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<LessonSlotDto>> GetScheduleGenerateAsync()
        {
            var response = await _httpClient.GetAsync("api/schedulesGenerator/generate");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(error);
            }
            var schceduleGenerate = await response.Content.ReadFromJsonAsync<List<LessonSlotDto>>();
            return schceduleGenerate ?? new List<LessonSlotDto>();
        }
    }
}
