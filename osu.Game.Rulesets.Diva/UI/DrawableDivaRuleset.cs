// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input;
using osu.Framework.Platform;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Diva.Graphics;
using osu.Game.Input.Handlers;
using osu.Game.Replays;
using osu.Game.Rulesets.Diva.Beatmaps;
using osu.Game.Rulesets.Diva.Objects;
using osu.Game.Rulesets.Diva.Objects.Drawables;
using osu.Game.Rulesets.Diva.Replays;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.UI;
using osuTK;

namespace osu.Game.Rulesets.Diva.UI
{
    public partial class DrawableDivaRuleset : DrawableRuleset<DivaHitObject>
    {
        private DivaKiaiHUD kiaiHUD = null!;
        private DivaSkinTextureStore? skinTextureStore;
        private bool ownsSkinTextureStore;

        public DrawableDivaRuleset(DivaRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var rulesetDependencies = base.CreateChildDependencies(parent);
            var dependencies = new DependencyContainer(rulesetDependencies);

            skinTextureStore = parent.Get<DivaSkinTextureStore>();

            if (skinTextureStore == null)
            {
                skinTextureStore = DivaSkinTextureStore.CreateForStorage(parent.Get<GameHost>(), parent.Get<Storage>(), rulesetDependencies.Get<TextureStore>());
                ownsSkinTextureStore = true;
            }

            dependencies.CacheAs<DivaSkinTextureStore>(skinTextureStore);
            dependencies.CacheAs<TextureStore>(skinTextureStore);

            return dependencies;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            kiaiHUD = new DivaKiaiHUD();
            var kiaiIntervals = extractKiaiIntervals();
            kiaiHUD.SetKiaiIntervals(kiaiIntervals);
            Overlays.Add(kiaiHUD);
        }

        private List<(double StartTime, double EndTime)> extractKiaiIntervals()
        {
            var intervals = new List<(double, double)>();
            var effectPoints = Beatmap.ControlPointInfo.EffectPoints;

            for (int i = 0; i < effectPoints.Count; i++)
            {
                var effectPoint = effectPoints[i];

                if (effectPoint.KiaiMode)
                {
                    double startTime = effectPoint.Time;
                    double endTime = Beatmap.HitObjects.LastOrDefault()?.GetEndTime() ?? startTime;

                    // 查找下一个非Kiai效果点作为结束时间
                    for (int j = i + 1; j < effectPoints.Count; j++)
                    {
                        if (!effectPoints[j].KiaiMode)
                        {
                            endTime = effectPoints[j].Time;
                            break;
                        }
                    }

                    intervals.Add((startTime, endTime));
                }
            }

            return intervals;
        }

        public override PlayfieldAdjustmentContainer CreatePlayfieldAdjustmentContainer()
            => new DivaPlayfieldAdjustmentContainer(ResolveLogicalPlayfieldSize());

        protected Vector2 ResolveLogicalPlayfieldSize()
        {
            if (Beatmap is DivaBeatmap divaBeatmap)
                return divaBeatmap.LogicalPlayfieldSize;

            return DivaPlayfieldSize.Compute(Beatmap.HitObjects);
        }

        protected override Playfield CreatePlayfield() => new DivaPlayfield(ResolveLogicalPlayfieldSize());

        protected override ReplayInputHandler CreateReplayInputHandler(Replay replay) => new DivaFramedReplayInputHandler(replay);

        public override DrawableHitObject<DivaHitObject> CreateDrawableRepresentation(DivaHitObject h)
        {
            switch (h)
            {
                case DoublePressButton:
                    return new DrawableDivaDoubleHitObject(h);

                case DivaHoldHitObject hold:
                    return new DrawableDivaHoldHitObject(hold);

                default:
                    return new DrawableDivaHitObject(h);
            }
        }

        protected override PassThroughInputManager CreateInputManager() => new DivaInputManager(Ruleset.RulesetInfo);

        protected override void Dispose(bool isDisposing)
        {
            base.Dispose(isDisposing);

            if (isDisposing && ownsSkinTextureStore)
                skinTextureStore?.Dispose();
        }
    }
}
