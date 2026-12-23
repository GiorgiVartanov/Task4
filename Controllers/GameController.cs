using Microsoft.AspNetCore.Mvc;
using Task4.Constants;
using Task4.Models.Requests;
using Task4.Models.Responses;
using Task4.Services.FairPlay;
using Task4.Services.Helper;
using Task4.Services.MoveList;
using Task4.Services.Rules;

namespace Task4.Controllers;

[Route("api/game")]
public sealed class GameController(
    ILogger<GameController> logger,
    IMoveListValidator validator,
    IMoveListService moveListService,
    IGameRulesService rules,
    IFairRoundService fairRounds,
    IMoveHelperService helper,
    IHelperRequestLimiter limiter) : Controller
{
    [HttpGet("/Game")]
    public IActionResult Index()
    {
        ViewData["WideLayout"] = true;

        return View();
    }

    [HttpPost("start-round")]
    public IActionResult StartRound([FromBody] MoveTitlesRequest request)
    {
        if (validator.Validate(request.MoveTitles) is { } error) return BadRequest(new ErrorResponse(error));

        return new JsonResult(fairRounds.Start(request.MoveTitles!));
    }

    [HttpPost("reveal-round")]
    public IActionResult RevealRound([FromBody] RevealRoundRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RoundId)) return NotFound(new ErrorResponse("Round not found or expired."));

        try
        {
            var result = fairRounds.Reveal(request.RoundId, request.PlayerMoveIndex);

            if (result is null) return NotFound(new ErrorResponse("Round not found or expired."));

            return new JsonResult(result);
        }
        catch (ArgumentOutOfRangeException)
        {
            return BadRequest(new ErrorResponse("Player move index is out of range."));
        }
    }

    [HttpPost("add-moves")]
    public IActionResult AddMoves([FromBody] MoveTitlesRequest request)
    {
        var titles = request.MoveTitles;

        if (titles is null || titles.Any(string.IsNullOrWhiteSpace)) return BadRequest(new ErrorResponse("Move titles cannot be empty."));

        if (titles.Any(title => title.Trim().Length > GameConstants.MoveTitleMaxLength))
        {
            return BadRequest(
                new ErrorResponse(
                    $"Move titles must be at most {GameConstants.MoveTitleMaxLength} characters."));
        }

        if (titles.Select(title => title.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != titles.Count)
        {
            return BadRequest(new ErrorResponse("Move titles must be unique."));
        }

        return new JsonResult(new MoveTitlesResponse(moveListService.AddPair(titles)));
    }

    [HttpPost("remove-moves")]
    public IActionResult RemoveMoves([FromBody] RemoveMovesRequest request)
    {
        if (validator.Validate(request.MoveTitles) is { } error) return BadRequest(new ErrorResponse(error));

        var result = moveListService.RemovePair(request.MoveTitles!, request.MoveIndex);

        if (result is null)
        {
            return BadRequest(
                new ErrorResponse("Cannot remove a pair at this index or below 3 moves."));
        }

        return new JsonResult(new MoveTitlesResponse(result));
    }

    [HttpPost("move-rules")]
    public IActionResult MoveRules([FromBody] MoveTitlesRequest request)
    {
        if (validator.Validate(request.MoveTitles) is { } error) return BadRequest(new ErrorResponse(error));

        var results = Enumerable.Range(0, request.MoveTitles!.Count)
            .Select(index => rules.GetBeatenTitles(index, request.MoveTitles))
            .ToArray();

        return new JsonResult(new MoveRulesResponse(results));
    }

    [HttpPost("ask-helper")]
    public async Task<IActionResult> AskHelper(
        [FromBody] AskHelperRequest request,
        CancellationToken cancellationToken)
    {
        var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        if (!limiter.TryAcquire(remoteIp))
        {
            return StatusCode(
                429,
                new ErrorResponse("Please wait a minute before asking more questions."));
        }

        if (string.IsNullOrWhiteSpace(request.Question) ||
            request.Question.Length > HelperConstants.QuestionMaxLength)
            return BadRequest(new ErrorResponse("Question must contain 1 to 500 characters."));

        if (validator.Validate(request.MoveTitles) is { } error) return BadRequest(new ErrorResponse(error));

        if (request.PlayerScore < 0 || request.ComputerScore < 0)
        {
            return BadRequest(new ErrorResponse("Scores cannot be negative."));
        }

        var history = request.ConversationHistory ?? [];

        if (history.Count > HelperConstants.HistoryMaxMessages ||
            history.Any(message =>
                message is null ||
                message.Role is not ("user" or "assistant") ||
                message.Content is null ||
                message.Content.Length > HelperConstants.HistoryMessageMaxLength))
            return BadRequest(new ErrorResponse("Conversation history is invalid."));

        var recentRounds = request.RecentRounds ?? [];

        if (recentRounds.Count > HelperConstants.RecentRoundHistoryMaxCount ||
            recentRounds.Any(round =>
                round is null ||
                string.IsNullOrWhiteSpace(round.PlayerMoveTitle) ||
                string.IsNullOrWhiteSpace(round.ComputerMoveTitle) ||
                round.PlayerMoveTitle.Length > GameConstants.MoveTitleMaxLength ||
                round.ComputerMoveTitle.Length > GameConstants.MoveTitleMaxLength ||
                !Enum.IsDefined(round.Outcome)))
        {
            return BadRequest(new ErrorResponse("Recent round context is invalid."));
        }

        try
        {
            var answer = await helper.AskAsync(
                request.Question,
                request.MoveTitles!,
                request.PlayerScore,
                request.ComputerScore,
                recentRounds,
                history,
                cancellationToken);

            logger.LogInformation("AI helper question: {Question}", request.Question);
            logger.LogInformation("AI helper answer: {Answer}", answer);

            return new JsonResult(new AskHelperResponse(answer));
        }
        catch (InvalidOperationException)
        {
            return StatusCode(
                503,
                new ErrorResponse(
                    "The helper is not configured yet. Add GROQ_API_KEY to the server environment."));
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                502,
                new ErrorResponse("The helper service is temporarily unavailable."));
        }
        catch (TaskCanceledException)
        {
            return StatusCode(
                502,
                new ErrorResponse("The helper service timed out."));
        }
    }
}
