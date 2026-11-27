using GameNightPlannerDal;
using GameNightPlannerLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GameNightPlanner.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly GameNightService _gameNightService;
        private readonly GameService _gameService;

        public IndexModel(ILogger<IndexModel> logger, GameNightService gameNightService, GameService gameService)
        {
            _logger = logger;
            _gameNightService = gameNightService;
            _gameService = gameService;
        }

        //TODO: Voeg betere validatie toe in de index zelf.
        [BindProperty]
        public string? Name { get; set; }

        [BindProperty]
        public string? Description { get; set; }

        [BindProperty]
        public DateTime ProposalDeadline { get; set; }

        [BindProperty]
        public DateTime VotingDeadline { get; set; }

        [BindProperty]
        public List<int> SelectedGameIds { get; set; } = new();

        public List<Game> SelectedGames { get; set; } = new();

        public void OnGet()
        {
            // Herstel de eerder ingevulde formuliergegevens.
            Name = HttpContext.Session.GetString("GameNightName");
            Description = HttpContext.Session.GetString("GameNightDescription");

            if (DateTime.TryParse(
                HttpContext.Session.GetString("ProposalDeadline"),
                out DateTime proposalDeadline))
            {
                ProposalDeadline = proposalDeadline;
            }

            if (DateTime.TryParse(
                HttpContext.Session.GetString("VotingDeadline"),
                out DateTime votingDeadline))
            {
                VotingDeadline = votingDeadline;
            }

            // Haal de geselecteerde game-ID's op.
            string? savedIds = HttpContext.Session.GetString("SelectedGameIds");

            if (!string.IsNullOrEmpty(savedIds))
            {
                SelectedGameIds =
                    JsonSerializer.Deserialize<List<int>>(savedIds) ?? new();
            }

            // Haal de bijbehorende games uit de database.
            List<Game> allGames = _gameService.GetAllGames();

            SelectedGames = allGames
                .Where(game => SelectedGameIds.Contains(game.Id))
                .ToList();
        }

        public IActionResult OnPostSelectGames()
        {
            // Bewaar de ingevulde gegevens tijdelijk.
            HttpContext.Session.SetString("GameNightName", Name ?? "");
            HttpContext.Session.SetString("GameNightDescription", Description ?? "");
            HttpContext.Session.SetString(
                "ProposalDeadline", ProposalDeadline.ToString("O"));
            HttpContext.Session.SetString(
                "VotingDeadline", VotingDeadline.ToString("O"));

            return RedirectToPage("/GameCatalogue");
        }

        //TODO: Laat de gebruiker weten dat de game night succesvol is aangemaakt.
        public void OnPost()
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            // TODO: Haal de Id van de ingelogde gebruiker op in plaats van een hardcoded waarde.
            // TODO: Haal de Id van de geselecteerde groep op in plaats van een hardcoded waarde.
            try
            {
                var gameNight = new GameNight(
                    Name,
                    Description,
                    ProposalDeadline,
                    VotingDeadline,
                    1, // Hardcoded for now
                    1  // Hardcoded for now
                );

                _gameNightService.CreateGameNight(gameNight, SelectedGameIds);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
    }
}