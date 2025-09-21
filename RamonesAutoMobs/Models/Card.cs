using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace RamonesAutoMobs.Models
{
    public enum Rarity
    {
        Common,
        Rare,
        SuperRare,
        UltraRare,
        Legendary
    }


    public class Card
    {
        [Key]
        public int Id { get; set; }


        [Required]
        [StringLength(100)]
        public string Name { get; set; }


        [Required]
        public Rarity Rarity { get; set; }


        // Url or path to character image. You can later implement file uploads.
        [Display(Name = "Character Image URL")]
        public string CharacterImageUrl { get; set; }


        // Alternate image(s) — JSON string or semicolon separated (simple approach)
        [Display(Name = "Alternate Images")]
        public string AlternateImages { get; set; }


        // Optional flavor text or description
        public string Description { get; set; }


        // Power level, stats, metadata
        public int Power { get; set; }


        // Example: element, card type, etc.
        public string CardType { get; set; }


        // Soft delete flag (optional)
        public bool IsDeleted { get; set; }


        // Tracking
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
