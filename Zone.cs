using System;
using System.Runtime.CompilerServices;
using Exiled.API.Features;
using UnityEngine;
using YamlDotNet.Serialization;

namespace ToolForExiled
{
    public class Zone : IRestable
    {
        public RoomPoint CornerA { get; set; }

        public RoomPoint CornerB { get; set; }

        [YamlIgnore]
        public Bounds Bounds
        {
            get
            {
                if (!this.bounds.HasValue)
                {
                    this.RefreshCoordinate();
                }
                return this.bounds.Value;
            }
        }

        void IRestable.Reset()
        {
            this.RefreshCoordinate();
        }

        public bool IsInBound(Player player)
        {
            return this.Bounds.Contains(player.Position);
        }

        public void RefreshCoordinate()
        {
            Bounds bounds = default(Bounds);
            Vector3 min = this.CornerA.GetMapPosition();
            Vector3 max = this.CornerB.GetMapPosition();
            this.MaximizeAndMinimize(ref min, ref max);
            bounds.SetMinMax(min, max);
            this.bounds = bounds;
        }

        private void MaximizeAndMinimize(ref Vector3 min, ref Vector3 max)
        {
            MinMax(ref min.x, ref max.x);
            MinMax(ref min.y, ref max.y);
            MinMax(ref min.z, ref max.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void MinMax(ref float min, ref float max)
        {
            if (min > max)
            {
                float temp = min;
                min = max;
                max = temp;
            }
        }

        [YamlIgnore]
        private Bounds? bounds;
    }
}
