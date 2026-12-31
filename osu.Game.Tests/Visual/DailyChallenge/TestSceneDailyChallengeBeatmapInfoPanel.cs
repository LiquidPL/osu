// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
using osu.Game.Online.Rooms;
using osu.Game.Overlays;
using osu.Game.Screens.OnlinePlay.DailyChallenge;
using osu.Game.Tests.Beatmaps.IO;
using osu.Game.Tests.Visual.OnlinePlay;

namespace osu.Game.Tests.Visual.DailyChallenge
{
    public class TestSceneDailyChallengeBeatmapInfoPanel : OnlinePlayTestScene
    {
        private BeatmapSetInfo importedSet = null!;
        private BeatmapInfo beatmap = null!;

        [Resolved]
        private OsuGameBase osu { get; set; } = null!;

        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Plum);

        [Resolved]
        private BeatmapManager beatmaps { get; set; } = null!;

        [SetUpSteps]
        public override void SetUpSteps()
        {
            base.SetUpSteps();

            AddStep("import set", () =>
            {
                importedSet = BeatmapImportHelper.LoadOszIntoOsu(osu).GetResultSafely();
                beatmap = importedSet.Beatmaps.First();

                Beatmap.Value = beatmaps.GetWorkingBeatmap(beatmap);

                // ((DummyAPIAccess)API).HandleRequest = request =>
                // {
                //     switch (request)
                //     {
                //         case GetBeatmapsRequest getBeatmapRequest:
                //             getBeatmapRequest.TriggerSuccess(new GetBeatmapsResponse
                //             {
                //                 Beatmaps = [CreateAPIBeatmap(new TestBeatmap(new OsuRuleset().RulesetInfo).BeatmapInfo)]
                //             });
                //
                //             return true;
                //     }
                //
                //     return false;
                // };
            });
            AddStep("create component", () =>
            {
                Child = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    Width = 0.9f,
                    AutoSizeAxes = Axes.Y,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Child = new DailyChallengeBeatmapInfoPanel(new PlaylistItem(beatmap)),
                };
            });
        }
    }
}
