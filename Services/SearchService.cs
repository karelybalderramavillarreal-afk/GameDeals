using GameDeals.Models;
using GameDeals.ViewModels;

namespace GameDeals.Services;

public class SearchService
{
    private readonly CheapSharkService _cheapSharkService;
    private readonly ILogger<SearchService> _logger;

    public SearchService(CheapSharkService cheapSharkService, ILogger<SearchService> logger)
    {
        _cheapSharkService = cheapSharkService;
        _logger = logger;
    }

    public async Task<SearchViewModel> SearchGamesAsync(string? title)
    {
        var viewModel = new SearchViewModel
        {
            Title = title?.Trim() ?? string.Empty
        };

        if (string.IsNullOrWhiteSpace(viewModel.Title))
        {
            return viewModel;
        }

        try
        {
            var gamesTask = _cheapSharkService.GetGamesByTitleAsync(viewModel.Title);
            var storesTask = _cheapSharkService.GetStoresAsync();

            await Task.WhenAll(gamesTask, storesTask);

            var games = await gamesTask;
            var storeNames = (await storesTask).ToDictionary(s => s.StoreId, s => s.StoreName);

            viewModel.Results = games
                .Select(game => MapGameToDealCard(game, storeNames))
                .Where(card => card.HasGameLink)
                .ToList();

            foreach (var card in viewModel.Results.Where(c => !c.HasDealLink || !c.CanAddToWishlist))
            {
                _logger.LogDebug(
                    "Tarjeta búsqueda incompleta: title={Title}, gameId={GameId}, dealId={DealId}, sale={SalePrice}, store={Store}",
                    card.Title,
                    card.GameId,
                    card.DealId,
                    card.RawSalePrice,
                    card.StoreName);
            }

            _logger.LogDebug(
                "Búsqueda '{Title}': {ResultCount} tarjetas generadas.",
                viewModel.Title,
                viewModel.Results.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar juegos con el término '{Title}'.", viewModel.Title);
            viewModel.ErrorMessage = "No se pudieron buscar juegos en este momento. Intenta de nuevo más tarde.";
        }

        return viewModel;
    }

    public async Task<GameDetailsViewModel> GetGameDetailsAsync(string gameId)
    {
        var viewModel = new GameDetailsViewModel();

        if (string.IsNullOrWhiteSpace(gameId))
        {
            viewModel.ErrorMessage = "No se especificó un juego válido.";
            return viewModel;
        }

        try
        {
            var gameTask = _cheapSharkService.GetGameByIdAsync(gameId.Trim());
            var storesTask = _cheapSharkService.GetStoresAsync();

            await Task.WhenAll(gameTask, storesTask);

            var game = await gameTask;
            if (game is null)
            {
                viewModel.ErrorMessage = "No se encontró el juego solicitado.";
                return viewModel;
            }

            var storeNames = (await storesTask).ToDictionary(s => s.StoreId, s => s.StoreName);
            var cheapestDeal = GetCheapestDeal(game);
            storeNames.TryGetValue(cheapestDeal?.StoreId ?? string.Empty, out var cheapestStore);

            viewModel.GameId = game.GameId;
            viewModel.Title = game.External;
            viewModel.ImageUrl = CheapSharkService.ResolveImageUrl(game.Thumb, game.SteamAppId);
            viewModel.CheapestPrice = FormatPrice(game.Cheapest ?? cheapestDeal?.GetResolvedSalePrice());
            viewModel.RawCheapestPrice = game.Cheapest ?? cheapestDeal?.GetResolvedSalePrice() ?? string.Empty;
            viewModel.CheapestStoreName = cheapestStore ?? "Mejor oferta";
            viewModel.Deals = game.Deals
                .OrderBy(deal => ParsePrice(deal.GetResolvedSalePrice()))
                .Select(deal => new GameDealViewModel
                {
                    StoreName = storeNames.GetValueOrDefault(deal.StoreId, "Tienda desconocida"),
                    NormalPrice = FormatPrice(deal.GetResolvedNormalPrice()),
                    SalePrice = FormatPrice(deal.GetResolvedSalePrice()),
                    Savings = FormatSavings(deal.Savings),
                    DealRedirectUrl = !string.IsNullOrWhiteSpace(deal.DealId)
                        ? CheapSharkService.GetDealRedirectUrl(deal.DealId)
                        : string.Empty
                })
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalles del juego '{GameId}'.", gameId);
            viewModel.ErrorMessage = "No se pudieron cargar los detalles del juego. Intenta de nuevo más tarde.";
        }

        return viewModel;
    }

    private static DealCardViewModel MapGameToDealCard(Game game, Dictionary<string, string> storeNames)
    {
        var deal = GetCheapestDeal(game);
        storeNames.TryGetValue(deal?.StoreId ?? string.Empty, out var storeName);

        var dealId = game.CheapestDealId ?? deal?.DealId ?? string.Empty;
        var rawSalePrice = game.Cheapest ?? deal?.GetResolvedSalePrice() ?? string.Empty;
        var rawNormalPrice = deal?.GetResolvedNormalPrice() ?? string.Empty;
        var rawSavings = deal?.Savings ?? string.Empty;

        return CheapSharkService.BuildDealCard(
            dealId: dealId,
            gameId: game.GameId,
            title: game.External,
            storeName: storeName ?? "Mejor oferta",
            rawSalePrice: rawSalePrice,
            rawNormalPrice: rawNormalPrice,
            rawSavings: rawSavings,
            thumb: game.Thumb,
            steamAppId: game.SteamAppId);
    }

    private static Deal? GetCheapestDeal(Game game)
    {
        if (game.Deals.Count == 0)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(game.CheapestDealId))
        {
            var matchingDeal = game.Deals.FirstOrDefault(d => d.DealId == game.CheapestDealId);
            if (matchingDeal is not null)
            {
                return matchingDeal;
            }
        }

        return game.Deals
            .OrderBy(deal => ParsePrice(deal.GetResolvedSalePrice()))
            .FirstOrDefault();
    }

    private static decimal ParsePrice(string? price)
    {
        return decimal.TryParse(price, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var value)
            ? value
            : decimal.MaxValue;
    }

    private static string FormatPrice(string? price)
    {
        if (string.IsNullOrWhiteSpace(price))
        {
            return "N/D";
        }

        if (decimal.TryParse(price, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return $"${value:F2}";
        }

        return $"${price}";
    }

    private static string FormatSavings(string? savings)
    {
        if (string.IsNullOrWhiteSpace(savings))
        {
            return "0%";
        }

        if (decimal.TryParse(savings, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return $"-{Math.Round(value)}%";
        }

        return savings;
    }
}
