using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class CurriculumItemService
    {
        private readonly HttpClient _httpClient;
        public CurriculumItemService (HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<CurriculumItemDto>> GetAllCurriculumItemAsync()
        {
            var curriculumItems = await _httpClient.GetFromJsonAsync<List<CurriculumItemDto>>("api/currilicumitems");
            return curriculumItems ?? new List<CurriculumItemDto>();
        }
        public async Task<CurriculumItemDto> GetCurriculumItemById(int id)
        {
            var curriculumItem = await _httpClient.GetFromJsonAsync<CurriculumItemDto>($"api/currilicumitems/{id}");
            return curriculumItem ?? new CurriculumItemDto();
        }
        public async Task AddCurriculumItemAsync(CurriculumItemDto curriculumItem)
        {
            await _httpClient.PostAsJsonAsync("api/currilicumitems", curriculumItem);
        }
        public async Task AddGroupCurrilicumItemsAsync(List<CurriculumItemDto> currGroup)
        {
            await _httpClient.PostAsJsonAsync("api/currilicumitems/batch", currGroup);
        }
        public async Task DeleteCurriculumItemAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/currilicumitems/{id}");
        }
        public async Task UpdateCurriculumItemAsync(CurriculumItemDto curriculumItem)
        {
            await _httpClient.PutAsJsonAsync("api/currilicumitems", curriculumItem);
        }
    }
}
