// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Platform;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
#if DIVA_EZ2LAZER
using osu.Game.Beatmaps.Formats;
#endif
using osu.Game.Beatmaps.Legacy;
using osu.Game.Configuration;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Diva.Beatmaps;
using osu.Game.Rulesets.Diva.Configuration;
using osu.Game.Rulesets.Diva.Difficulty;
using osu.Game.Rulesets.Diva.Edit;
using osu.Game.Rulesets.Diva.Localization;
using osu.Game.Rulesets.Diva.Mods;
using osu.Game.Rulesets.Diva.Scoring;
using osu.Game.Rulesets.Diva.UI;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Osu.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osu.Game.Screens.Edit.Setup;
#if DIVA_EZ2LAZER
using osu.Game.Skinning;
using osu.Game.Storyboards;
#endif

namespace osu.Game.Rulesets.Diva
{
    public partial class DivaRuleset : Ruleset
    {
        public static readonly string SHORT_NAME = "diva";

        public override string Description => "osu!DIVA";

        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;

        public override string ShortName => SHORT_NAME;

        static DivaRuleset()
        {
            DivaBeatmapDecoder.Register();
        }

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods = null) => new DrawableDivaRuleset(this, beatmap, mods);

        public override ScoreProcessor CreateScoreProcessor() => new DivaScoreProcessor();

        public override HealthProcessor CreateHealthProcessor(double drainStartTime) => new DivaHealthProcessor(drainStartTime);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new DivaBeatmapConverter(beatmap, this);

        public override HitObjectComposer CreateHitObjectComposer() => new DivaHitObjectComposer(this);

        public override IBeatmapVerifier CreateBeatmapVerifier() => new DivaBeatmapVerifier();

