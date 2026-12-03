// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Resources.Localisation.Web;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Overlays.Profile.Header.Components
{
    public partial class RankedPlayProfileCard
    {
        private partial class MatchHistory : CompositeDrawable
        {
            private const int provisional_icon_size = 14;
            private const int provisional_spacing = 5;

            public readonly Bindable<APIUserMatchmakingStatistics?> Statistics = new Bindable<APIUserMatchmakingStatistics?>();

            private Container matchesContainer = null!;
            private FillFlowContainer matchesList = null!;

            private FillFlowContainer provisionalNoticeContainer = null!;
            private OsuTextFlowContainer provisionalNotice = null!;

            [Resolved]
            private OverlayColourProvider colourProvider { get; set; } = null!;

            [BackgroundDependencyLoader]
            private void load()
            {
                RelativeSizeAxes = Axes.X;
                Height = 60;
                Padding = new MarginPadding { Horizontal = 10, Vertical = 12 };

                InternalChildren = new Drawable[]
                {
                    matchesContainer = new Container
                    {
                        Alpha = 0,
                        RelativeSizeAxes = Axes.Both,
                        Children = new Drawable[]
                        {
                            new OsuSpriteText
                            {
                                Anchor = Anchor.TopLeft,
                                Origin = Anchor.TopLeft,
                                Text = UsersStrings.ShowMatchmakingRecentHistory,
                                Font = OsuFont.Style.Caption2.With(weight: FontWeight.Bold),
                            },
                            matchesList = new FillFlowContainer
                            {
                                RelativeSizeAxes = Axes.X,
                                AutoSizeAxes = Axes.Y,
                                Anchor = Anchor.BottomLeft,
                                Origin = Anchor.BottomLeft,
                                Direction = FillDirection.Horizontal,
                                Spacing = new Vector2(4),
                                Masking = true,
                            },
                            new Container
                            {
                                RelativeSizeAxes = Axes.X,
                                Height = MatchResult.HEIGHT,
                                Width = 0.4f,
                                Anchor = Anchor.BottomRight,
                                Origin = Anchor.BottomRight,
                                Padding = new MarginPadding { Right = -1 },
                                Children = new Drawable[]
                                {
                                    new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = ColourInfo.GradientHorizontal(colourProvider.Background3.Opacity(0), colourProvider.Background3),
                                    },
                                    new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = ColourInfo.GradientHorizontal(Color4.Black.Opacity(0), Color4.Black.Opacity(0.2f)),
                                    }
                                },
                            },
                        }
                    },
                    provisionalNoticeContainer = new FillFlowContainer
                    {
                        Alpha = 0,
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Direction = FillDirection.Horizontal,
                        Spacing = new Vector2(provisional_spacing),
                        Children = new Drawable[]
                        {
                            new SpriteIcon
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Icon = FontAwesome.Solid.Ghost,
                                Size = new Vector2(provisional_icon_size),
                                Colour = colourProvider.Content2,
                            },
                            provisionalNotice = new OsuTextFlowContainer(p => p.Font = OsuFont.Style.Caption2)
                            {
                                AutoSizeAxes = Axes.Both,
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Colour = colourProvider.Content2,
                                Text = UsersStrings.ShowMatchmakingRecentHistoryProvisional,
                            }
                        }
                    },
                };
            }

            protected override void LoadComplete()
            {
                base.LoadComplete();
                Statistics.BindValueChanged(_ => updateState(), true);
            }

            protected override void Update()
            {
                base.Update();

                provisionalNotice.MaximumSize = new Vector2(provisionalNoticeContainer.DrawWidth - provisional_icon_size - provisional_spacing, float.PositiveInfinity);
            }

            private void updateState()
            {
                var stats = Statistics.Value;

                if (stats?.IsRatingProvisional == false)
                {
                    matchesList.ChildrenEnumerable = stats.RecentHistory.Select(h => new MatchResult(h));
                    matchesContainer.Show();
                    provisionalNoticeContainer.Hide();
                }
                else
                {
                    matchesContainer.Hide();
                    provisionalNoticeContainer.Show();
                }
            }

            private partial class MatchResult : CompositeDrawable, IHasCustomTooltip<DateTimeOffset>
            {
                public const int HEIGHT = 24;

                private readonly APIUserMatchmakingRatingHistory result;

                public MatchResult(APIUserMatchmakingRatingHistory result)
                {
                    this.result = result;
                }

                [BackgroundDependencyLoader]
                private void load(OsuColour colours)
                {
                    Size = new Vector2(HEIGHT, 16);
                    Masking = true;
                    CornerRadius = 8;

                    InternalChildren = new Drawable[]
                    {
                        new Box
                        {
                            RelativeSizeAxes = Axes.Both,
                            Colour = result.Result == APIUserMatchmakingRatingHistory.MatchResult.Win
                                ? ColourInfo.GradientVertical(colours.Green1, colours.Green3)
                                : ColourInfo.GradientVertical(colours.Red1, colours.Red3),
                        },
                        new OsuSpriteText
                        {
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Text = result.Result == APIUserMatchmakingRatingHistory.MatchResult.Win ? @"W" : @"L",
                            Font = OsuFont.Torus.With(size: 12, weight: FontWeight.Bold),
                            Colour = result.Result == APIUserMatchmakingRatingHistory.MatchResult.Win ? colours.Green4 : colours.Red4,
                            UseFullGlyphHeight = false,
                        },
                    };
                }

                public ITooltip<DateTimeOffset> GetCustomTooltip() => new DateTooltip();

                public DateTimeOffset TooltipContent => result.CreatedAt;
            }
        }
    }
}
