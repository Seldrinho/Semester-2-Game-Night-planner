using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameNightPlannerLogic;

namespace GameNightPlannerTest
{
    public class FakeGameProposalRepository : IGameProposalRepository
    {
        public bool ProposalExists { get; set; }

        public List<(int GameNightId, int GameId)> AddedProposals { get; } = new();

        public void AddGameProposal(int gameNightId, int gameId)
        {
            AddedProposals.Add((gameNightId, gameId));
        }

        public bool GameProposalExists(int gameNightId, int gameId)
        {
            return AddedProposals.Contains((gameNightId, gameId));
        }
    }
}
