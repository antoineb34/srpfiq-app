using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.CloseRequest;
using SRPFIQ_ApplicationCore.DTO.Pagination;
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

        public async Task<PaginatedResponse<RequestDTO>> GetAllAsync(string requestStatus, string sortBy, string sortDirection, string id, int start, int limit)
        {
            int userId = Int32.Parse(id);
            var query = await _repositoryCRUD.GetByConditionAsync(
                r => r.Users.Any(u => u.ID == userId),
                r => r.MaternalExperiences,
                r => r.QuestionnaireAnswers,
                r => r.Meetings
            );

            // 🔍 Ajout des filtres dynamiques
            if (requestStatus == "terminees")
            {
                DateTime seuil = DateTime.Now.AddMonths(-3);
                query = query.Where(r => r.ClosedDate != null && r.ClosedDate >= seuil);
            }
            else
            {
                query = query.Where(r => r.ClosedDate == null);
            }

            // 🔃 Tri dynamique côté SQL
            if (!string.IsNullOrEmpty(sortBy) && sortBy != "default")
            {
                switch (sortBy)
                {
                    case "MaternalExperiences":
                        query = sortDirection switch
                        {
                            "asc" => query
                                .OrderBy(r => !r.MaternalExperiences.Any() ? 0 :
                                              r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 2)
                                .ThenBy(r => r.MaternalExperiences
                                    .Select(m => m.BirthDate)
                                    .FirstOrDefault()),

                            "desc" => query
                                .OrderByDescending(r => !r.MaternalExperiences.Any() ? 2 :
                                                         r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 0)
                                .ThenByDescending(r => r.MaternalExperiences
                                    .Select(m => m.BirthDate)
                                    .FirstOrDefault()),

                            _ => query
                        };
                        break;

                    case "Evaluation":
                        query = sortDirection switch
                        {
                            "asc" => query.OrderBy(r => r.QuestionnaireAnswers
                                .Select(q => (int?)q.IdStatus)
                                .FirstOrDefault() ?? 0),

                            "desc" => query.OrderByDescending(r => r.QuestionnaireAnswers
                                .Select(q => (int?)q.IdStatus)
                                .FirstOrDefault() ?? 0),

                            _ => query
                        };
                        break;

                    case "LastMeeting":
                        query = query;
                        break;

                    case "Status":
                        query = sortDirection switch
                        {
                            "asc" => query.OrderBy(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 0 : 1),

                            "desc" => query.OrderByDescending(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 1 : 0),

                            _ => query
                        };
                        break;

                    default:
                        if (sortDirection == "asc")
                            query = query.OrderBy(e => EF.Property<object>(e, sortBy));
                        else if (sortDirection == "desc")
                            query = query.OrderByDescending(e => EF.Property<object>(e, sortBy));
                        break;
                }
            }

            var baseQuery = query
            .ProjectTo<RequestDTO>(_mapper.ConfigurationProvider);

            // Compte total (avant Skip/Take)
            var totalCount = await baseQuery.CountAsync();

            // Pagination
            var pagedItems = await baseQuery
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            if (sortBy == "LastMeeting")
            {
                pagedItems = sortDirection switch
                {
                    "asc" => pagedItems.OrderBy(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    "desc" => pagedItems.OrderByDescending(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    _ => pagedItems
                };
            }

            return new PaginatedResponse<RequestDTO>
            {
                Items = pagedItems,
                Start = start,
                Limit = limit,
                TotalCount = totalCount
            };
        }

        public async Task<PaginatedResponse<RequestDTO>> GetSearchAsync(string sortBy, string sortDirection, int start, int limit, Dictionary<string, string> search)
        {
            var query = await _repositoryCRUD.GetByConditionAsync(
               r => true,
               r => r.Users,
               r => r.MaternalExperiences,
               r => r.QuestionnaireAnswers,
               r => r.Meetings
           );
            

            // Appliquer les filtres dynamiques
            foreach (var item in search)
            {
                var value = item.Value;

                switch (item.Key)
                {
                    case "requestStatus" :
                        if (value == "terminees")
                        {
                            DateTime seuil = DateTime.Now.AddMonths(-3);
                            query = query.Where(r => r.ClosedDate != null && r.ClosedDate >= seuil);
                        }
                        else
                        {
                            query = query.Where(r => r.ClosedDate == null);
                        }
                        break;
                    case "evalStatus":
                        if (value == "0")
                            query = query.Where(r => !r.QuestionnaireAnswers.Any());
                        else
                            query = query.Where(r => r.QuestionnaireAnswers.Any(a => a.IdStatus.ToString() == value));
                        break;

                    case "MaternalExperiences":
                        if (value == "0")
                            query = query.Where(r => !r.MaternalExperiences.Any());
                        else if (value == "1")
                            query = query.Where(r => r.MaternalExperiences.Any(m => m.BirthDate == null));
                        else
                            query = query.Where(r => r.MaternalExperiences.Any(m => m.BirthDate != null));
                        break;

                    case "LastName":
                        query = query.Where(r => r.FullName.Contains(value));
                        break;

                    case "FirstName":
                        query = query.Where(r => r.FullName.Contains(value));
                        break;

                    case "FolioNumber":
                        query = query.Where(r => r.FolioNumber.Contains(value));
                        break;
                    case "UserId":
                        query = query.Where(r => r.Users.Any(u => u.ID.ToString() == value));
                        break;
                    default:
                        query = query.Where(r => EF.Property<string>(r, item.Key) == value);
                        break;
                }

            }

            // Tri dynamique côté SQL
            if (!string.IsNullOrEmpty(sortBy) && sortBy != "default")
            {
                switch (sortBy)
                {
                    case "MaternalExperiences":
                        query = sortDirection switch
                        {
                            "asc" => query
                                .OrderBy(r => !r.MaternalExperiences.Any() ? 0 :
                                                r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 2)
                                .ThenBy(r => r.MaternalExperiences
                                    .Select(m => m.BirthDate)
                                    .FirstOrDefault()),

                            "desc" => query
                                .OrderByDescending(r => !r.MaternalExperiences.Any() ? 2 :
                                                            r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 0)
                                .ThenByDescending(r => r.MaternalExperiences
                                    .Select(m => m.BirthDate)
                                    .FirstOrDefault()),

                            _ => query
                        };
                        break;

                    case "Evaluation":
                        query = sortDirection switch
                        {
                            "asc" => query.OrderBy(r => r.QuestionnaireAnswers
                                .Select(q => (int?)q.IdStatus)
                                .FirstOrDefault() ?? 0),

                            "desc" => query.OrderByDescending(r => r.QuestionnaireAnswers
                                .Select(q => (int?)q.IdStatus)
                                .FirstOrDefault() ?? 0),

                            _ => query
                        };
                        break;

                    case "LastMeeting":
                        query = query;
                        break;

                    case "Status":
                        query = sortDirection switch
                        {
                            "asc" => query.OrderBy(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 0 : 1),

                            "desc" => query.OrderByDescending(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 1 : 0),

                            _ => query
                        };
                        break;
                    case "UserId":
                        query = sortDirection switch
                        {
                            "asc" => query.OrderBy(r => r.Users.OrderBy(u => u.LastName).FirstOrDefault().LastName ?? ""),

                            "desc" => query.OrderByDescending(r => r.Users.OrderBy(u => u.LastName).FirstOrDefault().LastName ?? ""),

                            _ => query
                        };
                        break;
                    default:
                        if (sortDirection == "asc")
                            query = query.OrderBy(e => EF.Property<object>(e, sortBy));
                        else if (sortDirection == "desc")
                            query = query.OrderByDescending(e => EF.Property<object>(e, sortBy));
                        break;
                }
            }

            var baseQuery = query
            .ProjectTo<RequestDTO>(_mapper.ConfigurationProvider);

            // Compte total (avant Skip/Take)
            var totalCount = await baseQuery.CountAsync();

            // Pagination
            var pagedItems = await baseQuery
                .Skip(start)
                .Take(limit)
                .ToListAsync();

            if (sortBy == "LastMeeting")
            {
                pagedItems = sortDirection switch
                {
                    "asc" => pagedItems.OrderBy(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    "desc" => pagedItems.OrderByDescending(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    _ => pagedItems
                };
            }

            return new PaginatedResponse<RequestDTO>
            {
                Items = pagedItems,
                Start = start,
                Limit = limit,
                TotalCount = totalCount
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

        public async Task<bool>CloseRequestAsync(int id, CloseRequestDTO dto)
        {
            var request = await _repositoryCRUD.GetByIdAsync(id);
            if (request == null) return false;

            dto.ClosedDate = DateTime.Now;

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