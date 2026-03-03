using System.ComponentModel.DataAnnotations;

namespace kCollectMobileClient.Database.Entities;

// Definuje typy podporovaných multimediálních souborů
public enum MediaType
{
    Image,
    Audio,
    Video,
    Document,
    Other
}

public class MediaBinaryEntity
{
    // Vygeneruje primární klíč ve formátu UUID verze 7, což zajistí správné časové řazení
    public Guid Id { get; set; } = Guid.CreateVersion7();

    // Uchovává samotný obsah souboru v binární podobě
    public byte[] BinaryData { get; set; } = [];

    // Určuje kategorii uloženého obsahu pro jeho následnou správnou interpretaci
    public MediaType Type { get; set; }

    // Umožňuje připojit volitelný textový popis nebo poznámku k souboru
    public string? Note { get; set; }
}