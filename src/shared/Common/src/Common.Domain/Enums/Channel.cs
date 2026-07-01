namespace Common.Domain.Enums;

// Este enum atua como um dicionário central de todos os canais de distribuição
// que nossa plataforma suporta.
// Usar um enum torna o código mais legível e menos propenso a erros de digitação.
public enum Channel
{
    // Canais de Vídeo
    YouTube,
    Vimeo,

    // Canais de Áudio/Podcast
    Spotify,
    Deezer,
    SoundCloud
}