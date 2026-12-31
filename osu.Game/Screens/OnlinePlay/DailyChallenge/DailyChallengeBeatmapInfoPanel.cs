// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Drawables;
using osu.Game.Database;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Localisation;
using osu.Game.Online;
using osu.Game.Online.Chat;
using osu.Game.Online.Rooms;
using osu.Game.Overlays;
using osu.Game.Overlays.BeatmapSet;
using osu.Game.Rulesets;
using osu.Game.Rulesets.Mods;
using osu.Game.Scoring;
using osu.Game.Screens.Select;
using osuTK;

namespace osu.Game.Screens.OnlinePlay.DailyChallenge
{
    public partial class DailyChallengeBeatmapInfoPanel : CompositeDrawable
    {
        private readonly PlaylistItem item;
        private IBeatmapInfo? beatmap;
        private StarDifficulty? stars;

        private UpdateableBeatmapBackgroundSprite beatmapCover = null!;
        private BeatmapSetOnlineStatusPill statusPill = null!;
        private ExplicitContentBeatmapBadge explicitBadge = null!;
        private TruncatingSpriteText titleText = null!;
        private TruncatingSpriteText authorText = null!;
        private StarRatingDisplay starRatingDisplay = null!;
        private OsuSpriteText difficultyText = null!;
        private OsuSpriteText mappedByText = null!;
        private OsuHoverContainer mapperLink = null!;
        private OsuSpriteText mapperText = null!;
        private BeatmapTitleWedge.DifficultyStatisticsDisplay countStatisticsDisplay = null!;
        private BeatmapTitleWedge.DifficultyStatisticsDisplay difficultyStatisticsDisplay = null!;

        [Resolved]
        private IBindable<WorkingBeatmap> workingBeatmap { get; set; } = null!;

        [Resolved]
        private IBindable<IReadOnlyList<Mod>> mods { get; set; } = null!;

        [Resolved]
        private BeatmapLookupCache beatmapLookupCache { get; set; } = null!;

        [Resolved]
        private BeatmapDifficultyCache difficultyCache { get; set; } = null!;

        [Resolved]
        private IBindable<RulesetInfo> ruleset { get; set; } = null!;

        [Resolved]
        private ILinkHandler? linkHandler { get; set; }

        private CancellationTokenSource? cancellationTokenSource;

        public DailyChallengeBeatmapInfoPanel(PlaylistItem item)
        {
            this.item = item;
        }

