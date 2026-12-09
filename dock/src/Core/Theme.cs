using System;

namespace Launcher.Core
{
    /// <summary>
    /// One colour set for the launcher's panels: the bar, the Control center cards, the volume pill and the number pad.
    /// Every panel picture is a white mask tinted at run time, so a palette is all a design needs; the geometry and the
    /// motion stay those of <see cref="Design"/> and <see cref="DockLayout"/>.
    /// </summary>
    internal sealed class Palette
    {
        public readonly string Id;
        /// <summary>The sheet behind the icons and rows (was <see cref="Design.ShellColor"/>).</summary>
        public readonly int Shell;
        /// <summary>The focus ring and the focus capsule (was <see cref="Design.RingColor"/>).</summary>
        public readonly int Ring;
        /// <summary>Progress and indicators: the volume level (was <see cref="Design.LightColor"/>).</summary>
        public readonly int Light;
        /// <summary>The glow of a pinned pill, and of every icon with Reduce motion (was <see cref="Design.GlowColor"/>).</summary>
        public readonly int Glow;
        /// <summary>The thin line around a sheet, and its opacity.</summary>
        public readonly int Border;
        public readonly float BorderAlpha;
        /// <summary>Text, glyphs and hairlines on the sheet.</summary>
        public readonly int Ink;
        /// <summary>Text and glyphs on the focus capsule.</summary>
        public readonly int FocusInk;
        /// <summary>True for a light sheet: the text on it gets no dark shadow, which would smudge dark ink.</summary>
        public readonly bool LightSheet;

        public Palette(string id, int shell, int ring, int light, int glow, int border, float borderAlpha, int ink, int focusInk, bool lightSheet)
        {
            Id = id; Shell = shell; Ring = ring; Light = light; Glow = glow; Border = border; BorderAlpha = borderAlpha;
            Ink = ink; FocusInk = focusInk; LightSheet = lightSheet;
        }
    }

    /// <summary>
    /// The launcher's designs (<c>--theme ID</c>, chosen in the dashboard's Launcher › Designs). "standard" is the Fumé look of
    /// <see cref="Design"/>, unchanged; the three vanilla designs are cream sheets with warm brown ink and a dark caramel focus;
    /// the three midcentury modern designs pair teak, mustard, teal and avocado; the three dark ones keep the screen dim, with
    /// off-white text instead of pure white.
    /// Every pair is chosen for contrast: ink on the sheet, the focus ink on the ring and the ring on the sheet are all at least 4.5:1.
    /// An unknown or missing id keeps the standard design.
    /// </summary>
    internal static class Theme
    {
        public static readonly Palette Standard = new Palette("standard",
            Design.ShellColor, Design.RingColor, Design.LightColor, Design.GlowColor,
            Design.ShellBorderColor, Design.ShellBorderAlpha, 0xFFFFFF, Design.ShellColor, false);

        /// <summary>Crème Brûlée: a cream sheet, a burnt-caramel focus with cream text on it, espresso ink.</summary>
        public static readonly Palette CremeBrulee = new Palette("creme-brulee",
            0xF7F1E8, 0x86603F, 0x86603F, 0xF3E6CF, 0xB88E68, 0.35f, 0x4A3B2E, 0xF7F1E8, true);

        /// <summary>Vanilla Latte: a latte sheet, a toffee focus with milk-white text on it, dark roast ink.</summary>
        public static readonly Palette VanillaLatte = new Palette("vanilla-latte",
            0xEADCC9, 0x735339, 0x735339, 0xF1E3CC, 0xFAF6EF, 0.55f, 0x3F3226, 0xFAF6EF, true);

        /// <summary>Pearl &amp; Ribbon: a pearl-white sheet, a bronze ribbon focus with pearl text on it, cocoa ink.</summary>
        public static readonly Palette PearlRibbon = new Palette("pearl-ribbon",
            0xFBF8F3, 0x8F6B4A, 0x8F6B4A, 0xF6ECE6, 0xC7A37F, 0.45f, 0x43362B, 0xFBF8F3, true);

        /// <summary>Teak &amp; Mustard (midcentury modern): a dark walnut sheet, a mustard focus, cream text.</summary>
        public static readonly Palette TeakMustard = new Palette("teak-mustard",
            0x3B2A1F, 0xE3A92B, 0xE3A92B, 0xF0C66B, 0xE3A92B, 0.30f, 0xF4E9D4, 0x2A1A10, false);

        /// <summary>Atomic Teal (midcentury modern): a cream sheet, a deep teal focus with cream text on it, charcoal text.</summary>
        public static readonly Palette AtomicTeal = new Palette("atomic-teal",
            0xF1E6D0, 0x1E6763, 0xD9622B, 0xCFE3DF, 0x1E6763, 0.30f, 0x26231F, 0xF1E6D0, true);

        /// <summary>Avocado Lounge (midcentury modern): an avocado sheet, an apricot focus, cream text.</summary>
        public static readonly Palette AvocadoLounge = new Palette("avocado-lounge",
            0x4F5B32, 0xF5B77A, 0xF5B77A, 0xF5D3A8, 0xF5B77A, 0.30f, 0xF4E9D4, 0x2A2A18, false);

        /// <summary>Midnight Plum (dark, easy on the eyes): an aubergine sheet, a dusty-rose focus, soft lilac-white text.</summary>
        public static readonly Palette MidnightPlum = new Palette("midnight-plum",
            0x231A26, 0xD49AA8, 0xD49AA8, 0xB9A3D0, 0xD49AA8, 0.25f, 0xE8DDE6, 0x231A26, false);

        /// <summary>Forest Velvet (dark, easy on the eyes): a deep forest sheet, a muted gold focus, soft sage-white text.</summary>
        public static readonly Palette ForestVelvet = new Palette("forest-velvet",
            0x16211C, 0xC8B27A, 0xC8B27A, 0xA9C4B0, 0xC8B27A, 0.25f, 0xDDE6DF, 0x16211C, false);

        /// <summary>Ember Night (dark, easy on the eyes): a warm charcoal sheet, a soft amber focus, warm off-white text.</summary>
        public static readonly Palette EmberNight = new Palette("ember-night",
            0x1E1A17, 0xE0A45E, 0xE0A45E, 0xE8C9A0, 0xE0A45E, 0.25f, 0xEDE3D7, 0x1E1A17, false);

        public static readonly Palette[] All = { Standard, CremeBrulee, VanillaLatte, PearlRibbon, TeakMustard, AtomicTeal, AvocadoLounge,
            MidnightPlum, ForestVelvet, EmberNight };

        public static Palette Current = Standard;

        /// <summary>The palette with this id; null for an unknown one.</summary>
        public static Palette Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (Palette p in All) if (string.Equals(p.Id, id, StringComparison.Ordinal)) return p;
            return null;
        }

        /// <summary>Uses the design with this id; false (and the standard design) for an unknown or missing one.</summary>
        public static bool Use(string id)
        {
            Palette p = Find(id);
            Current = p ?? Standard;
            return p != null;
        }

        public static int Shell { get { return Current.Shell; } }
        public static int Ring { get { return Current.Ring; } }
        public static int Light { get { return Current.Light; } }
        public static int Glow { get { return Current.Glow; } }
        public static int Border { get { return Current.Border; } }
        public static float BorderAlpha { get { return Current.BorderAlpha; } }
        public static int Ink { get { return Current.Ink; } }
        public static int FocusInk { get { return Current.FocusInk; } }
        public static bool LightSheet { get { return Current.LightSheet; } }
    }
}
