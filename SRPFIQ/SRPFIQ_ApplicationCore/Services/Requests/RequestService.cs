using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.QuestionnaireAnswers;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using System.Net.NetworkInformation;

namespace SRPFIQ_ApplicationCore.Services.Requests
{
    public class RequestService : IRequestService
    {
        private readonly IRepositoryCRUD<Request> _repositoryCRUD;
        private readonly IMapper _mapper;

        public RequestService(IRepositoryCRUD<Request> repositoryCRUD, IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<RequestDTO> CreateAsync(RequestDTO dto)
        {
            var request = _mapper.Map<Request>(dto);
            await _repositoryCRUD.AddAsync(request);
            await _repositoryCRUD.SaveChangesAsync();
            return _mapper.Map<RequestDTO>(request);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _repositoryCRUD.GetByIdAsync(id);
            if (request == null) return false;

            await _repositoryCRUD.DeleteAsync(request);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<PaginatedResponse<RequestDTO>> GetAllAsync(int start, int limit)
        {
            var allItems = await _repositoryCRUD.GetByConditionAsync(
                r => true,
                r => r.MaternalExperiences,
                r => r.QuestionnaireAnswers,
                r => r.Meetings
            );

            var mappedItems = allItems.Select(item =>
            {
                var dto = _mapper.Map<RequestDTO>(item);
                dto.LastMeeting = item.Meetings?.Any() == true
                    ? item.Meetings.Max(m => (DateTime?)m.EventDate)
                    : null;
                dto.BirthDate = item.MaternalExperiences?.FirstOrDefault()?.BirthDate;
                dto.IdStatus = item.QuestionnaireAnswers?.FirstOrDefault()?.IdStatus;
                return dto;
            }).ToList();

            var pagedItems = mappedItems.Skip(start).Take(limit).ToList();

            return new PaginatedResponse<RequestDTO>
            {
                Items = pagedItems,
                Start = start,
                Limit = limit,
                TotalCount = mappedItems.Count
            };
        }

        public async Task<RequestDTO?> GetByIdAsync(int id)
        {
            var request = await _repositoryCRUD.GetByIdAsync(id);
            return request == null ? null : _mapper.Map<RequestDTO>(request);
        }

        public async Task<bool> UpdateAsync(int id, RequestDTO dto)
        {
            var request = await _repositoryCRUD.GetByIdAsync(id);
            if (request == null) return false;

            _mapper.Map(dto, request);
            await _repositoryCRUD.UpdateAsync(request);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public class PaginatedViewModel<T>
        {
            public IEnumerable<T> Items { get; set; }
            public int Start { get; set; }
            public int Limit { get; set; }
            public int TotalCount { get; set; }
        }
    }
}