// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Textures;

namespace osu.Game.Rulesets.Diva.Graphics
{
    /// <summary>
    ///     Checks a ruleset texture store before a shared game texture store without taking ownership of the latter.
    /// </summary>
    internal sealed class DivaTextureFallbackStore : TextureStore
    {
        private readonly TextureStore rulesetTextures;
        private readonly TextureStore sharedTextures;

        public DivaTextureFallbackStore(IRenderer renderer, TextureStore rulesetTextures, TextureStore sharedTextures)
            : base(renderer)
        {
            this.rulesetTextures = rulesetTextures;
            this.sharedTextures = sharedTextures;
        }

        public override Texture? Get(string name, WrapMode wrapModeS, WrapMode wrapModeT)
            => rulesetTextures.Get(name, wrapModeS, wrapModeT) ?? sharedTextures.Get(name, wrapModeS, wrapModeT);

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
                rulesetTextures.Dispose();
        }
    }
}
