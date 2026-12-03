using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNightPlannerLogic
{
    public class GameNightService
    {
        private readonly IGameNightRepository _gameNightRepository;

        public GameNightService(IGameNightRepository gameNightRepository)
        {
            _gameNightRepository = gameNightRepository;
        }

        public int CreateGameNight(GameNight gameNight, List<int> selectedGameIds)
        {
            if (gameNight.ProposalDeadline <= DateTime.Now || gameNight.VotingDeadline <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Game Night deadlines must be in the future.");
            }

            // Controleer of minimaal één game geselecteerd is.
            if (selectedGameIds == null || selectedGameIds.Count == 0)
            {
                throw new ArgumentException(
                    "At least one game must be selected.");
            }

            // Controleer of dezelfde game niet meerdere keren geselecteerd is.
            if (selectedGameIds.Distinct().Count() != selectedGameIds.Count)
            {
                throw new ArgumentException(
                    "A game cannot be selected more than once.");
            }

            if (!_gameNightRepository.IsUserMemberOfGroup(gameNight.OrganiserId, gameNight.GroupId))
            {
                throw new UnauthorizedAccessException("User is not a member of the group.");
            }
            return _gameNightRepository.Add(gameNight, selectedGameIds);
        }

        public List<GameNight> GetGameNightsForUser(int userId)
        {
            return _gameNightRepository.GetAllForUser(userId);
        }

        public GameNight? GetGameNightForUser(int gameNightId, int userId)
        {
            return _gameNightRepository.GetByIdForUser(gameNightId, userId);
        }

        public List<int> GetGameIdsForGameNight(int gameNightId)
        {
            return _gameNightRepository.GetGameIdsForGameNight(gameNightId);
        }
    }
}
