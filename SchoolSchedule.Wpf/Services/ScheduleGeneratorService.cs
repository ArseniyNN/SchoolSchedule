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
            var schceduleGenerate = await _httpClient.GetFromJsonAsync<List<LessonSlotDto>>("api/schedulesGenerator/generate");
            return schceduleGenerate ?? new List<LessonSlotDto>();
        }
    }
}
