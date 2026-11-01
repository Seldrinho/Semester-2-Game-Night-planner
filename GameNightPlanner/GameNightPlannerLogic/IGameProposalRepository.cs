using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNightPlannerLogic
{
    public interface IGameProposalRepository
    {
        void AddGameProposal(int gameNightId, int gameId);

        bool GameProposalExists(int gameNightId, int gameId);

    }
}
