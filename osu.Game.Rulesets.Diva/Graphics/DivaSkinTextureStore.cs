// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Diva.Graphics
{
    /// <summary>
    ///     Loads DIVA-specific user textures before the existing ruleset and global texture stores.
    /// </summary>
    internal sealed class DivaSkinTextureStore : TextureStore
    {
        private const string diva_skins_path = "EzResources/Diva/Skins";

        private readonly TextureStore fallback;
        private readonly DivaSkinTextureTemplate template;

        public DivaSkinTextureStore(IRenderer renderer, IResourceStore<TextureUpload> skinTextureLoader, TextureStore fallback, DivaSkinTextureTemplate template)
            : base(renderer, skinTextureLoader)
        {
            this.fallback = fallback;
            this.template = template;
        }

        public static DivaSkinTextureStore CreateForStorage(GameHost host, Storage storage, TextureStore fallback)
        {
            var skinFiles = new StorageBackedResourceStore(storage.GetStorageForDirectory(diva_skins_path));
            var skinTextureLoader = host.CreateTextureLoaderStore(skinFiles);

            return new DivaSkinTextureStore(host.Renderer, skinTextureLoader, fallback, DivaSkinTextureTemplate.INSTANCE);
        }

        public override Texture? Get(string name, WrapMode wrapModeS, WrapMode wrapModeT)
        {
            if (template.TryGetSkinPath(name, out string path) && base.Get(path, wrapModeS, wrapModeT) is { } skinTexture)
                return skinTexture;

            return fallback.Get(name, wrapModeS, wrapModeT);
        }
    }
}
