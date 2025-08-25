using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Meeting;

namespace SRPFIQ_ApplicationCore.Services.Meeting
{
    public class MeetingsService : IMeetingsService
    {
        private readonly IRepositoryCRUD<Meetings> _repositoryCRUD;
        private readonly IMapper _mapper;

        public MeetingsService(IRepositoryCRUD<Meetings> repositoryCRUD, IMapper mapper)
        {
            _repositoryCRUD = repositoryCRUD;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Meetings>> GetAllAsync()
        {
            var meetings = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<Meetings>>(meetings);
        }

        public async Task<IEnumerable<Meetings>> GetAllByIdRequestAsync(int idRequest)
        {
            var filteredMeetings = await _repositoryCRUD.GetByConditionAsync(m => m.IdRequest == idRequest);
            return filteredMeetings;
        }

        public async Task<Meetings?> GetByIdAsync(int id)
        {
            var meeting = await _repositoryCRUD.GetByIdAsync(id);
            return meeting == null ? null : _mapper.Map<Meetings>(meeting);
        }

        public async Task<Meetings> CreateAsync(Meetings dto)
        {
            var meeting = _mapper.Map<Meetings>(dto);
            meeting.CreatedDate = DateTime.UtcNow;
            meeting.LastModifiedDate = DateTime.UtcNow;

            await _repositoryCRUD.AddAsync(meeting);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<Meetings>(meeting);
        }

        public async Task<bool> UpdateAsync(int id, Meetings dto)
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
