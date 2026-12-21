// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Game.Extensions;
using osu.Game.Graphics;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests;
using osu.Game.Online.RankedPlay;
using osu.Game.Resources.Localisation.Web;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Components;
using osuTK;

namespace osu.Game.Overlays.Profile.Header.Components
{
    public partial class RankedPlayProfileCard : ProfileHeaderCard
    {
        public readonly IBindable<UserProfileData?> User = new Bindable<UserProfileData?>();

        private Container badgeContainer = null!;

        private RankedPlayRankDisplay rankDisplay = null!;
        private RankedPlayRatingDisplay ratingDisplay = null!;
        private ProfileValueDisplay tierDisplay = null!;
        private ProfileValueDisplay totalMatchesDisplay = null!;
        private ProfileValueDisplay winsDisplay = null!;
        private ProfileValueDisplay lossesDisplay = null!;

        private MatchHistory matchHistory = null!;

        private RankedPlayRatingGraph ratingGraph = null!;

        [Resolved]
        private IAPIProvider api { get; set; } = null!;

        [Resolved]
        private IRankedPlayDivisionStore divisionStore { get; set; } = null!;

        [Resolved]
        private TextureStore textures { get; set; } = null!;

        [Resolved]
        private OverlayColourProvider colourProvider { get; set; } = null!;

        public RankedPlayProfileCard()
            : base(UsersStrings.ShowMatchmakingTitle, OsuIcon.Multi)
        {
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            TopContainer.Add(badgeContainer = new Container
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
            });

            TopContent.Child = new FillFlowContainer
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Spacing = new Vector2(10),
                Direction = FillDirection.Vertical,
                Children = new Drawable[]
                {
                    rankDisplay = new RankedPlayRankDisplay(),
                    new GridContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        RowDimensions = new[] { new Dimension(GridSizeMode.AutoSize) },
                        ColumnDimensions = new[]
                        {
                            new Dimension(),
                            new Dimension(),
                        },
                        Content = new[]
                        {
                            new Drawable[]
                            {
                                ratingDisplay = new RankedPlayRatingDisplay(),
                                tierDisplay = new ProfileValueDisplay(ProfileValueDisplay.ValueSize.Medium)
                                {
                                    Title = UsersStrings.ShowMatchmakingTier,
                                }
                            },
                        }
                    },
                    new GridContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        RowDimensions = new[] { new Dimension(GridSizeMode.AutoSize) },
                        ColumnDimensions = new[]
                        {
                            new Dimension(GridSizeMode.Relative, size: 0.5f),
                            new Dimension(GridSizeMode.Relative, size: 0.25f),
                            new Dimension(GridSizeMode.Relative, size: 0.25f),
                        },
                        Content = new[]
                        {
                            new Drawable[]
                            {
                                totalMatchesDisplay = new ProfileValueDisplay
                                {
                                    Title = UsersStrings.ShowMatchmakingPlays,
                                },
                                winsDisplay = new ProfileValueDisplay
                                {
                                    Title = UsersStrings.ShowMatchmakingWins,
                                },
                                lossesDisplay = new ProfileValueDisplay
                                {
                                    Title = UsersStrings.ShowMatchmakingLosses,
                                },
                            },
                        }
                    },
                },
            };

            MiddleContent.Child = matchHistory = new MatchHistory();

            BottomContent.Child = new Container
            {
                RelativeSizeAxes = Axes.X,
                Height = 80,
                Child = ratingGraph = new RankedPlayRatingGraph
                {
                    RelativeSizeAxes = Axes.Both,
                    GraphPadding = new MarginPadding { Vertical = 10, Right = 15 },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            User.BindValueChanged(e =>
            {
                updateDisplay(e.NewValue);
            }, true);
        }

        private void updateDisplay(UserProfileData? data)
        {
            var latestPoolStats = data?.User.MatchmakingStatistics.SingleOrDefault(s => s.Pool.Active);

            int matches = latestPoolStats?.Plays ?? 0;
            int wins = latestPoolStats?.FirstPlacements ?? 0;
            int losses = matches - wins;

            rankDisplay.Statistics.Value = latestPoolStats;
            ratingDisplay.Statistics.Value = latestPoolStats;
            ratingGraph.Statistics.Value = latestPoolStats;

            totalMatchesDisplay.Content.Text = matches.ToStandardFormattedString(0);
            winsDisplay.Content.Text = wins.ToStandardFormattedString(0);
            lossesDisplay.Content.Text = losses.ToStandardFormattedString(0);

            matchHistory.Statistics.Value = latestPoolStats;

            if (latestPoolStats == null || latestPoolStats.IsRatingProvisional)
            {
                badgeContainer.Child = new Sprite
                {
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Size = new Vector2(80),
                    Texture = textures.Get(@"Online/RankedPlay/Tiers/Placeholder")
                };

                tierDisplay.Content.Text = @"-";

                return;
            }

            var request = new GetMatchmakingUserChart(latestPoolStats.PoolId, User.Value!.User.Id);
            request.Success += r => ratingGraph.RatingHistory.Value = r.RatingHistory;

            api.Queue(request);

            if (data == null)
                return;

            divisionStore.GetDivisionForRating(latestPoolStats.Rating).ContinueWith(result =>
            {
                var division = result.GetResultSafely();

                if (division == null)
                    return;

                Schedule(() =>
                {
                    badgeContainer.Child = new DivisionBadge(division, data.Ruleset, latestPoolStats.Rank)
                    {
                        Anchor = Anchor.TopRight,
                        Origin = Anchor.TopRight,
                        Scale = new Vector2(0.66f),
                    };

                    tierDisplay.Content.Text = division.DisplayName;
                });
            });
        }
    }
}
