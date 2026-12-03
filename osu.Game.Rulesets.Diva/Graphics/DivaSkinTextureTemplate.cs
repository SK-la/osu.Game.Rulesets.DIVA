// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using osu.Framework.IO.Stores;

namespace osu.Game.Rulesets.Diva.Graphics
{
    /// <summary>
    ///     The canonical filenames used by DIVA textures. The embedded template is also the file-name reference
    ///     for custom assets placed under <c>EzResources/Diva/Skins</c>.
    /// </summary>
    internal sealed class DivaSkinTextureTemplate
    {
        private static readonly JsonSerializerOptions json_options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public static readonly DivaSkinTextureTemplate INSTANCE = load();

        private readonly TemplateData data;
        private readonly Dictionary<string, string> supportedTextures = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public string Hand => data.Hand;
        public string Flame => data.ProjectDiva.Flame;
        public string ParticleStar => data.ProjectDiva.ParticleStar;
        public string Particle5Star => data.ProjectDiva.Particle5Star;
        public string ParticleStar2 => data.ProjectDiva.ParticleStar2;
        public string Block => data.ProjectDiva.Block;

        private DivaSkinTextureTemplate(TemplateData data)
        {
            this.data = data;
            buildSupportedTextures();
        }

        public string NoteDirectory(bool isDirection, bool useXbox)
        {
            if (isDirection)
                return useXbox ? data.Notes.DirectionXboxDirectory : data.Notes.DirectionDirectory;

            return useXbox ? data.Notes.FaceXboxDirectory : data.Notes.FaceDirectory;
        }

        public string NoteStat(string directory, DivaAction action)
            => format(data.Notes.StatNameFormat, directory, action.ToString());

        public string NoteMove(string directory, DivaAction action)
            => format(data.Notes.MoveNameFormat, directory, action.ToString());

        public string HitExplosionFrame(DivaHitExplosionLayer layer, int frame)
        {
            HitExplosionTemplate template = getHitExplosionTemplate(layer);

            if (frame < 0 || frame >= template.FrameCount)
                throw new ArgumentOutOfRangeException(nameof(frame));

            return string.Format(CultureInfo.InvariantCulture, template.NameFormat, frame);
        }

        public int HitExplosionFrameCount(DivaHitExplosionLayer layer)
            => getHitExplosionTemplate(layer).FrameCount;

        public bool TryGetSkinPath(string? textureName, out string path)
        {
            if (!string.IsNullOrEmpty(textureName) && supportedTextures.TryGetValue(textureName, out string? resolvedPath))
            {
                path = resolvedPath;
                return true;
            }

            path = string.Empty;
            return false;
        }

        private void buildSupportedTextures()
        {
            string[] noteDirectories =
            [
                NoteDirectory(isDirection: false, useXbox: false),
                NoteDirectory(isDirection: false, useXbox: true),
                NoteDirectory(isDirection: true, useXbox: false),
                NoteDirectory(isDirection: true, useXbox: true)
            ];

            foreach (string directory in noteDirectories)

                foreach (string stem in data.Notes.ActionNames)
                {
                    addSupportedTexture(format(data.Notes.StatNameFormat, directory, stem));
                    addSupportedTexture(format(data.Notes.MoveNameFormat, directory, stem));
                }

            addSupportedTexture(Hand);

            foreach (DivaHitExplosionLayer layer in Enum.GetValues<DivaHitExplosionLayer>())
            {
                HitExplosionTemplate template = getHitExplosionTemplate(layer);

                for (int i = 0; i < template.FrameCount; i++)
                    addSupportedTexture(string.Format(CultureInfo.InvariantCulture, template.NameFormat, i));
            }

            addSupportedTexture(Flame);
            addSupportedTexture(ParticleStar);
            addSupportedTexture(Particle5Star);
            addSupportedTexture(ParticleStar2);
            addSupportedTexture(Block);
        }

        private void addSupportedTexture(string textureName)
        {
            if (string.IsNullOrWhiteSpace(textureName) || textureName.StartsWith('/') || textureName.Contains('\\') || textureName.Contains("..", StringComparison.Ordinal))
                throw new InvalidOperationException($"Invalid texture name in the DIVA skin template: {textureName}");

            if (!supportedTextures.TryAdd(textureName, textureName))
                throw new InvalidOperationException($"Duplicate texture name in the DIVA skin template: {textureName}");
        }

        private HitExplosionTemplate getHitExplosionTemplate(DivaHitExplosionLayer layer)
            => layer switch
            {
                DivaHitExplosionLayer.Normal => data.HitExplosion.Normal,
                DivaHitExplosionLayer.Great => data.HitExplosion.Great,
                DivaHitExplosionLayer.Perfect => data.HitExplosion.Perfect,
                _ => throw new ArgumentOutOfRangeException(nameof(layer))
            };

        private static string format(string nameFormat, string directory, string action)
            => string.Format(CultureInfo.InvariantCulture, nameFormat, directory, action);

        private static DivaSkinTextureTemplate load()
        {
            using var resources = new NamespacedResourceStore<byte[]>(new DllResourceStore(typeof(DivaSkinTextureTemplate).Assembly), "Resources");

            byte[] bytes = resources.Get("DivaSkinTextureTemplate.json")
                           ?? throw new InvalidOperationException("The embedded DIVA skin texture template could not be found.");

            TemplateData data = JsonSerializer.Deserialize<TemplateData>(bytes, json_options)
                                ?? throw new InvalidOperationException("The embedded DIVA skin texture template is invalid.");

            return new DivaSkinTextureTemplate(data);
        }

        private sealed class TemplateData
        {
            public NoteTemplate Notes { get; set; } = null!;
            public string Hand { get; set; } = null!;
            public HitExplosionTemplates HitExplosion { get; set; } = null!;
            public ProjectDivaTemplates ProjectDiva { get; set; } = null!;
        }

        private sealed class NoteTemplate
        {
            public string FaceDirectory { get; set; } = null!;
            public string FaceXboxDirectory { get; set; } = null!;
            public string DirectionDirectory { get; set; } = null!;
            public string DirectionXboxDirectory { get; set; } = null!;
            public string[] ActionNames { get; set; } = null!;
            public string StatNameFormat { get; set; } = null!;
            public string MoveNameFormat { get; set; } = null!;
        }

        private sealed class HitExplosionTemplates
        {
            public HitExplosionTemplate Normal { get; set; } = null!;
            public HitExplosionTemplate Great { get; set; } = null!;
            public HitExplosionTemplate Perfect { get; set; } = null!;
        }

        private sealed class HitExplosionTemplate
        {
            public string NameFormat { get; set; } = null!;
            public int FrameCount { get; set; }
        }

        private sealed class ProjectDivaTemplates
        {
            public string Flame { get; set; } = null!;
            public string ParticleStar { get; set; } = null!;
            public string Particle5Star { get; set; } = null!;
            public string ParticleStar2 { get; set; } = null!;
            public string Block { get; set; } = null!;
        }
    }

    internal enum DivaHitExplosionLayer
    {
        Normal,
        Great,
        Perfect
    }
}
