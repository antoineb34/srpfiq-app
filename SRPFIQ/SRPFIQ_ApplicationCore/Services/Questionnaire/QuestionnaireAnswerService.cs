using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO;
using SRPFIQ_ApplicationCore.DTO.Meetings;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.DTO.Requests;
using SRPFIQ_ApplicationCore.DTO.Users;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

namespace SRPFIQ_ApplicationCore.Services.Questionnaire
{
    public class QuestionnaireAnswerService : IQuestionnaireAnswerService
    {
        private readonly IRepositoryCRUD<QuestionnaireAnswers> _repositoryCRUD;
        private readonly IMapper _mapper;
        private readonly IRepositoryCRUD<QuestionnaireAnswerResults> _repositoryResults;
        private readonly IRepositoryCRUD<Questionnaires> _questionnaireService;
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _questions;
        private readonly IRepositoryCRUD<QuestionnaireDataSourceOptions> _questionsDataSourceOptions;
        private readonly IRepositoryCRUD<Request> _requestRepository;
        private readonly IRepositoryCRUD<User> _userRepository;
        private readonly IRepositoryCRUD<Meetings> _meeting;
        private readonly IRepositoryCRUD<UserRole> _roleRepository;
        public QuestionnaireAnswerService(IRepositoryCRUD<QuestionnaireAnswers> repository, IMapper mapper, IRepositoryCRUD<QuestionnaireAnswerResults> repositoryResults, IRepositoryCRUD<Questionnaires> questionnaireService, IRepositoryCRUD<QuestionnaireQuestions> questions, IRepositoryCRUD<QuestionnaireDataSourceOptions> questionsDataSourceOptions, IRepositoryCRUD<Request> request, IRepositoryCRUD<User> user, IRepositoryCRUD<Meetings> meeting, IRepositoryCRUD<UserRole> roleRepository)
        {
            _repositoryCRUD = repository;
            _mapper = mapper;
            _repositoryResults = repositoryResults;
            _questionnaireService = questionnaireService;
            _questions = questions;
            _questionsDataSourceOptions = questionsDataSourceOptions;
            _requestRepository = request;
            _userRepository = user;
            _meeting = meeting;
            _roleRepository = roleRepository;
        }
        public async Task<QuestionnaireAnswersDTO> CreateAsync(QuestionnaireAnswersDTO dto)
        {
            var questionnaireAnswer = _mapper.Map<QuestionnaireAnswers>(dto);
            await _repositoryCRUD.AddAsync(questionnaireAnswer);
            await _repositoryCRUD.SaveChangesAsync();

            return _mapper.Map<QuestionnaireAnswersDTO>(questionnaireAnswer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return false;

            await _repositoryCRUD.DeleteAsync(questionnaireAnswer);
            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAnswerResultAsync(int id)
        {
            var questionnaireAnswerResult = await _repositoryResults.GetByIdAsync(id);
            if (questionnaireAnswerResult == null)
                return false;

            await _repositoryResults.DeleteAsync(questionnaireAnswerResult);
            await _repositoryResults.SaveChangesAsync();

            return true;
        }

        public async Task<QuestionnaireAnswersDTO> GetByIdRequestAsync(int idRequest)
        {
            var filteredQuestionnaireAnswers = _repositoryCRUD.GetByCondition(m => m.IdRequest == idRequest);
            var firstFilteredQuestionnaireAnswers = filteredQuestionnaireAnswers.FirstOrDefault(); ;
            return _mapper.Map<QuestionnaireAnswersDTO>(firstFilteredQuestionnaireAnswers);
        }

        public async Task<QuestionnaireAnswersDTO?> GetByIdAsync(int id)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return null;

            return _mapper.Map<QuestionnaireAnswersDTO>(questionnaireAnswer);
        }

        public async Task<bool> UpdateAsync(int id, QuestionnaireAnswersDTO dto)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return false;

            _mapper.Map(dto, questionnaireAnswer);
            await _repositoryCRUD.UpdateAsync(questionnaireAnswer);

            await _repositoryCRUD.SaveChangesAsync();

            return true;
        }
        public async Task SavePageAsync(int questionnaireAnswerId, List<UserReponseDTO> responses)
        {
            foreach (var r in responses)
            {
                // CAS 1 — Plusieurs valeurs simples
                if (r.Values != null && r.Values.Any())
                {
                    foreach (var val in r.Values)
                    {
                        var existing = _repositoryResults
                            .GetByCondition(x => x.IdQuestionnaireAnswer == questionnaireAnswerId && x.IdQuestion == r.QuestionId && x.Value == val.Value)
                            .FirstOrDefault();

                        if (existing == null)
                        {
                            await _repositoryResults.AddAsync(new QuestionnaireAnswerResults
                            {
                                IdQuestionnaireAnswer = questionnaireAnswerId,
                                IdQuestion = r.QuestionId,
                                Value = val.Value
                            });
                        }
                    }
                }
                // CAS 2 — Réponse simple (texte, numérique, booléen, etc.)
                else if (!string.IsNullOrEmpty(r.Value))
                {
                    var existing = _repositoryResults
                        .GetByCondition(x => x.IdQuestionnaireAnswer == questionnaireAnswerId && x.IdQuestion == r.QuestionId && x.Value == r.Value)
                        .FirstOrDefault();

                    if (existing != null)
                    {
                        existing.Value = r.Value;
                        await _repositoryResults.UpdateAsync(existing);
                    }
                    else
                    {
                        await _repositoryResults.AddAsync(new QuestionnaireAnswerResults
                        {
                            IdQuestionnaireAnswer = questionnaireAnswerId,
                            IdQuestion = r.QuestionId,
                            Value = r.Value
                        });
                    }
                }
                // CAS 3 — Table composite (CompositeTable)
                else if (r.CompositeValues != null && r.CompositeValues.Any())
                {
                    // Ajouter les nouvelles valeurs composites
                    foreach (var composite in r.CompositeValues)
                    {
                        var compositeString = $"{composite.Value}|Nommé:{composite.Nomme}|Comblé:{composite.Comble}";

                        await _repositoryResults.AddAsync(new QuestionnaireAnswerResults
                        {
                            IdQuestionnaireAnswer = questionnaireAnswerId,
                            IdQuestion = r.QuestionId,
                            Value = compositeString
                        });
                    }
                }
            }

            await _repositoryResults.SaveChangesAsync();
        }


