using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameNightPlannerLogic;

namespace GameNightPlannerUI.Pages
{
    public class GameNightDetailsModel : PageModel
    {
        private readonly GameNightService _gameNightService;
        private readonly GameService _gameService;

        public GameNight GameNight { get; private set; } = null!;
        public List<Game> Games { get; private set; } = new();

        public GameNightDetailsModel(GameNightService gameNightService, GameService gameService)
        {
            _gameNightService = gameNightService;
            _gameService = gameService;
        }

        public IActionResult OnGet(int id)
        {
            // TODO: Haal de Id van de ingelogde gebruiker op in plaats van een hardcoded waarde.
            int userId = 1;

            GameNight? gameNight = _gameNightService.GetGameNightForUser(id, userId);

            if (gameNight == null)
            {
                return NotFound();
            }

            GameNight = gameNight;

            List<int> gameIds = _gameNightService.GetGameIdsForGameNight(id);

            Games = _gameService.GetAllGames()
                .Where(game => gameIds.Contains(game.Id))
                .ToList();

            return Page();
        }
    }
}
