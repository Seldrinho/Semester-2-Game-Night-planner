using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNightPlannerLogic
{
    public class GameProposalService
    {
        private readonly IGameProposalRepository _gameProposalRepository;
        private readonly IGameNightRepository _gameNightRepository;

        public GameProposalService(IGameProposalRepository gameProposalRepository, IGameNightRepository gameNightRepository)
        {
            _gameProposalRepository = gameProposalRepository;
            _gameNightRepository = gameNightRepository;
        }

        public void AddGameProposals(int gameNightId, List<int> gameIds, int userId)
        {
            GameNight? gameNight = _gameNightRepository.GetByIdForUser(gameNightId, userId);

            if (gameNight == null)
            {
                throw new UnauthorizedAccessException("You do not have access to this game night.");
            }

            if (DateTime.Now > gameNight.ProposalDeadline)
            {
                throw new InvalidOperationException("The proposal deadline has passed.");
            }

            if (gameIds == null || gameIds.Count == 0)
            {
                throw new InvalidOperationException("Select at least one game.");
            }

            if (gameIds.Distinct().Count() != gameIds.Count)
            {
                throw new InvalidOperationException("A game cannot be selected more than once.");
            }

            // Validate all games before inserting any, so a failure doesn't leave a half-saved selection.
            foreach (int gameId in gameIds)
            {
                if (_gameProposalRepository.GameProposalExists(gameNightId, gameId))
                {
                    throw new InvalidOperationException("One of the selected games has already been proposed.");
                }
            }

            foreach (int gameId in gameIds)
            {
                _gameProposalRepository.AddGameProposal(gameNightId, gameId);
            }
        }
    }
}
