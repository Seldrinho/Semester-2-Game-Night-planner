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
    }
}