        [BackgroundDependencyLoader]
        private void load(OverlayColourProvider colourProvider)
        {
            RelativeSizeAxes = Axes.X;
            Height = 85;
            Masking = true;
            CornerRadius = 10;

            InternalChildren =
            [
                beatmapCover = new UpdateableBeatmapBackgroundSprite
                {
                    RelativeSizeAxes = Axes.Both,
                    Beatmap = { Value = item.Beatmap },
                },
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = ColourInfo.GradientHorizontal(Colour4.Black.Opacity(0.5f), Colour4.Black.Opacity(0.2f))
                },
                new GridContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Padding = new MarginPadding(5),
                    // ColumnDimensions =
                    // [
                    //     new Dimension(),
                    //     new Dimension(GridSizeMode.AutoSize),
                    // ],
                    RowDimensions = [new Dimension()],
                    Content = new[]
                    {
                        new Drawable[]
                        {
                            new FillFlowContainer
                            {
                                RelativeSizeAxes = Axes.X,
                                AutoSizeAxes = Axes.Y,
                                Direction = FillDirection.Vertical,
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Padding = new MarginPadding
                                {
                                    Left = 15,
                                    Vertical = 5,
                                },
                                Children =
                                [
                                    new FillFlowContainer
                                    {
                                        AutoSizeAxes = Axes.Both,
                                        Direction = FillDirection.Horizontal,
                                        Spacing = new Vector2(5),
                                        Children =
                                        [
                                            statusPill = new BeatmapSetOnlineStatusPill
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                                Animated = false,
                                            },
                                            explicitBadge = new ExplicitContentBeatmapBadge
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                                Scale = new Vector2(1.2f),
                                                Alpha = 0,
                                            },
                                        ],
                                    },
                                    titleText = new TruncatingSpriteText
                                    {
                                        RelativeSizeAxes = Axes.X,
                                        Font = OsuFont.Style.Title,
                                    },
                                    authorText = new TruncatingSpriteText
                                    {
                                        RelativeSizeAxes = Axes.X,
                                        Font = OsuFont.Style.Heading2,
                                    },
                                ],
                            },
                            new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Masking = true,
                                AlwaysPresent = true,
                                CornerRadius = 5,
                                Children =
                                [
                                    new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = colourProvider.Background6,
                                        Alpha = 0.8f,
                                    },
                                    new FillFlowContainer
                                    {
                                        AutoSizeAxes = Axes.Both,
                                        Anchor = Anchor.TopLeft,
                                        Origin = Anchor.TopLeft,
                                        Padding = new MarginPadding
                                        {
                                            Horizontal = 15,
                                            Vertical = 5,
                                        },
                                        Spacing = new Vector2(5),
                                        Children =
                                        [
                                            starRatingDisplay = new StarRatingDisplay(new StarDifficulty())
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                            },
                                            new FillFlowContainer
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                                AutoSizeAxes = Axes.Both,
                                                Direction = FillDirection.Horizontal,
                                                Margin = new MarginPadding { Bottom = 2f },
                                                Children = new Drawable[]
                                                {
                                                    difficultyText = new OsuSpriteText
                                                    {
                                                        Anchor = Anchor.BottomLeft,
                                                        Origin = Anchor.BottomLeft,
                                                        Font = OsuFont.Style.Heading2,
                                                    },
                                                    mappedByText = new OsuSpriteText
                                                    {
                                                        Anchor = Anchor.BottomLeft,
                                                        Origin = Anchor.BottomLeft,
                                                        Text = " mapped by ",
                                                        Font = OsuFont.Style.Body,
                                                    },
                                                    mapperLink = new OsuHoverContainer
                                                    {
                                                        AutoSizeAxes = Axes.Both,
                                                        Anchor = Anchor.BottomLeft,
                                                        Origin = Anchor.BottomLeft,
                                                        TooltipText = ContextMenuStrings.ViewProfile,
                                                        IdleColour = colourProvider.Light2,
                                                        Child = mapperText = new OsuSpriteText
                                                        {
                                                            Font = OsuFont.Style.Body.With(weight: FontWeight.SemiBold),
                                                        },
                                                    },
                                                },
                                            },
                                        ],
                                    },
                                    new GridContainer
                                    {
                                        RelativeSizeAxes = Axes.X,
                                        AutoSizeAxes = Axes.Y,
                                        AlwaysPresent = true,
                                        Anchor = Anchor.BottomLeft,
                                        Origin = Anchor.BottomLeft,
                                        Padding = new MarginPadding
                                        {
                                            Horizontal = 15,
                                            Vertical = 5,
                                        },
                                        RowDimensions = new[] { new Dimension(GridSizeMode.AutoSize) },
                                        ColumnDimensions = new[]
                                        {
                                            new Dimension(),
                                            new Dimension(GridSizeMode.Absolute, 30),
                                            new Dimension(GridSizeMode.AutoSize),
                                        },
                                        Content = new[]
                                        {
                                            new[]
                                            {
                                                countStatisticsDisplay = new BeatmapTitleWedge.DifficultyStatisticsDisplay
                                                {
                                                    RelativeSizeAxes = Axes.X,
                                                },
                                                Empty(),
                                                difficultyStatisticsDisplay = new BeatmapTitleWedge.DifficultyStatisticsDisplay(autoSize: true),
                                            }
                                        },
                                    },
                                    // statisticsFlow = new FillFlowContainer<BeatmapTitleWedge.StatisticDifficulty>
                                    // {
                                    //     AutoSizeAxes = Axes.Both,
                                    //     AlwaysPresent = true,
                                    //     Anchor = Anchor.BottomLeft,
                                    //     Origin = Anchor.BottomLeft,
                                    //     Padding = new MarginPadding
                                    //     {
                                    //         Horizontal = 15,
                                    //         Vertical = 5,
                                    //     },
                                    //     Spacing = new Vector2(5),
                                    // }
                                ],
                            },
                        }
                    }
                },
            ];
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            Task.Run(async () =>
            {
                try
                {
                    beatmap = await beatmapLookupCache.GetBeatmapAsync(item.Beatmap.OnlineID).ConfigureAwait(false);
                    Scheduler.AddOnce(update);
                }
                catch (Exception e)
                {
                    Logger.Log($"Error while populating playlist item: {e}");
                }
            });

            mods.BindValueChanged(_ => Scheduler.AddOnce(update));
        }

        private void update()
        {
            if (beatmap == null)
                return;

            beatmapCover.Beatmap.Value = beatmap;
            statusPill.Status = beatmap.Status;
            explicitBadge.Alpha = (beatmap.BeatmapSet as IBeatmapSetOnlineInfo)?.HasExplicitContent == true ? 1 : 0;

            titleText.Text = new RomanisableString(beatmap.Metadata.TitleUnicode, beatmap.Metadata.Title);
            authorText.Text = new RomanisableString(beatmap.Metadata.ArtistUnicode, beatmap.Metadata.Artist);

            cancellationTokenSource?.Cancel();
            cancellationTokenSource = new CancellationTokenSource();

            var rulesetInstance = ruleset.Value.CreateInstance();
            var modss = mods.Value.Select(m => m.ToMod(rulesetInstance)).ToArray();

            Task.Run(async () =>
            {
                var token = cancellationTokenSource.Token;

                var playableBeatmap = workingBeatmap.Value.GetPlayableBeatmap(ruleset.Value, modss, token);
                var hitObjectCounts = playableBeatmap.GetStatistics()
                                                     .Select(s => new BeatmapTitleWedge.StatisticDifficulty.Data(s.Name, s.BarDisplayLength ?? 0, s.BarDisplayLength ?? 0, 1, s.Content))
                                                     .ToList();
                var difficultyStats = rulesetInstance.GetBeatmapAttributesForDisplay(beatmap, modss);

                stars = await difficultyCache.GetDifficultyAsync(beatmap!, ruleset.Value, modss, cancellationTokenSource.Token).ConfigureAwait(false);

                Schedule(() =>
                {
                    if (token.IsCancellationRequested)
                        return;

                    difficultyText.Text = beatmap.DifficultyName;
                    mapperText.Text = beatmap.Metadata.Author.Username;
                    mapperLink.Action = () => linkHandler?.HandleLink(new LinkDetails(LinkAction.OpenUserProfile, beatmap.Metadata.Author));

                    countStatisticsDisplay.Statistics = hitObjectCounts;
                    difficultyStatisticsDisplay.Statistics = difficultyStats.Select(s => new BeatmapTitleWedge.StatisticDifficulty.Data(s)).ToList();
                    // statisticsFlow.Clear();
                    // statisticsFlow.AddRange(hitObjectCounts);
                    // statisticsFlow.AddRange(difficultyStats);

                    starRatingDisplay.Current.Value = stars!.Value;

                    SchedulerAfterChildren.AddOnce(updateStatisticsSizing);
                });
            }, cancellationTokenSource.Token);
        }

        private void updateStatisticsSizing()
        {
            // if (statisticsFlow.Count == 0)
            //     return;
            //
            // float maxLabelWidth = statisticsFlow.Max(s => s.LabelWidth);
            //
            // // if the labels do not look to have calculated their widths properly yet,
            // // try again next frame.
            // if (Precision.AlmostEquals(maxLabelWidth, 0))
            // {
            //     SchedulerAfterChildren.AddOnce(updateStatisticsSizing);
            //     return;
            // }
            //
            // float statisticWidth = Math.Max(65, maxLabelWidth);
            //
            // foreach (var statistic in statisticsFlow)
            //     statistic.Width = statisticWidth;
        }

        protected override void Update()
        {
            base.Update();

            var col = starRatingDisplay.ForegroundTextColour;
            difficultyText.Colour = mappedByText.Colour = col;
            countStatisticsDisplay.AccentColour = difficultyStatisticsDisplay.AccentColour = col;
        }
    }
}
