using System.Collections.Generic;
using UnityEngine.Localization.Settings;

internal static class Loc
{
    private static readonly Dictionary<string, string> French = new Dictionary<string, string>()
    {
        { "No class", "Aucune classe" },
        { "Druid", "Druide" },
        { "Warrior", "Guerrier" },
        { "Scout", "Éclaireur" },
        { "Paladin", "Paladin" },
        { "Mage", "Mage" },
        { "Enchanter", "Enchanteur" },
        { "Soldier", "Soldat" },
        { "Witch", "Sorcière" },

        { "{0} to use", "{0} pour utiliser" },
        { "READY", "PRÊT" },
        { "{0:0}s remaining...", "{0:0}s restantes..." },
        { "Cooldown: {0:0}s", "Temps de recharge : {0:0}s" },
        { "Duration: {0}s", "Durée : {0}s" },
        { "Radius: {0}m", "Rayon : {0}m" },
        { "Size: x{0:0.##}", "Taille : x{0:0.##}" },

        { "No skill", "Aucune compétence" },

        { "Berserk", "Berserk" },
        { "Grow bigger, raise your strength to a minimum and never overcharge.", "Grandissez, portez votre force à un minimum et ne surchargez jamais." },
        { "Min. strength level: {0}", "Niveau de force min. : {0}" },

        { "Mini Runner", "Mini-coureur" },
        { "Infinite stamina, shrink and a minimum sprint speed.", "Endurance infinie, rétrécissement et vitesse de sprint minimale." },
        { "Min. speed level: {0}", "Niveau de vitesse min. : {0}" },

        { "Nature's Blessing", "Bénédiction de la nature" },
        { "Heals nearby allies.", "Soigne les alliés proches." },
        { "Total health: {0}", "Santé totale : {0}" },

        { "Raise Dead", "Réanimation" },
        { "Revive yourself or an ally.", "Ressuscitez-vous ou un allié." },
        { "Invincibility: {0}s", "Invincibilité : {0}s" },

        { "Predator Sense", "Sens du prédateur" },
        { "Marks all enemies and allies on the map.", "Marque tous les ennemis et alliés sur la carte." },

        { "Treasure Sense", "Sens du trésor" },
        { "Reveals valuables in your room.", "Révèle les objets de valeur de la pièce." },

        { "Divine Taunt", "Provocation divine" },
        { "Invulnerable, but enemies target you.", "Invulnérable, mais les ennemis vous ciblent." },

        { "Shockwave", "Onde de choc" },
        { "Stuns all nearby enemies.", "Étourdit tous les ennemis proches." },
        { "Stun duration: {0}s", "Durée d'étourdissement : {0}s" },

        { "Phantom", "Fantôme" },
        { "Invisible to enemies, with wings to fly.", "Invisible pour les ennemis, avec des ailes pour voler." },
        { "Wings level: {0}", "Niveau des ailes : {0}" },

        { "Reinforce", "Renfort" },
        { "Makes your held item unbreakable.", "Rend l'objet tenu incassable." },

        { "Transmutation", "Transmutation" },
        { "Sacrifice health to copy the valuable you're holding.", "Sacrifiez de la santé pour copier l'objet de valeur tenu." },
        { "Health cost: 1 per ${0}", "Coût en santé : 1 par {0} $" },

        { "Teleportation", "Téléportation" },
        { "Link two beacons that teleport everyone.", "Reliez deux balises qui téléportent tout le monde." },
        { "Place cooldown: {0:0}s", "Recharge de la pose : {0:0}s" },
        { "Place first beacon", "Poser la première balise" },
        { "Place second beacon", "Poser la seconde balise" },
        { "Remove beacons", "Retirer les balises" },

        { "Unlimited Charges", "Charges illimitées" },
        { "Items you hold use no battery.", "Les objets tenus ne consomment pas de batterie." },
        { "Bars: {0}", "Barres : {0}" },

        { "Kaboum", "Kaboum" },
        { "Launches a grenade volley. Hurts allies too.", "Lance une salve de grenades. Blesse aussi les alliés." },
        { "Grenades: {0}", "Grenades : {0}" },

        { "Rikiki", "Rikiki" },
        { "Halves the size of the valuable you're holding.", "Divise par deux la taille de l'objet de valeur tenu." },

        { "Doom", "Doom" },
        { "Launches a vortex that pulls everything in.", "Lance un vortex qui aspire tout." }
    };

    private static bool IsFrench
    {
        get
        {
            try
            {
                var locale = LocalizationSettings.SelectedLocale;

                return locale != null && locale.Identifier.Code.StartsWith("fr", System.StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    public static string Tr(string english)
    {
        if (string.IsNullOrEmpty(english) || !IsFrench)
            return english;

        string translated;

        return French.TryGetValue(english, out translated) ? translated : english;
    }

    public static string Format(string template, params object[] args)
    {
        return string.Format(Tr(template), args);
    }
}