        /// <summary>
        ///     The chart's own properties (difficulty slot, stars, minimum length, music style, preview picture)
        ///     live in the setup screen: they are set once per chart, next to the background / audio / video
        ///     pickers that already live there, not while arranging notes.
        /// </summary>
        public override IEnumerable<Drawable> CreateEditorSetupSections()
        {
            foreach (Drawable section in base.CreateEditorSetupSections())
            {
                yield return section;

                if (section is DifficultySection)
                    yield return new DivaSetupSection();
            }
        }

#if DIVA_EZ2LAZER
        public override IBeatmapEncoder CreateBeatmapEncoder(IBeatmap beatmap, ISkin? skin, Storyboard? storyboard)
            => new DivaBeatmapEncoder(beatmap, skin, storyboard);
#endif

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) => new DivaDifficultyCalculator(RulesetInfo, beatmap);

        public override PerformanceCalculator CreatePerformanceCalculator() => new DivaPerformanceCalculator();

        public override RulesetSettingsSubsection CreateSettings() => new DivaSettingsSubsection(this);

        public override IRulesetConfigManager CreateConfig(SettingsStore? settings) => new DivaRulesetConfigManager(settings, RulesetInfo);

        public override IEnumerable<Mod> ConvertFromLegacyMods(LegacyMods mods)
        {
            if (mods.HasFlag(LegacyMods.Nightcore))
                yield return new OsuModNightcore();
            else if (mods.HasFlag(LegacyMods.DoubleTime))
                yield return new OsuModDoubleTime();

            if (mods.HasFlag(LegacyMods.Perfect))
                yield return new OsuModPerfect();
            else if (mods.HasFlag(LegacyMods.SuddenDeath))
                yield return new OsuModSuddenDeath();

            if (mods.HasFlag(LegacyMods.Autopilot))
                yield return new OsuModAutopilot();

            if (mods.HasFlag(LegacyMods.Cinema))
                yield return new OsuModCinema();
            else if (mods.HasFlag(LegacyMods.Autoplay))
                yield return new OsuModAutoplay();

            if (mods.HasFlag(LegacyMods.Easy))
                yield return new OsuModEasy();

            if (mods.HasFlag(LegacyMods.Flashlight))
                yield return new OsuModFlashlight();

            if (mods.HasFlag(LegacyMods.HalfTime))
                yield return new OsuModHalfTime();

            if (mods.HasFlag(LegacyMods.HardRock))
                yield return new OsuModHardRock();

            if (mods.HasFlag(LegacyMods.Hidden))
                yield return new OsuModHidden();

            if (mods.HasFlag(LegacyMods.NoFail))
                yield return new OsuModNoFail();

            if (mods.HasFlag(LegacyMods.Relax))
                yield return new OsuModRelax();

            if (mods.HasFlag(LegacyMods.SpunOut))
                yield return new OsuModSpunOut();

            if (mods.HasFlag(LegacyMods.Target))
                yield return new OsuModTargetPractice();

            if (mods.HasFlag(LegacyMods.TouchDevice))
                yield return new OsuModTouchDevice();
        }

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            switch (type)
            {
                case ModType.Automation:
                    return new Mod[] { new DivaModAutoplay() };

                case ModType.DifficultyReduction:
                    return new Mod[]
                    {
                        new OsuModNoFail(),
                        new MultiMod(new OsuModHalfTime(), new OsuModDaycore())
                    };

                case ModType.DifficultyIncrease:
                    return new Mod[]
                    {
                        new OsuModSuddenDeath(),
                        new MultiMod(new OsuModDoubleTime(), new OsuModNightcore())
                    };

                case ModType.Conversion:
                    return new Mod[]
                    {
                        new OsuModDifficultyAdjust(),
                        new MultiMod(
                            new DivaModKey1(),
                            new DivaModKey2(),
                            new DivaModKey3(),
                            new DivaModKey4()
                        ),
                        new DivaModNoDoubles()
                    };

                default:
                    return Array.Empty<Mod>();
            }
        }

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0)
        {
            switch (variant)
            {
                default:
                    return
                    [
                        new KeyBinding(InputKey.A, DivaAction.Square),
                        new KeyBinding(InputKey.W, DivaAction.Triangle),
                        new KeyBinding(InputKey.S, DivaAction.Cross),
                        new KeyBinding(InputKey.D, DivaAction.Circle),

                        new KeyBinding(InputKey.Left, DivaAction.Left),
                        new KeyBinding(InputKey.Up, DivaAction.Up),
                        new KeyBinding(InputKey.Right, DivaAction.Right),
                        new KeyBinding(InputKey.Down, DivaAction.Down)
                    ];

                case EDITOR_VARIANT:
                    return
                    [
                        new KeyBinding(InputKey.Number2, DivaAction.EditorTapTool),
                        new KeyBinding(InputKey.Number3, DivaAction.EditorHoldTool),
                        new KeyBinding(InputKey.X, DivaAction.EditorToggleHoldTool),
                        new KeyBinding(InputKey.T, DivaAction.EditorToggleGridSnap),
                        new KeyBinding(InputKey.R, DivaAction.EditorToggleReplaceOnSameTime),
                        new KeyBinding(InputKey.W, DivaAction.EditorButtonUp),
                        new KeyBinding(InputKey.A, DivaAction.EditorButtonLeft),
                        new KeyBinding(InputKey.S, DivaAction.EditorButtonDown),
                        new KeyBinding(InputKey.D, DivaAction.EditorButtonRight),
                        new KeyBinding(InputKey.Number5, DivaAction.EditorToggleButtonFamily),
                        new KeyBinding(new KeyCombination(InputKey.Control, InputKey.Delete), DivaAction.EditorDeleteAtCurrentTime),

                        // The reference editor's F1–F4 name a face button, Alt+F1–F4 the matching arrow.
                        new KeyBinding(InputKey.F1, DivaAction.Circle),
                        new KeyBinding(InputKey.F2, DivaAction.Square),
                        new KeyBinding(InputKey.F3, DivaAction.Cross),
                        new KeyBinding(InputKey.F4, DivaAction.Triangle),
                        new KeyBinding(new KeyCombination(InputKey.Alt, InputKey.F1), DivaAction.Right),
                        new KeyBinding(new KeyCombination(InputKey.Alt, InputKey.F2), DivaAction.Left),
                        new KeyBinding(new KeyCombination(InputKey.Alt, InputKey.F3), DivaAction.Down),
                        new KeyBinding(new KeyCombination(InputKey.Alt, InputKey.F4), DivaAction.Up),
                    ];
            }
        }

        public override LocalisableString GetVariantName(int variant)
            => variant == EDITOR_VARIANT ? DivaStrings.EDITOR_VARIANT : base.GetVariantName(variant);

        public override IEnumerable<HitResult> GetValidHitResults()
        {
            return new[]
            {
                HitResult.Perfect,
                HitResult.Great,
                HitResult.Good,
                HitResult.Ok,
                HitResult.Meh,
                HitResult.Miss
            };
        }

        public override LocalisableString GetDisplayNameForHitResult(HitResult result)
        {
            return result switch
            {
                HitResult.Perfect => DivaStrings.JUDGEMENT_COOL,
                HitResult.Great => DivaStrings.JUDGEMENT_FINE,
                HitResult.Good => DivaStrings.JUDGEMENT_SAFE,
                HitResult.Ok => DivaStrings.JUDGEMENT_SAD,
                HitResult.Meh => DivaStrings.JUDGEMENT_WRONG,
                HitResult.Miss => DivaStrings.JUDGEMENT_WORST,
                _ => base.GetDisplayNameForHitResult(result)
            };
        }

        public override Drawable CreateIcon() => new DivaRulesetIcon(this);

        public partial class DivaRulesetIcon : Sprite
        {
            private readonly Ruleset ruleset;
            private TextureStore? textureStore;
            private IResourceStore<TextureUpload>? textureSource;

            public DivaRulesetIcon(Ruleset ruleset)
            {
                this.ruleset = ruleset;
            }

            [BackgroundDependencyLoader]
            private void load(TextureStore textures, GameHost host)
            {
                textureStore = textures;
                textureSource = host.CreateTextureLoaderStore(ruleset.CreateResourceStore());
                textures.AddTextureSource(textureSource);
                Texture = textures.Get("Textures/diva");
            }

            protected override void Dispose(bool isDisposing)
            {
                base.Dispose(isDisposing);

                if (!isDisposing || textureSource == null)
                    return;

                textureStore?.RemoveTextureStore(textureSource);
                textureSource.Dispose();
                textureSource = null;
            }
        }
    }
}