        public async Task SubmitAsync(int questionnaireAnswerId)
        {
            var qa = await _repositoryCRUD.GetByIdAsync(questionnaireAnswerId);
            if (qa == null) throw new Exception("Réponse non trouvée");

            qa.IdStatus = 2; // 2 = Terminé
            qa.LastModifiedDate = DateTime.Now;

            await _repositoryCRUD.UpdateAsync(qa);
            await _repositoryCRUD.SaveChangesAsync();
        }

        public async Task<List<UserReponseDTO>> GetAnswersAsync(int questionnaireAnswerId)
        {
            var answers = await _repositoryResults
                .GetByCondition(a => a.IdQuestionnaireAnswer == questionnaireAnswerId)
                .ToListAsync();

            var grouped = answers
                .GroupBy(a => a.IdQuestion)
                .Select(g =>
                {
                    var dto = new UserReponseDTO
                    {
                        QuestionId = g.Key,
                        Values = new List<AnswerValueDTO>(),
                        CompositeValues = new List<CompositeAnswerDTO>()
                    };

                    foreach (var answer in g)
                    {
                        var dataType = (MainDataType)answer.QuestionnairesQuestions.IdMainDataType;

                        // Cas normal (texte ou multi-select)
                        if (dataType == MainDataType.MultiSelectList || dataType == MainDataType.MultiTextFieldInt)
                        {
                            dto.Values.Add(new AnswerValueDTO
                            {
                                Id = answer.ID,
                                Value = answer.Value
                            });
                        }
                        // Cas CompositeTable
                        else if (dataType == MainDataType.CompositeTable)
                        {
                            var parts = answer.Value.Split('|');
                            var value = parts[0];
                            bool nomme = parts.Any(p => p.StartsWith("Nommé:") && p.EndsWith("True"));
                            bool comble = parts.Any(p => p.StartsWith("Comblé:") && p.EndsWith("True"));

                            var composite = dto.CompositeValues.FirstOrDefault(c => c.Value == value);
                            if (composite == null)
                            {
                                dto.CompositeValues.Add(new CompositeAnswerDTO
                                {
                                    Id = answer.ID,
                                    Value = value,
                                    Nomme = nomme,
                                    Comble = comble
                                });
                            }
                            else
                            {
                                composite.Nomme |= nomme;
                                composite.Comble |= comble;
                            }
                        }
                        // Cas simple
                        else
                        {
                            dto.Value = answer.Value;
                        }
                    }

                    return dto;
                })
                .ToList();

            return grouped;
        }

        public async Task<int> GetOrCreateQuestionnaireAnswerAsync(int questionnaireId, int requestId, int userId)
        {
            // Chercher une réponse existante non soumise (IdStatus = 1)
            var existing = _repositoryCRUD
                .GetByCondition(q => q.IdQuestionnaire == questionnaireId
                                  && q.IdRequest == requestId
                                  && q.IdUser == userId
                                  && q.IdStatus == 1)
                .FirstOrDefault();

            if (existing != null)
                return existing.ID;

            // Sinon en créer une nouvelle
            var qa = new QuestionnaireAnswers
            {
                IdQuestionnaire = questionnaireId,
                IdRequest = requestId,
                IdUser = userId,
                IdStatus = 1, // En cours
                CreatedDate = DateTime.UtcNow,
                LastModifiedDate = DateTime.UtcNow
            };

            await _repositoryCRUD.AddAsync(qa);
            await _repositoryCRUD.SaveChangesAsync();

            return qa.ID;
        }
        public async Task<QuestionnaireAnswersDTO?> GetByRequestAndQuestionnaireAsync(int requestId, int questionnaireId)
        {
            var entity = await _repositoryCRUD
                .GetByCondition(q => q.IdRequest == requestId && q.IdQuestionnaire == questionnaireId)
                .FirstOrDefaultAsync();

            return _mapper.Map<QuestionnaireAnswersDTO>(entity);
        }
        
