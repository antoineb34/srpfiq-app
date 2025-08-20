using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Requests;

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

        public async Task<RequestNoteDTO> CreateAsync(RequestNoteDTO dto)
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

        public async Task<IEnumerable<RequestNoteDTO>> GetAllAsync()
        {
            var notes = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<RequestNoteDTO>>(notes);
        }

        public async Task<RequestNoteDTO?> GetByIdAsync(int id)
        {
            var note = await _repositoryCRUD.GetByIdAsync(id);
            return note == null ? null : _mapper.Map<RequestNoteDTO>(note);
        }

        public async Task<bool> UpdateAsync(int id, RequestNoteDTO dto)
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

