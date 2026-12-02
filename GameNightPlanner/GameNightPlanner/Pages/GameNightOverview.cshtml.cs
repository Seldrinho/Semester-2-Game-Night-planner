using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameNightPlannerLogic;

namespace GameNightPlannerUI.Pages
{
    public class GameNightOverviewModel : PageModel
    {
        private readonly GameNightService _gameNightService;
        public List<GameNight> GameNights { get; private set; } = new List<GameNight>();

        public GameNightOverviewModel(GameNightService gameNightService)
        {
            _gameNightService = gameNightService;
        }
        public void OnGet()
        {
            // TODO: Haal de Id van de ingelogde gebruiker op in plaats van een hardcoded waarde.
            int userId = 1;

            GameNights = _gameNightService.GetGameNightsForUser(userId);
        }
    }
}
