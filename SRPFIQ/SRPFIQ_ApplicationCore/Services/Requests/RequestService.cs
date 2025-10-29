using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.ChangeStatusRequest;
using SRPFIQ_ApplicationCore.DTO.Pagination;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Requests;
using System.Data;
using System.Linq.Expressions;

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

        public async Task<PaginatedResponse<RequestDTO>> GetAllAsync(string requestStatus, string sortBy, string sortDirection, string id, List<string> roles, int start, int limit)
        {
            int userId = Int32.Parse(id);

            var query = _repositoryCRUD.GetByCondition(
                r => r.Users.Any(u => u.ID == userId),
                r => r.MaternalExperiences,
                r => r.QuestionnaireAnswers,
                r => r.Meetings
            );

            DateTime seuil = DateTime.Now.AddMonths(-3);

            // Ajout des filtres dynamiques
            if (requestStatus == "terminees")
            {
               //récupération des dossiers terminés depuis moins de trois mois
                query = query.Where(r => r.ClosedDate != null && r.ClosedDate >= seuil);
            }
            else if(requestStatus == "default")
            {
                //récupération des dossiers en cours
                query = query.Where(r => r.ClosedDate == null);
            }
            else if(requestStatus == "toutes")
            {
                //récupération des dossiers en cours et terminés depuis moins de trois mois
                query = query.Where(r => (r.ClosedDate != null && r.ClosedDate >= seuil) || r.ClosedDate==null);
            }

            // Tri dynamique côté SQL
            if (!string.IsNullOrEmpty(sortBy) && sortBy != "default" && sortBy != "LastMeeting")
            {
                query = TrierQuery(query, sortDirection, sortBy);
            }

            //Pagination des résultats
            var baseQuery = query
            .ProjectTo<RequestDTO>(_mapper.ConfigurationProvider);

            // Compte total (avant Skip/Take)
            int totalCount = await baseQuery.CountAsync();
            List<RequestDTO> pagedItems = await PaginerQuery(baseQuery, sortDirection, sortBy, start, limit);

            return new PaginatedResponse<RequestDTO>
            {
                Items = pagedItems,
                Start = start,
                Limit = limit,
                TotalCount = totalCount
            };
        }

        public async Task<PaginatedResponse<RequestDTO>> GetSearchAsync(string sortBy, string sortDirection, int start, int limit, Dictionary<string, string[]> search)
        {
            var query = _repositoryCRUD.GetByCondition(
               r => true,
               r => r.Users,
               r => r.MaternalExperiences,
               r => r.QuestionnaireAnswers,
               r => r.Meetings
           );

            query = FiltrerRecherche(query, search);           

            // Tri dynamique côté SQL
            if (!string.IsNullOrEmpty(sortBy) && sortBy != "default" && sortBy != "LastMeeting")
            {
                query = TrierQuery(query, sortDirection, sortBy);
            }
            else if(sortBy == "default")
            {
                query = query.OrderBy(r => r.ID);
            }


            //pagination
            var baseQuery = query
            .ProjectTo<RequestDTO>(_mapper.ConfigurationProvider);

            // Compte total (avant Skip/Take)
            var totalCount = await baseQuery.CountAsync();

            List<RequestDTO> pagedItems = await PaginerQuery(baseQuery, sortDirection, sortBy, start, limit);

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

        public async Task<bool>ChangeStatusRequestAsync(int id, ChangeStatusRequestDTO dto)
        {
            var request = await _repositoryCRUD.GetByIdAsync(id);
            if (request == null) return false;

            _mapper.Map(dto, request);
            await _repositoryCRUD.UpdateAsync(request);
            await _repositoryCRUD.SaveChangesAsync();
            return true;
        }

        public IQueryable<Request> FiltrerRecherche(IQueryable<Request> query, Dictionary<string, string[]> search)
        {
            foreach (var item in search)
            {
                var value = item.Value;

                switch (item.Key)
                {
                    case "requestStatus":
                        DateTime seuil = DateTime.Now.AddMonths(-3);

                        if (value[0] == "terminees")
                        {
                            //récupération des dossiers terminés depuis moins de trois mois
                            query = query.Where(r => r.ClosedDate != null && r.ClosedDate >= seuil);
                        }
                        else if(value[0] == "default")
                        {
                            //récupération des dossiers en cours
                            query = query.Where(r => r.ClosedDate == null);
                        }
                        else if (value[0] == "toutes")
                        {
                            //récupération des dossiers en cours et terminés depuis moins de trois mois
                            query = query.Where(r => (r.ClosedDate != null && r.ClosedDate >= seuil) || r.ClosedDate == null);
                        }
                        break;

                    case "evalStatus":
                        //Récupère les dossiers dont le questionnaire d'autonomie est à faire (0), en cours (1) et/ou terminé (2).
                        query = query.Where(r =>
                            (value.Contains("0") && !r.QuestionnaireAnswers.Any()) ||
                            (value.Contains("1") && r.QuestionnaireAnswers.Any(m => m.IdStatus == 1)) ||
                            (value.Contains("2") && r.QuestionnaireAnswers.Any(m => m.IdStatus == 2))
                        );
                        break;

                    case "MaternalExperiences":
                        //Récupère les dossiers dont le vécu maternel est à faire (0), en cours (1) et/ou terminé (2).
                        query = query.Where(r =>
                            (value.Contains("0") && !r.MaternalExperiences.Any()) ||
                            (value.Contains("1") && r.MaternalExperiences.Any(m => m.BirthDate == null)) ||
                            (value.Contains("2") && r.MaternalExperiences.Any(m => m.BirthDate != null))
                        );
                        break;

                    case "LastName":
                        query = query.Where(r => r.FullName.Contains(value[0]));
                        break;

                    case "FirstName":
                        query = query.Where(r => r.FullName.Contains(value[0]));
                        break;

                    case "FolioNumber":
                        query = query.Where(r => r.FolioNumber.Contains(value[0]));
                        break;

                    case "UserId":
                        query = query.Where(r => r.Users.Any(u => u.ID.ToString() == value[0]));
                        break;

                    default:
                        query = query.Where(r => EF.Property<string>(r, item.Key) == value[0]);
                        break;
                }
            }
            return query;
        }

        public IQueryable<Request> TrierQuery(IQueryable<Request> query, string sortDirection, string sortBy)
        {
            switch (sortBy)
            {
                case "MaternalExperiences":
                    query = sortDirection switch
                    {
                        "asc" => query
                            .OrderBy(r => !r.MaternalExperiences.Any() ? 0 :
                                            r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 2),

                        "desc" => query
                            .OrderByDescending(r => !r.MaternalExperiences.Any() ? 0 :
                                                        r.MaternalExperiences.Any(m => m.BirthDate == null) ? 1 : 2),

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

                case "Status":
                    query = sortDirection switch
                    {
                        "asc" => query.OrderBy(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 0 : 1),

                        "desc" => query.OrderByDescending(r => string.IsNullOrEmpty(r.ClosedDate.ToString()) ? 0 : 1),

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
            return query;
        }
        public async Task<List<RequestDTO>> PaginerQuery(IQueryable<RequestDTO> baseQuery, string sortDirection, string sortBy, int start, int limit)
        {
            
            List<RequestDTO> pagedItems;
            if (sortBy == "default" )
            {
                pagedItems = await baseQuery
                    .OrderBy(r => r.ID)
                    .Skip(start)
                    .Take(limit)
                    .ToListAsync();
            }
            else if(sortBy != "LastMeeting")
            {
                pagedItems = await baseQuery
                    .Skip(start)
                    .Take(limit)
                    .ToListAsync();
            }
            else
            {
                var allItems = await baseQuery.ToListAsync();
                var sortedItems = sortDirection switch
                {
                    "asc" => allItems
                        .ToList()
                        .OrderBy(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    "desc" => allItems
                        .ToList()
                        .OrderByDescending(r => r.LastMeeting ?? DateTime.MinValue).ToList(),

                    _ => allItems.ToList()
                };

                pagedItems = sortedItems
                    .Skip(start)
                    .Take(limit)
                    .ToList();
            }

            return pagedItems;
        }

        public async Task<bool> IsRequestAssignedToUser(int requestId, int idUser)
        {
            var exists = await _repositoryCRUD.GetByCondition(r => r.ID == requestId && r.Users.Any(u => u.ID == idUser)).AnyAsync();

            return exists;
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