        public async Task<QuestionnaireDTOWithAnswers> GetWithResultsAsync(int questionnaireAnswerId)
        {
            var questionnaireAnswer = await _repositoryCRUD.GetByIdAsync(questionnaireAnswerId);
            if (questionnaireAnswer == null) return null;

            // Charger le questionnaire avec ses questions
            var questionnaireDto = await GetByIdWithQuestionsAsync(questionnaireAnswer.IdQuestionnaire);
            var results = await GetAnswersAsync(questionnaireAnswerId);

            // Charger User
            var users = _userRepository
                .GetByCondition(u => u.Request.Any(r => r.ID == questionnaireAnswer.IdRequest))
                .Include(u => u.UserRoles)
                .ToList();

            // Charger Request
            var requestEntity = _requestRepository
                .GetByCondition(r => r.ID == questionnaireAnswer.IdRequest)
                .FirstOrDefault();
            
            var requestDto = requestEntity != null ? _mapper.Map<RequestDTO>(requestEntity) : null;
            // Construire la chaîne des noms "Julie Smith / Alicia Smith"
            var mamanRelaisNames = users
                .Where(u => u.UserRoles.Any(ur =>
                 ur.Active &&
                (ur.ID == 1 || ur.ID == 5)))
                .Select(u => $"{u.FirstName} {u.LastName}")
                .Distinct()
                .ToList();

            string mamanRelaisConcat = mamanRelaisNames.Any()
                ? string.Join(" / ", mamanRelaisNames)
                : "Aucune Maman-Relais assignée";

            // Statistiques Meeting pour la demande
            var meetingStats = new StatsMeetingDTO();

            if (requestEntity != null)
            {
                // Récupérer les Meeting liés à la demande
                var meetings = _meeting
                    .GetByCondition(m => m.IdRequest == questionnaireAnswer.IdRequest
                                         && m.User.UserRoles.Any(ur =>
                                             ur.Name == "Maman-Relais" || ur.Name == "Super Maman-Relais"))
                    .ToList();

                meetingStats.NbRencontres = meetings.Count(m => m.IdMeetingType == 3); //Rencontre
                meetingStats.NbTextos = meetings.Count(m => m.IdMeetingType == 2); //"Texto"
                meetingStats.TotalDureeMinutes = meetings.Sum(m => m.Amount);
            }
            return new QuestionnaireDTOWithAnswers
            {
                Questionnaire = questionnaireDto,
                QuestionnaireAnswer = questionnaireAnswer,
                Answers = results,
                Requests = requestDto,
                RequestFullName = questionnaireAnswer.Request?.FullName,
                MamanRelaisNames = mamanRelaisConcat,
                PeriodStart = requestDto?.ReceivedRequestAt,
                PeriodEnd = requestDto?.ClosedDate,
                MeetingStats = meetingStats
            };
        }

        public async Task<QuestionnaireDTO> GetByIdWithQuestionsAsync(int questionnaireId)
        {
            var questionnaire = await _questionnaireService.GetByIdAsync(questionnaireId);
            if (questionnaire == null) return null;

            var questions = _questions.GetByCondition(q => q.IdQuestionnaire == questionnaireId && q.Active);
            var questionsDto = _mapper.Map<List<QuestionsDTO>>(questions);

            var options = await _questionsDataSourceOptions.ListAsync();

            foreach (var questionDto in questionsDto)
            {
                // Filtrer en mémoire pour les options actives uniquement
                questionDto.Options = options.Where(o => o.IdQuestionnaireDataSource == questionDto.IdMainDataSource && o.Active).ToList();
            }

            var dto = _mapper.Map<QuestionnaireDTO>(questionnaire);
            dto.Questions = questionsDto;

            return dto;
        }
        public async Task UpdateCompositeAnswersAsync(CompositeAnswerDTO dto)
        {
            var entity = await _repositoryResults.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Value = $"{dto.Value}|Nommé:{dto.Nomme}|Comblé:{dto.Comble}";
            await _repositoryResults.UpdateAsync(entity);
            await _repositoryResults.SaveChangesAsync();
        }

        public async Task<CompositeAnswerDTO?> GetByIdResultAsync(int id)
        {
            var questionnaireAnswer = await _repositoryResults.GetByIdAsync(id);
            if (questionnaireAnswer == null)
                return null;

            return _mapper.Map<CompositeAnswerDTO>(questionnaireAnswer);
        }
    }
}