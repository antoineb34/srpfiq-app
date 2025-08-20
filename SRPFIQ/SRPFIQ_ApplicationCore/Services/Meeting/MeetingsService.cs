using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Meeting;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPFIQ_ApplicationCore.Services.Meeting
{
    public class MeetingsService
    {
        private readonly IRepositoryCRUD<Meetings> _repositoryCRUD;
        private readonly IMapper _mapper;

        public MeetingsService(IRepositoryCRUD<Meetings> repositoryCRUD, IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MeetingsDTO>> GetAllAsync()
        {
            var meetings = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<MeetingsDTO>>(meetings);
        }

        public async Task<MeetingsDTO?> GetByIdAsync(int id)
        {
            var meeting = await _repositoryCRUD.GetByIdAsync(id);
            return meeting == null ? null : _mapper.Map<MeetingsDTO>(meeting);
        }

        public async Task<MeetingsDTO> CreateAsync(MeetingsDTO dto)
        {
            var meeting = _mapper.Map<Meetings>(dto);
            meeting.CreatedDate = DateTime.UtcNow;
            meeting.LastModifiedDate = DateTime.UtcNow;

            await _repositoryCRUD.AddAsync(meeting);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MeetingsDTO>(meeting);
        }

        public async Task<bool> UpdateAsync(int id, MeetingsDTO dto)
        {
            var meeting = await _repositoryCRUD.GetByIdAsync(id);
            if (meeting == null)
                return false;

            _mapper.Map(dto, meeting);
            meeting.LastModifiedDate = DateTime.UtcNow;

            await _repositoryCRUD.UpdateAsync(meeting);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var meeting = await _repositoryCRUD.GetByIdAsync(id);
            if (meeting == null)
                return false;

            await _repositoryCRUD.DeleteAsync(meeting);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
    }
}
