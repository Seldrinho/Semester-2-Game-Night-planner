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

        public GameProposalService(IGameProposalRepository gameProposalRepository)
        {
            _gameProposalRepository = gameProposalRepository;
        }

        public void AddGameProposal(int gameNightId, int gameId)
        {
            if (_gameProposalRepository.GameProposalExists(gameNightId, gameId))
            {
                throw new InvalidOperationException("Game proposal already exists for this game night.");
            }
            _gameProposalRepository.AddGameProposal(gameNightId, gameId);
        }
    }
}
