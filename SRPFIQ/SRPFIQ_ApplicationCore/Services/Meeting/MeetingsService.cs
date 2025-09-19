using AutoMapper;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.CreateMeetingsDTO;
using SRPFIQ_ApplicationCore.DTO.MeetingStats;
using SRPFIQ_ApplicationCore.DTO.UpdateMeetingsDTO;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Meeting;
using System.Linq;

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

        public async Task<IEnumerable<MeetingsDTO>> GetAllAsync()
        {
            var meetings = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<MeetingsDTO>>(meetings);
        }

        public async Task<IEnumerable<MeetingsDTO>> GetAllByIdRequestAsync(int idRequest, List<string> roles)
        {
            var filteredMeetings = await _repositoryCRUD.GetByConditionAsync(
                m => m.IdRequest == idRequest,
                m => m.User,
                m => m.User.UserRoles
            );
            var filtered = filteredMeetings;
            if (!roles.Contains("5"))
            {
                filtered = filteredMeetings
                    .Where(m => m.User.UserRoles.Any(ur => roles.Contains(ur.ID.ToString())));
            }

            return _mapper.Map<IEnumerable<MeetingsDTO>>(filtered ?? Enumerable.Empty<Meetings>());
        }

        public async Task<MeetingsStatsDTO> GetAllByIdRequestByRoleAsync(int idRequest, int role)
        {
            var filteredMeetings = (await _repositoryCRUD.GetByConditionAsync(
                m => m.IdRequest == idRequest,
                m => m.User,
                m => m.User.UserRoles
            )).ToList();

            var meetingsForRole = filteredMeetings.Where(meeting =>
            {
                var roleIds = meeting.User.UserRoles.Select(r => r.ID).ToList();

                if (roleIds.Contains(5))
                    return role == 5;

                if (roleIds.Contains(1))
                    return role == 1;

                if (roleIds.Contains(2))
                    return role == 2;

                return false;
            }).ToList();


            var stats = new MeetingsStatsDTO
            {
                IdRequest = idRequest,
                NbMeetings = meetingsForRole.Count(),
                NbTextos = meetingsForRole.Where(m => m.IdMeetingType == 2).Sum(m => m.Amount),
                NbDureeAppel = meetingsForRole.Where(m => m.IdMeetingType == 1).Sum(m => m.Amount),
                NbDureeRDV = meetingsForRole.Where(m => m.IdMeetingType == 3).Sum(m => m.Amount)
            };

            return stats;
        }

        public async Task<MeetingsDTO?> GetByIdAsync(int id)
        {
            var meeting = await _repositoryCRUD.GetByIdAsync(id);
            return meeting == null ? null : _mapper.Map<MeetingsDTO>(meeting);
        }

        public async Task<MeetingsDTO> CreateAsync(CreateMeetingsDTO dto)
        {
            var meeting = _mapper.Map<Meetings>(dto);
            await _repositoryCRUD.AddAsync(meeting);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<MeetingsDTO>(meeting);
        }

        public async Task<bool> UpdateAsync(int id, UpdateMeetingsDTO dto)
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
