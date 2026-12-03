// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Rulesets.Diva.Edit;

namespace osu.Game.Rulesets.Diva.Tests
{
    [TestFixture]
    public class DivaSkinTextureTemplateTests
    {
        [TestCase(DivaAction.Circle, "CircleStat")]
        [TestCase(DivaAction.Square, "SquareStat")]
        [TestCase(DivaAction.Cross, "CrossStat")]
        [TestCase(DivaAction.Triangle, "TriangleStat")]
        [TestCase(DivaAction.Right, "Doubles/CircleStat")]
        [TestCase(DivaAction.Left, "Doubles/SquareStat")]
        [TestCase(DivaAction.Down, "Doubles/CrossStat")]
        [TestCase(DivaAction.Up, "Doubles/TriangleStat")]
        public void TestTemplateTextureNamesMatchEmbeddedRulesetTextures(DivaAction action, string expectedName)
        {
            string textureName = DivaEditorNoteVisual.StatTextureName(action);

            Assert.That(textureName, Is.EqualTo(expectedName));

            using var resources = new DivaRuleset().CreateResourceStore();
            Assert.That(resources.Get($"Textures/{textureName}.png"), Is.Not.Null);
        }
    }
}
