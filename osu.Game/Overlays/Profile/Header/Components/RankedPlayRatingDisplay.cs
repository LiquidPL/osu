// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Extensions;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Resources.Localisation.Web;

namespace osu.Game.Overlays.Profile.Header.Components
{
    public partial class RankedPlayRatingDisplay : CompositeDrawable
    {
        public readonly Bindable<APIUserMatchmakingStatistics?> Statistics = new Bindable<APIUserMatchmakingStatistics?>();

        private ProfileValueDisplay info = null!;

        [Resolved]
        private OverlayColourProvider colourProvider { get; set; } = null!;

        public RankedPlayRatingDisplay()
        {
            AutoSizeAxes = Axes.Both;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChild = info = new ProfileValueDisplay(ProfileValueDisplay.ValueSize.Medium)
            {
                Title = UsersStrings.ShowMatchmakingRating,
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            Statistics.BindValueChanged(_ => updateState(), true);
        }

        private void updateState()
        {
            var stats = Statistics.Value;

            info.Content.Text = (stats?.Rating ?? 0).ToStandardFormattedString(0);

            if (stats?.IsRatingProvisional == true)
                info.Content.Text += @"*";

            info.Content.Colour = colourProvider.Content2;
            info.Content.Alpha = stats?.IsRatingProvisional == true ? 0.6f : 1;
            info.Content.TooltipText = stats?.IsRatingProvisional == true ? RankingsStrings.MatchmakingProvisional : string.Empty;
        }
    }
}
