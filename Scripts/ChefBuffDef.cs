using System;
using RoR2;
using UnityEngine;

namespace SimplifiedBuffIcons
{
    [CreateAssetMenu(menuName = "Bobot/BuffDef - Chef")]
    public class ChefBuffDef : BuffDef
	{
		public override ValueTuple<Sprite, Color> GetSpriteAndColor(int stacks)
		{
			return new ValueTuple<Sprite, Color>(GetSprite(stacks), buffColor);
		}

		public override Sprite GetSprite(int stacks)
		{
			var sprite = iconSprite;
			var activeMarks = (ChefCookingMarks)stacks;
			
			foreach (var iconOverride in iconOverrides)
			{
				if (iconOverride.marks == activeMarks)
				{
					sprite = iconOverride.iconOverride;
					break;
				}
			}
			
			return sprite;
		}
		
		
		public MarkIconOverride[] iconOverrides;

		[Flags]
		public enum ChefCookingMarks
		{
			None = 0,
			Chopped = 1,
			Oiled = 2,
			Roasted = 4,
			Rolled = 8,
			All = 15,
			Chilled = 16,
		}
		
		[Serializable]
		public struct MarkIconOverride
		{
			public Sprite iconOverride;
			public Color colorOverride;
		
			public ChefCookingMarks marks;
		}
	}
}