using AutoMapper;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Requests;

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

        public async Task<IEnumerable<RequestDTO>> GetAllAsync()
        {
            var requests = await _repositoryCRUD.GetAllAsync();
            return _mapper.Map<IEnumerable<RequestDTO>>(requests);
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
    }
}