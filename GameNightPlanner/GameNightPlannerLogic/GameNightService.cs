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
        private readonly GameProposalService _gameProposalService;

        public GameNightService(IGameNightRepository gameNightRepository, GameProposalService gameProposalService)
        {
            _gameNightRepository = gameNightRepository;
            _gameProposalService = gameProposalService;
        }

        public int CreateGameNight(GameNight gameNight, List<int> selectedGameIds)
        {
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
            int gameNightId = _gameNightRepository.Add(gameNight);

            foreach (int gameId in selectedGameIds)
            {
                _gameProposalService.AddGameProposal(gameNightId, gameId);
            }
            return gameNightId;
        }

        
    }
}
