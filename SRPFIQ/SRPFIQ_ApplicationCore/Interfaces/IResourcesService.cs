using SRPFIQ_ApplicationCore.DTO.Resources;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace SRPFIQ_ApplicationCore.Interfaces
{
    public interface IResourcesService
    {
        Task<ResourcesDTO?> GetByIdAsync(int id);
        Task<PaginatedResponse<ResourcesDTO>> GetAllAsync(int start = 0, int limit = 10);
        Task<PaginatedResponse<ResourcesDTO>> GetSearchAsync(int start, int limit, Dictionary<string, string[]> search = null);
        Task<PaginatedResponse<ResourcesDTO>> GetFilteredAsync(string? service, string? quartier, string? bus, int start, int limit);
        Task<ResourcesDTO> CreateAsync(ResourcesDTO dto);
        Task<bool> UpdateAsync(int id, ResourcesDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
