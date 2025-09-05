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

        public async Task<PaginatedResponse<RequestDTO>> GetAllAsync(string mode, string sortBy, string sortDirection, int start, int limit, Dictionary<string, string> search = null)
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

            // 🔍 Filtrage selon le mode
            DateTime seuil = DateTime.Now.AddMonths(-3);

            var filteredItems = mode switch
            {
                "terminees" => mappedItems
                    .Where(dto => dto.IdStatus == 2 && dto.ClosedDate <= seuil)
                    .ToList(),

                _ => mappedItems
                    .Where(dto => dto.IdStatus != 2)
                    .ToList()
            };

            var searchedItems = filteredItems;
            if (search != null)
            {
                foreach (var item in search)
                {
                    var key = item.Key;
                    var value = item.Value;

                    switch(key)
                    {
                        case "evalStatus":
                            key = "IdStatus";
                            break;
                        case "requestStatus":
                            key = "Status";
                            break;
                    }

                    searchedItems = filteredItems.Where(x =>
                    {
                        var prop = x.GetType().GetProperty(key);
                        if (prop == null) return false;

                        var propValue = prop.GetValue(x)?.ToString();

                        if (key == "lastName" || key == "firstName")
                        {
                            return propValue.Contains(value, StringComparison.InvariantCultureIgnoreCase);
                        }

                        // Cas spécifique : si valeur du filtre est "0", on veut que la propriété soit null
                        if (key == "IdStatus" || key == "MaternalExperiences" && value == "0")
                        {
                            return propValue == null;
                        }

                        return propValue?.ToLowerInvariant() == value.ToLowerInvariant();
                    })
                    .ToList(); 
                }
            }
                var sortedItems = searchedItems;
            // 🔃 Tri dynamique
            if (!string.IsNullOrEmpty(sortBy) && sortBy != "default")
            {
                switch (sortBy)
                {
                    case "MaternalExperiences":
                        sortedItems = sortDirection switch
                        {
                            "asc" => searchedItems
                                .OrderBy(x => {
                                    if (x.MaternalExperiences == null || !x.MaternalExperiences.Any())
                                        return 0;
                                    else if (x.BirthDate == null)
                                        return 1;
                                    else
                                        return 2;
                                })
                                .ThenBy(x => x.BirthDate)
                                .ToList(),

                            "desc" => searchedItems
                                .OrderBy(x => {
                                    if (x.MaternalExperiences == null || !x.MaternalExperiences.Any())
                                        return 2;
                                    else if (x.BirthDate == null)
                                        return 1;
                                    else
                                        return 0;
                                })
                                .ThenByDescending(x => x.BirthDate)
                                .ToList(),

                            _ => filteredItems
                        };
                        break;
                    case "Evaluation":
                        sortedItems = sortDirection switch
                        {
                            "asc" => filteredItems
                                .OrderBy(x => x.IdStatus == null ? 0 : x.IdStatus)
                                .ToList(),

                            "desc" => filteredItems
                                .OrderByDescending(x => x.IdStatus == null ? 0 : x.IdStatus)
                                .ToList(),

                            _ => filteredItems
                        };
                        break;

                    default:
                        var prop = typeof(RequestDTO).GetProperty(sortBy);
                        if (prop != null)
                        {
                            sortedItems = sortDirection switch
                            {
                                "asc" => filteredItems.OrderBy(x => prop.GetValue(x)).ToList(),
                                "desc" => filteredItems.OrderByDescending(x => prop.GetValue(x)).ToList(),
                                _ => filteredItems
                            };
                        }
                        break;
                }
            }

            var pagedItems = sortedItems.Skip(start).Take(limit).ToList();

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