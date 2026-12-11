// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Localisation;
using osu.Game.Extensions;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Online.Matchmaking;
using osu.Game.Online.RankedPlay;
using osu.Game.Rulesets;
using osu.Game.Screens.OnlinePlay.Matchmaking.RankedPlay.Components;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Screens.OnlinePlay.Matchmaking.Queue
{
    public partial class ScreenQueue
    {
        public partial class SideContainer : VisibilityContainer
        {
            protected override bool StartHidden => true;

            protected override Container<Drawable> Content => content;

            private readonly FillFlowContainer content;

            public SideContainer()
            {
                AutoSizeAxes = Axes.X;
                Height = 140;
                Alpha = 0;
                InternalChildren = new Drawable[]
                {
                    new Container
                    {
                        RelativeSizeAxes = Axes.Both,
                        Masking = true,
                        CornerRadius = CORNER_RADIUS,
                        Children = new Drawable[]
                        {
                            new Box
                            {
                                RelativeSizeAxes = Axes.Both,
                                Colour = Color4.Black.Opacity(0.2f),
                            },
                        },
                    },
                    content = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.Y,
                        AutoSizeAxes = Axes.X,
                        Spacing = new Vector2(40),
                    },
                };
            }

            [BackgroundDependencyLoader]
            private void load()
            {
                Padding = Anchor.HasFlag(Anchor.x0)
                    ? new MarginPadding { Left = -CORNER_RADIUS }
                    : new MarginPadding { Right = -CORNER_RADIUS };

                content.Anchor = Anchor;
                content.Origin = Origin;

                content.Padding = Anchor.HasFlag(Anchor.x0)
                    ? new MarginPadding { Left = 40 + CORNER_RADIUS, Right = 40 }
                    : new MarginPadding { Left = 40, Right = 40 + CORNER_RADIUS };
            }

            protected override void PopIn()
            {
                this.FadeIn(500);
            }

            protected override void PopOut()
            {
            }

            public partial class Statistic : CompositeDrawable
            {
                protected const int FADE_DURATION = 300;

                public LocalisableString Label
                {
                    get;
                    set
                    {
                        field = value;
                        labelText.Text = value;
                    }
                }

                public LocalisableString Value
                {
                    get => valueText.Text;
                    set
                    {
                        if (valueText.Text == value)
                            return;

                        if (!IsLoaded || !IsPresent)
                            valueText.Text = value;

                        valueText.FadeOut(FADE_DURATION)
                                 .Then().Schedule(() => valueText.Text = value)
                                 .FadeIn(FADE_DURATION);
                    }
                }

                private readonly OsuSpriteText labelText;
                private readonly OsuSpriteText valueText;

                public Statistic()
                {
                    RelativeSizeAxes = Axes.Y;
                    AutoSizeAxes = Axes.X;
                    Alpha = 0;
                    AlwaysPresent = true;

                    InternalChildren = new[]
                    {
                        new FillFlowContainer
                        {
                            AutoSizeAxes = Axes.Both,
                            Anchor = Anchor.Centre,
                            Origin = Anchor.Centre,
                            Direction = FillDirection.Vertical,
                            AlwaysPresent = true,
                            Children = new Drawable[]
                            {
                                labelText = new OsuSpriteText
                                {
                                    Anchor = Anchor.TopCentre,
                                    Origin = Anchor.TopCentre,
                                    Font = OsuFont.Torus.With(size: 14, weight: FontWeight.SemiBold),
                                    Text = Label,
                                    AlwaysPresent = true,
                                },
                                valueText = new OsuSpriteText
                                {
                                    Anchor = Anchor.TopCentre,
                                    Origin = Anchor.TopCentre,
                                    Font = OsuFont.Torus.With(size: 42, weight: FontWeight.Light),
                                    AlwaysPresent = true,
                                },
                            },
                        },
                        Empty().With(d => d.Width = 90), // min width
                    };
                }
            }

            public partial class RatingStatistic : Statistic
            {
                public readonly IBindable<MatchmakingUserStats?> UserStats = new Bindable<MatchmakingUserStats?>();

                public IBindable<RulesetInfo> Ruleset = new Bindable<RulesetInfo>();

                private readonly Container badgeContainer;
                private DivisionBadge? currentBadge;

                [Resolved]
                private IRankedPlayDivisionStore divisionStore { get; set; } = null!;

                public RatingStatistic()
                {
                    AddInternal(badgeContainer = new Container
                    {
                        AutoSizeAxes = Axes.Both,
                        Anchor = Anchor.BottomCentre,
                        Origin = Anchor.TopCentre,
                        Y = -30,
                    });
                }

                protected override void LoadComplete()
                {
                    base.LoadComplete();

                    UserStats.BindValueChanged(_ => Scheduler.AddOnce(updateState), true);
                    Ruleset.BindValueChanged(_ => Scheduler.AddOnce(updateState), true);
                }

                private void updateState()
                {
                    Value = UserStats.Value?.Rating.ToStandardFormattedString(0) ?? @"-";

                    if (UserStats.Value == null)
                        return;

                    divisionStore.GetDivisionForRating(UserStats.Value.Value.Rating).ContinueWith(result =>
                    {
                        var division = result.GetResultSafely();

                        Schedule(() =>
                        {
                            currentBadge?.FadeOut(IsPresent ? FADE_DURATION : 0).Expire();

                            double delay = currentBadge?.LatestTransformEndTime - Time.Current ?? 0;

                            if (division == null)
                                return;

                            badgeContainer.Child = currentBadge = new DivisionBadge(
                                division,
                                Ruleset.Value,
                                UserStats.Value.Value.Rank
                            )
                            {
                                Scale = new Vector2(0.75f),
                                Alpha = 0,
                            };

                            currentBadge.OnLoadComplete += _ => currentBadge.Delay(delay).FadeInFromZero(IsPresent ? FADE_DURATION : 0);
                        });
                    });
                }
            }
        }
    }
}

