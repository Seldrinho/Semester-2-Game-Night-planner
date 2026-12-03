using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameNightPlannerLogic
{
    public interface IGameNightRepository
    {
        bool IsUserMemberOfGroup(int userId, int groupId);

        int Add(GameNight gameNight, List<int> gameIds);

        List<GameNight> GetAllForUser(int userId);

        GameNight? GetByIdForUser(int gameNightId, int userId);

        List<int> GetGameIdsForGameNight(int gameNightId);
    }
}
