using System;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using UnityEngine;

namespace ToolForExiled
{
	public class RoomPoint
	{
		public RoomPoint()
		{
		}

		public RoomPoint(RoomType type, Vector3 relativePosition, Vector3 relativeRotation)
		{
			this.RoomType = type;
			this.position = relativePosition;
			this.rotation = relativeRotation;
		}

		public RoomPoint(Vector3 mapPosition, Quaternion mapRotation)
			: this(RoomPoint.GetNearestRoom(mapPosition), mapPosition, mapRotation)
		{
		}

		public RoomPoint(Room relativeRoom, Vector3 mapPosition, Quaternion mapRotation)
		{
			this.RoomType = relativeRoom.Type;
			this.position = relativeRoom.GameObject.transform.InverseTransformPoint(mapPosition);
			this.rotation = (Quaternion.Inverse(relativeRoom.GameObject.transform.rotation) * mapRotation).eulerAngles;
		}

		private static Room GetNearestRoom(Vector3 position)
		{
			Room room;
			if ((room = Room.Get(position)) == null)
			{
				IOrderedEnumerable<Room> orderedEnumerable = Room.List.OrderBy((Room x) => Vector3.Distance(x.Position, position));
				if (orderedEnumerable == null)
				{
					return null;
				}
				room = orderedEnumerable.FirstOrDefault<Room>();
			}
			return room;
		}

		public RoomType RoomType { get; set; }

		public Vector3 position { get; set; } = Vector3.zero;

		public Vector3 rotation { get; set; } = Vector3.zero;

		public Vector3 GetMapPosition()
		{
			Room room = Room.Get(this.RoomType);
			if (room != null)
			{
				return room.GameObject.transform.TransformPoint(this.position);
			}
			Log.Warn("Couldn't find a Room with Name " + this.RoomType.ToString() + " for the Room Point");
			return Vector3.zero;
		}

		public Quaternion GetMapRotation()
		{
			Room room = Room.Get(this.RoomType);
			if (room != null)
			{
				return room.Rotation * Quaternion.Euler(this.rotation);
			}
			Log.Warn("Couldn't find a Room with Name " + this.RoomType.ToString() + " for the Room Point");
			return Quaternion.identity;
		}
	}
}
