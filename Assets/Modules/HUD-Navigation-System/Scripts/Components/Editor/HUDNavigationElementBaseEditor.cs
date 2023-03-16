using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using SickscoreGames.HUDNavigationSystem;

public class HUDNavigationElementBaseEditor : HUDNavigationBaseEditor
{
	#region Variables
	protected HUDNavigationSystem hudNavigationSystem;
	protected bool _hideSettings;
	private bool _radar_, _compassBar_, _indicator_, _minimap_;
	#endregion


	#region Main Methods
	protected virtual void OnEnable ()
	{
		hudNavigationSystem = FindObjectOfType<HUDNavigationSystem> ();
	}


	protected override void OnBaseInspectorGUI ()
	{
		// update serialized object
		serializedObject.Update ();

		// cache serialized properties
		SerializedProperty _pPrefabs = serializedObject.FindProperty ("Prefabs");
	
		SerializedProperty _pCompassBarPrefab = _pPrefabs.FindPropertyRelative ("CompassBarPrefab");
		SerializedProperty _pIndicatorPrefab = _pPrefabs.FindPropertyRelative ("IndicatorPrefab");
		

		
		SerializedProperty _pIgnoreRadarRadius = serializedObject.FindProperty ("ignoreRadarRadius");
		SerializedProperty _pRotateWithGameObject = serializedObject.FindProperty ("rotateWithGameObject");
		SerializedProperty _pUseRadarHeightSystem = serializedObject.FindProperty ("useRadarHeightSystem");

		SerializedProperty _pHideInCompassBar = serializedObject.FindProperty ("hideInCompassBar");
		SerializedProperty _pIgnoreCompassBarRadius = serializedObject.FindProperty ("ignoreCompassBarRadius");
		SerializedProperty _pUseCompassBarDistanceText = serializedObject.FindProperty ("useCompassBarDistanceText");
		SerializedProperty _pCompassBarDistanceTextFormat = serializedObject.FindProperty ("compassBarDistanceTextFormat");

		SerializedProperty _pShowIndicator = serializedObject.FindProperty ("showIndicator");
		SerializedProperty _pShowOffscreenIndicator = serializedObject.FindProperty ("showOffscreenIndicator");
		SerializedProperty _pIgnoreIndicatorRadius = serializedObject.FindProperty ("ignoreIndicatorRadius");
		SerializedProperty _pIgnoreIndicatorHideDistance = serializedObject.FindProperty ("ignoreIndicatorHideDistance");
		SerializedProperty _pIgnoreIndicatorScaling = serializedObject.FindProperty ("ignoreIndicatorScaling");
		SerializedProperty _pIgnoreIndicatorFading = serializedObject.FindProperty ("ignoreIndicatorFading");
		SerializedProperty _pUseIndicatorDistanceText = serializedObject.FindProperty ("useIndicatorDistanceText");
		SerializedProperty _pShowOffscreenIndicatorDistance = serializedObject.FindProperty ("showOffscreenIndicatorDistance");
		SerializedProperty _pIndicatorOnscreenDistanceTextFormat = serializedObject.FindProperty ("indicatorOnscreenDistanceTextFormat");
		SerializedProperty _pIndicatorOffscreenDistanceTextFormat = serializedObject.FindProperty ("indicatorOffscreenDistanceTextFormat");	

		// render child content
		OnChildInspectorGUI ();

		// hide if settings asset is used
		if (!_hideSettings) {
			// PREFABS
			EditorGUILayout.BeginVertical (boxStyle);		
			EditorGUILayout.PropertyField (_pCompassBarPrefab, new GUIContent ("CompassBar Prefab", "Assign a compass bar prefab, if you want to use this feature."));
			EditorGUILayout.PropertyField (_pIndicatorPrefab, new GUIContent ("Indicator Prefab", "Assign an indicator prefab, if you want to use this feature."));		
			EditorGUILayout.EndVertical ();

			GUILayout.Space (8); // SPACE		

			// COMPASS BAR SETTINGS
			if (_pCompassBarPrefab.objectReferenceValue != null) {
				SerializedObject _sCompassBarObject = new SerializedObject (_pCompassBarPrefab.objectReferenceValue);

				EditorGUILayout.BeginVertical (boxStyle);
				_compassBar_ = EditorGUILayout.BeginToggleGroup ("Compass Bar Settings", _compassBar_);
				if (_compassBar_) {
					GUILayout.Space (4); // SPACE
					// CONTENT BEGIN
					EditorGUILayout.PropertyField (_pHideInCompassBar, new GUIContent ("Hide In Compass Bar", "If enabled, this element will be hidden within the compass bar."));
					if (_pHideInCompassBar.boolValue && showHelpboxes) {
						EditorGUILayout.HelpBox ("Element will be hidden within the compass bar.", MessageType.Info);
					} else {
						EditorGUILayout.PropertyField (_pIgnoreCompassBarRadius, new GUIContent ("Ignore Radius", "Enable, if this element should always be visible within the compass bar. Useful for e.g. quest markers."));
						if (_pIgnoreCompassBarRadius.boolValue && showHelpboxes)
							EditorGUILayout.HelpBox ("The element will always be rendered within the compass bar, independent of the actual distance.", MessageType.Info);
					}

					// distance text settings
					GUILayout.Space (4); // SPACE
					EditorGUILayout.BeginVertical (boxStyle);
					_pUseCompassBarDistanceText.boolValue = EditorGUILayout.ToggleLeft (new GUIContent ("Enable Distance Text", "Enable to show a text with the actual distance next to the element."), _pUseCompassBarDistanceText.boolValue, subHeaderStyle);
					if (_pUseCompassBarDistanceText.boolValue) {
						GUILayout.Space (4); // SPACE
						EditorGUILayout.PropertyField (_pCompassBarDistanceTextFormat, new GUIContent ("Text Format", "Define a text format for the distance. {0} will be replaced with the actual distance."));
						if (_pCompassBarPrefab.objectReferenceValue == null)
							EditorGUILayout.HelpBox ("CompassBar Prefab is missing!", MessageType.Error);
						else if (_sCompassBarObject.FindProperty ("DistanceText") == null)
							EditorGUILayout.HelpBox ("CompassBar Prefab has no distance text reference assigned!", MessageType.Warning);
					}
					EditorGUILayout.EndVertical ();
					// CONTENT ENDOF
				}
				EditorGUILayout.EndToggleGroup ();
				EditorGUILayout.EndVertical ();
			}

			// INDICATOR SETTINGS
			if (_pIndicatorPrefab.objectReferenceValue != null) {
				SerializedObject _sIndicatorObject = new SerializedObject (_pIndicatorPrefab.objectReferenceValue);

				EditorGUILayout.BeginVertical (boxStyle);
				_indicator_ = EditorGUILayout.BeginToggleGroup ("Indicator Settings", _indicator_);
				if (_indicator_) {
					GUILayout.Space (4); // SPACE
					// CONTENT BEGIN
					EditorGUILayout.PropertyField (_pShowIndicator, new GUIContent ("Show Indicator", "Enable, if you want to use the indicator feature on this element. Needs to be enabled on the HUD Navigation System component."));
					if (_pShowIndicator.boolValue) {
						EditorGUILayout.PropertyField (_pShowOffscreenIndicator, new GUIContent ("Show Offscreen Indicator", "Enable, if you want to use the offscreen indicator feature on this element. Needs to be enabled on the HUD Navigation System component."));

						if (hudNavigationSystem != null) {
							if (!hudNavigationSystem.useIndicators)
								EditorGUILayout.HelpBox ("Indicators are deactivated!\nEnable this feature on the HUDNavigationSystem component.", MessageType.Warning);
							if (_pShowOffscreenIndicator.boolValue && !hudNavigationSystem.useOffscreenIndicators)
								EditorGUILayout.HelpBox ("Offscreen Indicators are deactivated!\nEnable this feature on the HUDNavigationSystem ", MessageType.Warning);
						}

						EditorGUILayout.PropertyField (_pIgnoreIndicatorRadius, new GUIContent ("Ignore Radius", "Enable, if the indicator of this element should always be visible. Useful for e.g. quest markers."));
						EditorGUILayout.PropertyField (_pIgnoreIndicatorHideDistance, new GUIContent ("Ignore Hide Distance", "Enable, if the indicator of this element should ignore the hide distance. Useful for e.g. pickup items."));
						EditorGUILayout.PropertyField (_pIgnoreIndicatorScaling, new GUIContent ("Ignore Distance Scaling", "Enable, if the indicator should ignore the distance scaling feature. Useful for e.g. pickup items."));
						EditorGUILayout.PropertyField (_pIgnoreIndicatorFading, new GUIContent ("Ignore Distance Fading", "Enable, if the indicator should ignore the distance fading feature. Useful for e.g. POI's or quest markers."));
						if (showHelpboxes) {
							if (_pIgnoreIndicatorRadius.boolValue)
								EditorGUILayout.HelpBox ("The indicator will always be rendered, independent of the actual distance.", MessageType.Info);
							if (_pIgnoreIndicatorHideDistance.boolValue)
								EditorGUILayout.HelpBox ("The indicator will still be rendered, even if the player is close to it (hide distance).", MessageType.Info);
							if (_pIgnoreIndicatorScaling.boolValue)
								EditorGUILayout.HelpBox ("The indicator will not be affected by the distance scaling feature.", MessageType.Info);
							if (_pIgnoreIndicatorFading.boolValue)
								EditorGUILayout.HelpBox ("The indicator will not be affected by the distance fading feature.", MessageType.Info);
						}

						// distance text settings
						GUILayout.Space (4); // SPACE
						EditorGUILayout.BeginVertical (boxStyle);
						_pUseIndicatorDistanceText.boolValue = EditorGUILayout.ToggleLeft (new GUIContent ("Enable Distance Text", "Enable to show a text with the actual distance next to the element."), _pUseIndicatorDistanceText.boolValue, subHeaderStyle);
						if (_pUseIndicatorDistanceText.boolValue) {
							GUILayout.Space (4); // SPACE
							EditorGUILayout.PropertyField (_pShowOffscreenIndicatorDistance, new GUIContent ("Show Offscreen Distance", "Enable, if you want to show the offscreen distance text."));
							EditorGUILayout.PropertyField (_pIndicatorOnscreenDistanceTextFormat, new GUIContent ("Onscreen Text Format", "Define a text format for the onscreen distance. {0} will be replaced with the actual distance."));
							if (_pShowOffscreenIndicatorDistance.boolValue)
								EditorGUILayout.PropertyField (_pIndicatorOffscreenDistanceTextFormat, new GUIContent ("Offscreen Text Format", "Define a text format for the offscreen distance. {0} will be replaced with the actual distance."));
							
							if (_pIndicatorPrefab.objectReferenceValue == null) {
								EditorGUILayout.HelpBox ("Indicator Prefab is missing!", MessageType.Error);
							} else {
								if (_sIndicatorObject.FindProperty ("OnscreenDistanceText") == null)
									EditorGUILayout.HelpBox ("Indicator Prefab has no onscreen distance text reference assigned!", MessageType.Warning);
								if (_pShowOffscreenIndicatorDistance.boolValue && _sIndicatorObject.FindProperty ("OffscreenDistanceText") == null)
									EditorGUILayout.HelpBox ("Indicator Prefab has no offscreen distance text reference assigned!", MessageType.Warning);
							}
						}
						EditorGUILayout.EndVertical ();
					}
					// CONTENT ENDOF
				}
				EditorGUILayout.EndToggleGroup ();
				EditorGUILayout.EndVertical ();
			}
			
		}

		// render child end content
		OnChildEndInspectorGUI ();

		// apply modified properties
		serializedObject.ApplyModifiedProperties ();
	}


	protected override void OnExpandSettings (bool value)
	{
		base.OnExpandSettings (value);
		_radar_ = _compassBar_ = _indicator_ = _minimap_ = value;
	}


	protected virtual void OnChildInspectorGUI () {}
	protected virtual void OnChildEndInspectorGUI () {}
	#endregion
}
