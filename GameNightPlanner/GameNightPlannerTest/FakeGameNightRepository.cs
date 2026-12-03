using GameNightPlannerLogic;

namespace GameNightPlannerTest
{
    public class FakeGameNightRepository : IGameNightRepository
    {
        public bool IsMember { get; set; } = true;

        public GameNight? AddedGameNight { get; private set; }

        public List<int> AddedGameIds { get; private set; } = new();

        public List<GameNight> GameNightsToReturn { get; set; } = new();

        public GameNight? GameNightToReturn { get; set; }

        public List<int> GameIdsToReturn { get; set; } = new();

        public List<GameNight> GetAllForUser(int userId) => GameNightsToReturn;

        public GameNight? GetByIdForUser(int gameNightId, int userId) => GameNightToReturn;

        public List<int> GetGameIdsForGameNight(int gameNightId) => GameIdsToReturn;

        public bool IsUserMemberOfGroup(int userId, int groupId)
        {
            return IsMember;
        }

        public int Add(GameNight gameNight, List<int> gameIds)
        {
            AddedGameNight = gameNight;
            AddedGameIds = gameIds;

            return 10;
        }
    }
}