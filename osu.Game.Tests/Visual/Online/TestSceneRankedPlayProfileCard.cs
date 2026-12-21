// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing;
using osu.Framework.Utils;
using osu.Game.Online.API;
using osu.Game.Online.API.Requests;
using osu.Game.Online.API.Requests.Responses;
using osu.Game.Overlays;
using osu.Game.Overlays.Profile;
using osu.Game.Overlays.Profile.Header.Components;
using osu.Game.Rulesets.Osu;

namespace osu.Game.Tests.Visual.Online
{
    public partial class TestSceneRankedPlayProfileCard : OsuTestScene
    {
        [Cached]
        private readonly OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Pink);

        private readonly Bindable<UserProfileData?> userData = new Bindable<UserProfileData?>();

        private DummyAPIAccess dummyAPI => (DummyAPIAccess)API;

        [SetUpSteps]
        public void SetUpSteps()
        {
            AddStep("create", () => Child = new Container
            {
                AutoSizeAxes = Axes.Y,
                Width = 300,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Child = new RankedPlayProfileCard
                {
                    User = { BindTarget = userData },
                },
            });
            AddStep("setup request handling", () => dummyAPI.HandleRequest = req =>
            {
                switch (req)
                {
                    case GetMatchmakingUserChart getChartRequest:
                        var stats = userData.Value!.User.MatchmakingStatistics.First(s => s.Pool.Active);
                        var history = stats.IsRatingProvisional ? [] : generateMatchHistory(stats.Rating, 100);

                        getChartRequest.TriggerSuccess(new APIMatchmakingUserChart
                        {
                            RatingHistory = history.ToArray(),
                        });
                        return true;

                    default:
                        return false;
                }
            });
        }

        [Test]
        public void TestProvisionalState()
        {
            AddStep("show rated user", () => userData.Value = new UserProfileData(new APIUser
            {
                MatchmakingStatistics = [generateStatistics()],
            }, new OsuRuleset().RulesetInfo));
            AddStep("show user with no plays", () => userData.Value = new UserProfileData(new APIUser
            {
                MatchmakingStatistics = [],
            }, new OsuRuleset().RulesetInfo));
            AddStep("show unrated user", () => userData.Value = new UserProfileData(new APIUser
            {
                MatchmakingStatistics = [generateStatistics(true)],
            }, new OsuRuleset().RulesetInfo));
        }

        private APIUserMatchmakingStatistics generateStatistics(bool provisional = false)
        {
            int rating = RNG.Next(600, 2400);
            int matches = RNG.Next(10, 1000);
            int wins = RNG.Next(matches / 3, matches / 2);

            return new APIUserMatchmakingStatistics
            {
                Pool = new APIMatchmakingPool
                {
                    Active = true,
                    Name = "Season 1",
                },
                Rating = rating,
                Rank = RNG.Next(1, 50000),
                FirstPlacements = wins,
                Plays = matches,
                IsRatingProvisional = provisional,
                RecentHistory = provisional
                    ? []
                    : generateMatchHistory(rating).ToArray(),
            };
        }

        private IEnumerable<APIUserMatchmakingRatingHistory> generateMatchHistory(int endRating, int maxChange = 25)
        {
            int currentRating = endRating;
            var currentDate = DateTimeOffset.Now;

            foreach (int i in Enumerable.Range(0, 15))
            {
                bool win = RNG.NextBool();
                int ratingChange = RNG.Next(10, maxChange);

                yield return new APIUserMatchmakingRatingHistory
                {
                    CreatedAt = currentDate,
                    Result = win ? APIUserMatchmakingRatingHistory.MatchResult.Win : APIUserMatchmakingRatingHistory.MatchResult.Loss,
                    RatingAfter = currentRating
                };

                currentRating += ratingChange * (win ? 1 : -1);
                currentDate = currentDate.AddDays(RNG.Next(1, 5));
            }
        }
    }
}
