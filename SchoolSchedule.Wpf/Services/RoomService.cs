using SchoolSchedule.Wpf.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace SchoolSchedule.Wpf.Services
{
    public class RoomService
    {
        private readonly HttpClient _httpClient;
        public RoomService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<RoomDto>> GetAllRoomsAsync()
        {
            var rooms = await _httpClient.GetFromJsonAsync<List<RoomDto>>("api/rooms");
            return rooms ?? new List<RoomDto>();
        }    
        public async Task<RoomDto> GetRoomByIdAsync(int id)
        {
            var room = await _httpClient.GetFromJsonAsync<RoomDto>($"api/rooms/{id}");
            return room ?? new RoomDto();
        }
        public async Task AddRoomAsync(RoomDto room)
        {
            await _httpClient.PostAsJsonAsync("api/rooms", room);
        }
        public async Task DeleteRoomById(int id)
        {
            await _httpClient.DeleteAsync($"api/rooms/{id}");
        }
        public async Task UpdateRoomAsync(RoomDto room)
        {
            await _httpClient.PutAsJsonAsync("api/rooms", room);
        }

    }
}
