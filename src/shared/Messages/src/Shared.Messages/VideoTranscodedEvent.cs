namespace Shared.Messages;

// Este evento é publicado quando um vídeo específico foi transcodificado com sucesso.
// Ele é o gatilho para os canais de distribuição de vídeo.
public record VideoTranscodedEvent
{
    public required Guid AssetId { get; init; }
    public required Guid JobId { get; init; }
    public required string StoreId { get; init; }

    // Caminho para o arquivo de vídeo JÁ PROCESSADO
    public required string TranscodedFilePath { get; init; }
}