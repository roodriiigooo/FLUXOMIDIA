using MassTransit;
using MediaAsset.Application.Ports.Driven;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Messages;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Ingestion.Upload.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UploadController : ControllerBase
{
    private readonly IBus _bus;
    private readonly IMediaAssetRepository _mediaAssetRepository;
    private readonly ILogger<UploadController> _logger;

    public UploadController(IBus bus, IMediaAssetRepository mediaAssetRepository, ILogger<UploadController> logger)
    {
        _bus = bus;
        _mediaAssetRepository = mediaAssetRepository;
        _logger = logger;
    }

    // DTO atualizado para receber a lista de canais do frontend
    public record NotifyUploadRequest(string FileName, string StoragePath, List<string> DesiredChannels);

    [HttpPost("notify")]
    public async Task<IActionResult> Notify([FromBody] NotifyUploadRequest request)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Forbid("UserId inválido no token.");
        }

        _logger.LogInformation("Recebida notificação de upload para o arquivo: {FileName} do usuário {UserId}", request.FileName, userId);

        var mediaAsset = new MediaAsset.Domain.MediaAsset(userId, request.FileName, request.StoragePath);
        await _mediaAssetRepository.AddAsync(mediaAsset);
        _logger.LogInformation("MediaAsset persistido no banco com Id: {AssetId}", mediaAsset.Id);

        var newEvent = new NewMediaAssetReceivedEvent
        {
            AssetId = mediaAsset.Id,
            UserId = mediaAsset.UserId,
            OriginalFileName = mediaAsset.OriginalFileName,
            StoragePath = mediaAsset.StoragePath,
            DesiredChannels = request.DesiredChannels
        };

        await _bus.Publish(newEvent);
        _logger.LogInformation("Evento NewMediaAssetReceived publicado para o AssetId: {AssetId} com os canais: {Channels}", newEvent.AssetId, string.Join(", ", newEvent.DesiredChannels));

        return Accepted(new { mediaAsset.Id });
    }
}