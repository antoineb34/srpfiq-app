using SRPFIQ_MVC.Interfaces.Meeting;
using SRPFIQ_MVC.Models.Meeting;
using SRPFIQ_MVC.Models.Pagination;
using System.Text.Json;
using SRPFIQ_MVC.Interfaces;
using Microsoft.AspNetCore.Mvc;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;

namespace SRPFIQ_MVC.Services
{
    public class MeetingsService : IMeetingsService
    {
        private readonly IApiClientService _apiClient;

        public MeetingsService(IApiClientService apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<PaginatedViewModel<MeetingsViewModel>> GetAllAsync(int start = 0, int limit = 10)
        {
            var url = $"api/Meetings?start={start}&limit={limit}";

            var result = await _apiClient.GetAsync<PaginatedViewModel<MeetingsViewModel>>(url);

            if (result == null)
            {
                return new PaginatedViewModel<MeetingsViewModel>
                {
                    Items = [],
                    Start = start,
                    Limit = limit,
                    TotalCount = 0
                };
            }

            return result;
        }

        public async Task<List<MeetingsViewModel>> GetAllByIdRequestAsync(int idRequest, List<string> listeRoles, int start = 0, int limit = 10)
        {
            var roles = string.Join(",", listeRoles);
            var result = await _apiClient.GetAsync<List<MeetingsViewModel>>($"api/Meetings/byRequest/{idRequest}?roles={roles}&start={start}&limit={limit}");
            
            return result;
        }

        public async Task<RapportTempsViewModel> GetMeetingsByRoleAsync(int idRequest, int role)
        {
            var result = await _apiClient.GetAsync<RapportTempsViewModel>($"api/Meetings/byRequest/{idRequest}/byRole/{role}");

            return result;
        }

        public async Task<MeetingsViewModel?> GetByIdAsync(int id)
        {
            return await _apiClient.GetAsync<MeetingsViewModel>($"api/Meetings/{id}");
        }

        public async Task<MeetingsViewModel> CreateAsync(MeetingsViewModel meeting)
        {
            return await _apiClient.PostAsync<MeetingsViewModel, MeetingsViewModel>("api/Meetings", meeting);
        }

        public async Task<MeetingsViewModel> UpdateAsync(int id, MeetingsViewModel meeting)
        {
            return await _apiClient.PutAsync<MeetingsViewModel, MeetingsViewModel>($"api/Meetings/{id}", meeting);
        }

        public async Task DeleteAsync(int id)
        {
            await _apiClient.DeleteAsync($"api/meetings/{id}");
        }
    }
}

