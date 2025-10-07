using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateRequestNote;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.RequestNote;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.UpdateRequestNote;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using System.Data;
using System.Linq;

namespace SRPFIQ_ApplicationCore.Services.Requests
{
    public class RequestNoteService : IRequestNoteService
    {
        private readonly IRepositoryCRUD<RequestNote> _repositoryCRUD;
        private readonly IMapper _mapper;

        public RequestNoteService(IRepositoryCRUD<RequestNote> repositoryCRUD, IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<RequestNoteDTO> CreateAsync(CreateRequestNoteDTO dto)
        {
            var note = _mapper.Map<RequestNote>(dto);
            await _repositoryCRUD.AddAsync(note);
            await _repositoryCRUD.SaveChangesAsync();
            return _mapper.Map<RequestNoteDTO>(note);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var note = await _repositoryCRUD.GetByIdAsync(id);
            if (note == null) return false;

            await _repositoryCRUD.DeleteAsync(note);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public async Task<PaginatedResponse<RequestNoteDTO>> GetAllAsync(int idRequest, List<string> roles, int start, int limit)
        {
            var filteredNotes = _repositoryCRUD.GetByCondition(
                m => m.IdRequest == idRequest,
                m => m.User,
                m => m.User.UserRoles
            );
            var filtered = filteredNotes;
            if (!roles.Contains("5"))
            {
                filtered = filteredNotes
                    .Where(m => m.User.UserRoles.Any(ur => roles.Contains(ur.ID.ToString())));
            }
            var paginatedItems = filtered
                .OrderBy(n => n.ID)
                .Skip(start)
                .Take(limit)
                .ToList();

            var dtos = _mapper.Map<List<RequestNoteDTO>>(paginatedItems);

            int totalCount = filtered.Count();

            return new PaginatedResponse<RequestNoteDTO>
            {
                Items = dtos,
                TotalCount = totalCount,
                Start = start,
                Limit = limit
            };
        }

        public async Task<int> GetCountAsync(int idRequest, List<string> roles)
        {
            var filteredNotes = _repositoryCRUD.GetByCondition(
                m => m.IdRequest == idRequest,
                m => m.User,
                m => m.User.UserRoles
            );

            var filtered = filteredNotes.Count();
            if (!roles.Contains("5"))
            {
                filtered = filteredNotes
                    .Where(m => m.User.UserRoles.Any(ur => roles.Contains(ur.ID.ToString()))).Count();
            }
            return filtered;
        }

        public async Task<RequestNoteDTO?> GetByIdAsync(int id)
        {
            var note = await _repositoryCRUD.GetByIdAsync(id);
            return note == null ? null : _mapper.Map<RequestNoteDTO>(note);
        }

        public async Task<bool> UpdateAsync(int id, UpdateRequestNoteDTO dto)
        {
            var note = await _repositoryCRUD.GetByIdAsync(id);
            if (note == null) return false;

            _mapper.Map(dto, note);
            await _repositoryCRUD.UpdateAsync(note);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }
    }
}

