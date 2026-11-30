// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.LocalisationExtensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Colour;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Transforms;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Online.Matchmaking;
using osu.Game.Overlays;
using osu.Game.Scoring;
using osuTK;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.Queue
{
    public partial class TierProgressBar
    {
        public partial class RankCalibrationProgressBar : CompositeDrawable
        {
            public readonly IBindable<MatchmakingUserStats> CurrentState = new Bindable<MatchmakingUserStats>();

            private Container foregroundContainer = null!;

            [BackgroundDependencyLoader]
            private void load(OsuColour colours, OverlayColourProvider colourProvider)
            {
                AutoSizeAxes = Axes.Y;
                Padding = new MarginPadding { Horizontal = 6, Top = 10 };

                InternalChildren = new Drawable[]
                {
                    new OsuSpriteText
                    {
                        Anchor = Anchor.TopLeft,
                        Origin = Anchor.TopLeft,
                        Font = OsuFont.Style.Caption2.With(weight: FontWeight.SemiBold),
                        Colour = colourProvider.Content1,
                        Text = 0.ToLocalisableString("P0"),
                    },
                    new OsuSpriteText
                    {
                        Anchor = Anchor.TopRight,
                        Origin = Anchor.TopRight,
                        Font = OsuFont.Style.Caption2.With(weight: FontWeight.SemiBold),
                        Colour = colourProvider.Content1,
                        Text = 1.ToLocalisableString("P0"),
                    },
                    new Container
                    {
                        Y = 15,
                        RelativeSizeAxes = Axes.X,
                        Height = 8,
                        Masking = true,
                        CornerRadius = 4,
                        Children = new Drawable[]
                        {
                            new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Child = new Box
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Colour = ColourInfo.GradientHorizontal(colours.Green2, colours.Green4),
                                },
                                Alpha = 0.25f,
                            },
                            foregroundContainer = new Container
                            {
                                RelativeSizeAxes = Axes.Both,
                                Masking = true,
                                CornerRadius = 4,
                                Child = new Box
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Colour = ColourInfo.GradientHorizontal(colours.Green2, colours.Green4),
                                },
                            },
                        }
                    }
                };
            }

            protected override void LoadComplete()
            {
                base.LoadComplete();

                CurrentState.BindValueChanged(onStateChanged, true);
            }

            private void onStateChanged(ValueChangedEvent<MatchmakingUserStats> e)
            {
                float progress = (float)Math.Clamp(150 - e.NewValue.Sigma, 0, 50) / 50f;
                foregroundContainer.ResizeWidthTo(progress, 800, new CubicBezierEasingFunction(0.15, 0.6, 0, 1));
            }
        }

        public partial class RatingConfidenceSegment : TierProgressBar.Segment
        {
            public readonly IBindable<double> CurrentConfidence = new Bindable<double>();

            private readonly int lowerBound;
            private readonly int upperBound;

            private Container foregroundContainer = null!;

            public RatingConfidenceSegment(int lowerBound, int upperBound)
                : base(upperBound - lowerBound + 1)
            {
                this.lowerBound = lowerBound;
                this.upperBound = upperBound;
            }

            protected override ColourInfo GetColour() => OsuColour.ForRankingTier(RankingTier.Silver);

            [BackgroundDependencyLoader]
            private void load()
            {
                BarContainer.Add(foregroundContainer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Masking = true,
                    CornerRadius = 4,
                    Child = new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = GetColour(),
                    },
                });

                AddRangeInternal(new Drawable[]
                {
                    new OsuSpriteText
                    {
                        Font = OsuFont.Style.Caption2.With(weight: FontWeight.SemiBold),
                        Colour = Colour4.White,
                        Text = (lowerBound / 100f).ToLocalisableString("P0"),
                    },
                    new OsuSpriteText
                    {
                        Anchor = Anchor.TopCentre,
                        Origin = Anchor.TopCentre,
                        Y = 23,
                        Font = OsuFont.Style.Caption1.With(weight: FontWeight.SemiBold),
                        Spacing = new Vector2(3),
                        Colour = Colour4.White.Opacity(0.5f),
                        Text = lowerBound == 0 ? "LOW CONFIDENCE" : "HIGH CONFIDENCE",
                    }
                });

                if (lowerBound == 50)
                {
                    AddInternal(new OsuSpriteText
                    {
                        Anchor = Anchor.TopRight,
                        Origin = Anchor.TopRight,
                        Font = OsuFont.Style.Caption2.With(weight: FontWeight.SemiBold),
                        Colour = Colour4.White,
                        Text = 1.ToLocalisableString("P0"),
                    });
                }
            }

            protected override void LoadComplete()
            {
                base.LoadComplete();

                CurrentConfidence.BindValueChanged(onConfidenceChanged, true);
            }

            private void onConfidenceChanged(ValueChangedEvent<double> e)
            {
                foregroundContainer.Width = (float)Math.Clamp((e.NewValue - lowerBound) / RatingWidth, 0, 1);
                // if (e.NewValue < lowerBound)
                //     foregroundContainer.Width = 0;
                // else if (e.NewValue >= (float)upperBound)
                //     foregroundContainer.Width = 1;
                // else
                //     foregroundContainer.Width = (float)(e.NewValue - (float)lowerBound) / RatingWidth;
            }
        }
    }
}

