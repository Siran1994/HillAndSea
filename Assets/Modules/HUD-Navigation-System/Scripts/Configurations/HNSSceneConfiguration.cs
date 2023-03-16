using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using SickscoreGames;

namespace SickscoreGames.HUDNavigationSystem
{
	[CreateAssetMenu (fileName="New Scene Configuration", menuName=HNS.PublisherName+"/"+HNS.Name+"/New Scene Configuration")]
	public class HNSSceneConfiguration : ScriptableObject
	{
		#region Variables
		// OVERRIDES
	
		public bool overrideCompassBarSettings = false;
		public bool overrideIndicatorSettings = false;			

		// COMPASS BAR
		public bool useCompassBar = true;
		public float compassBarRadius = 150f;

		// INDICATOR
		public bool useIndicators = true;
		public float indicatorRadius = 25f;
		public float indicatorHideDistance = 3f;
		public bool useOffscreenIndicators = true;
		public float indicatorOffscreenBorder = .075f;
		public bool useIndicatorScaling = true;
		public float indicatorScaleRadius = 15f;
		public float indicatorMinScale = .8f;
		public bool useIndicatorFading = true;
		public float indicatorFadeRadius = 15f;
		public float indicatorMinFade = 0f;	
		#endregion
	}
}
