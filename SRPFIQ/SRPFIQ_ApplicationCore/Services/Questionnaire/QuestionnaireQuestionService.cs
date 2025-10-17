using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SRPFIQ_ApplicationCore.DTO.Questionnaire;
using SRPFIQ_ApplicationCore.Entites;
using SRPFIQ_ApplicationCore.Interfaces;
using SRPFIQ_ApplicationCore.Interfaces.Questionnaire;

namespace SRPFIQ_ApplicationCore.Services.Questionnaire
{
    public class QuestionnaireQuestionService : IQuestionnaireQuestionService
    {
        private readonly IRepositoryCRUD<QuestionnaireQuestions> _repositoryQuestion;
        private readonly IRepositoryCRUD<QuestionnaireAnswerResults> _repositoryAnswerResult;
        private readonly IRepositoryCRUD<QuestionnaireDataSources> _repositoryDataSource;
        private readonly IMapper _mapper;
        public QuestionnaireQuestionService(IRepositoryCRUD<QuestionnaireQuestions> repositoryQuestion, IRepositoryCRUD<QuestionnaireAnswerResults> questionnairesAnswerResultRepository, IMapper mapper)
        {
            _repositoryQuestion = repositoryQuestion;
            _mapper = mapper;
            _repositoryAnswerResult = questionnairesAnswerResultRepository;
        }

        public async Task<QuestionsDTO> CreateAsync(QuestionsDTO questionAjout)
        {
            // Récupérer toutes les questions du questionnaire
            var questions = await _repositoryQuestion.GetAllAsync();

            // Calculer l'ordre maximum pour ce questionnaire
            var maxOrder = questions
                .Where(q => q.IdQuestionnaire == questionAjout.IdQuestionnaire)
                .Max(q => (int?)q.Order) ?? 0;

            // Définir l'ordre automatiquement
            questionAjout.Order = maxOrder + 1;
            questionAjout.Active = true;
            var entity = _mapper.Map<QuestionnaireQuestions>(questionAjout);
            await _repositoryQuestion.AddAsync(entity);
            await _repositoryQuestion.SaveChangesAsync();

            return _mapper.Map<QuestionsDTO>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var hasAnswers = await _repositoryAnswerResult.Query()
                                            .AnyAsync(a => a.IdQuestion == id);

            if (hasAnswers) return false;

            var questionnaire = await _repositoryQuestion.GetByIdAsync(id);
            if (questionnaire == null) return false;

            _repositoryQuestion.DeleteAsync(questionnaire);
            await _repositoryQuestion.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<QuestionnaireDataSourceDTO>> GetActiveDataSourcesAsync()
        {
            var allSources = await _repositoryDataSource.GetAllAsync();
            // Filtre uniquement les actifs en mémoire
            var activeEntities = allSources.Where(ds => ds.Active);

            return _mapper.Map<IEnumerable<QuestionnaireDataSourceDTO>>(activeEntities);
        }

        public async Task<QuestionsDTO> GetByIdAsync(int id)
        {
            var entity = await _repositoryQuestion.GetByIdAsync(id);
            return _mapper.Map<QuestionsDTO>(entity);
        }

        public async Task<List<QuestionsDTO>> GetQuestionsByQuestionnaireIdAsync(int questionnaireId)
        {
            var questions = await _repositoryQuestion.GetAllAsync(q => q.Where(x => x.IdQuestionnaire == questionnaireId));

            var result = new List<QuestionsDTO>();

            foreach (var q in questions)
            {
                var dto = _mapper.Map<QuestionsDTO>(q);

                // Vérifie si des réponses existent pour cette question
                var hasAnswers = await _repositoryAnswerResult.ExistsAsync(a => a.IdQuestion == q.ID);
                dto.PeutEtreSupprime = !hasAnswers;

                result.Add(dto);
            }

            return result;
        }

        public async Task<bool> MoveDownAsync(int id)
        {
            var question = await _repositoryQuestion.GetByIdAsync(id);
            if (question == null) return false;

            // Récupérer la question suivante
            var next = await _repositoryQuestion.Query()
                .Where(q => q.IdQuestionnaire == question.IdQuestionnaire && q.Order > question.Order)
                .OrderBy(q => q.Order)
                .FirstOrDefaultAsync();

            if (next == null) return false;

            // Swap des ordres
            int temp = question.Order;
            question.Order = next.Order;
            next.Order = temp;

            await _repositoryQuestion.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MoveUpAsync(int id)
        {
            var question = await _repositoryQuestion.GetByIdAsync(id);
            if (question == null) return false;

            // Récupérer la question précédente dans le même questionnaire
            var prev = await _repositoryQuestion.Query()
                .Where(q => q.IdQuestionnaire == question.IdQuestionnaire && q.Order < question.Order)
                .OrderByDescending(q => q.Order)
                .FirstOrDefaultAsync();

            if (prev == null) return false;

            // Swap des ordres
            int temp = question.Order;
            question.Order = prev.Order;
            prev.Order = temp;

            await _repositoryQuestion.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(QuestionsDTO dto)
        {
            // Vérifier si la question existe
            var existing = await _repositoryQuestion.GetByIdAsync(dto.ID);
            if (existing == null) return false;

            // Mettre à jour les champs
            existing.Name = dto.Name;
            existing.Title = dto.Title;
            existing.ShortTitle = dto.ShortTitle;
            existing.Instructions = dto.Instructions;
            existing.IdMainDataType = dto.IdMainDataType.HasValue ? (int)dto.IdMainDataType.Value : existing.IdMainDataType;
            existing.IdMainDataSource = dto.IdMainDataSource;
            existing.IdSubDataType = (int?)dto.IdSubDataType;
            existing.IdSubDataSource = dto.IdSubDataSource;
            existing.Active = dto.Active;
            // Sauvegarder
            await _repositoryQuestion.UpdateAsync(existing);
            await _repositoryQuestion.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DesactiverQuestionAsync(int questionId)
        {
            if (questionId <= 0)
                throw new ArgumentException("L'ID de la question doit être valide.", nameof(questionId));

            var question = await _repositoryQuestion.GetByIdAsync(questionId);
            if (question == null)
                return false;

            question.Active = false;

            await _repositoryQuestion.UpdateAsync(question);
            await _repositoryQuestion.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ActiverQuestionAsync(int questionId)
        {
            if (questionId <= 0)
                throw new ArgumentException("L'ID de l'question doit être valide.", nameof(questionId));

            var question = await _repositoryQuestion.GetByIdAsync(questionId);
            if (question == null)
                return false;

            question.Active = true;

            await _repositoryQuestion.UpdateAsync(question);
            await _repositoryQuestion.SaveChangesAsync();

            return true;
        }

    }
}
