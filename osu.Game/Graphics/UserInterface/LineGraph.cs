// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;
using osuTK;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Lines;
using osu.Framework.Layout;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osuTK.Graphics;

namespace osu.Game.Graphics.UserInterface
{
    public partial class LineGraph : Container
    {
        /// <summary>
        /// Manually set the max value, otherwise <see cref="Enumerable.Max(IEnumerable{float})"/> will be used.
        /// </summary>
        public float? MaxValue { get; set; }

        /// <summary>
        /// Manually set the min value, otherwise <see cref="Enumerable.Min(IEnumerable{float})"/> will be used.
        /// </summary>
        public float? MinValue { get; set; }

        public float ActualMaxValue { get; private set; } = float.NaN;
        public float ActualMinValue { get; private set; } = float.NaN;

        private const double transform_duration = 1500;

        /// <summary>
        /// Hold an empty area if values are less.
        /// </summary>
        public int DefaultValueCount;

        private readonly Container<Path> maskingContainer;
        private readonly Path path;

        private KeyValuePair<float, float>[] points;

        /// <summary>
        /// A list of floats decides position of each line node.
        /// </summary>
        public IEnumerable<KeyValuePair<float, float>> Points
        {
            get => points;
            set
            {
                points = value.OrderBy(p => p.Key).ToArray();

                float max = points.Max(p => p.Value), min = points.Min(p => p.Value);
                if (MaxValue > max) max = MaxValue.Value;
                if (MinValue < min) min = MinValue.Value;

                ActualMaxValue = max;
                ActualMinValue = min;

                pathCached.Invalidate();

                maskingContainer.Width = 0;
                maskingContainer.ResizeWidthTo(1, transform_duration, Easing.OutQuint);
            }
        }

        public Color4 LineColour
        {
            get => maskingContainer.Colour;
            set => maskingContainer.Colour = value;
        }

        public LineGraph()
        {
            Add(maskingContainer = new Container<Path>
            {
                Masking = true,
                RelativeSizeAxes = Axes.Both,
                Child = path = new SmoothPath
                {
                    AutoSizeAxes = Axes.None,
                    RelativeSizeAxes = Axes.Both,
                    PathRadius = 1
                }
            });

            AddLayout(pathCached);
        }

        private readonly LayoutValue pathCached = new LayoutValue(Invalidation.DrawSize);

        protected override void Update()
        {
            base.Update();

            if (!pathCached.IsValid)
            {
                applyPath();
                pathCached.Validate();
            }
        }

        private void applyPath()
        {
            path.ClearVertices();
            if (points == null) return;

            int count = Math.Max(points.Length, DefaultValueCount);

            List<PathControlPoint> controlPoints = new List<PathControlPoint>();

            for (int i = 0; i < points.Length; i++)
            {
                // Make sure that we are accounting for path width when calculating vertex positions
                // We need to apply 2x the path radius to account for it because the full diameter of the line accounts into height
                // float x = (i + count - points.Length) / (float)(count - 1) * (DrawWidth - 2 * path.PathRadius);
                float x = GetXPosition(points[i].Key) * (DrawWidth - 2 * path.PathRadius);
                float y = GetYPosition(points[i].Value) * (DrawHeight - 2 * path.PathRadius);
                // path.AddVertex(new Vector2(x, y));
                controlPoints.Add(new PathControlPoint(new Vector2(x, y), PathType.BSpline(3)));
            }

            List<Vector2> newPoints = new List<Vector2>();
            var sliderPath = new SliderPath(controlPoints.ToArray());
            sliderPath.GetPathToProgress(newPoints, 0, 1);

            path.Vertices = newPoints;
        }

        protected float GetXPosition(float value)
        {
            return (value - points[0].Key) / (points[^1].Key - points[0].Key);
            // return value / (points[^1].Key - points[0].Key);
            // return value / (points.Length - 1);
        }

        protected float GetYPosition(float value)
        {
            if (ActualMaxValue == ActualMinValue)
                // show line at top if the only value on the graph is positive,
                // and at bottom if the only value on the graph is zero or negative.
                // just kind of makes most sense intuitively.
                return value > 1 ? 0 : 1;

            return (ActualMaxValue - value) / (ActualMaxValue - ActualMinValue);
        }
    }
}
