using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using SickscoreGames.HUDNavigationSystem;

[CustomEditor(typeof(HUDNavigationSystem))]
public class HUDNavigationSystemEditor : HUDNavigationBaseEditor
{
	#region Variables
	protected HUDNavigationSystem hudTarget;
	private bool _system_, _radar_, _compassBar_, _indicator_, _minimap_;
	#endregion


	#region Main Methods
	void OnEnable ()
	{
		editorTitle = "HUD Navigation System";
		splashTexture = (Texture2D)Resources.Load ("Textures/splashTexture_System", typeof(Texture2D));

		hudTarget = (HUDNavigationSystem)target;
	}


	protected override void OnBaseInspectorGUI ()
	{
		// update serialized object
		serializedObject.Update ();

		// cache serialized properties
		SerializedProperty _pIsEnabled = serializedObject.FindProperty("_isEnabled");
		SerializedProperty _pPlayerCamera = serializedObject.FindProperty ("PlayerCamera");
		SerializedProperty _pPlayerController = serializedObject.FindProperty ("PlayerController");
		SerializedProperty _pRotationReference = serializedObject.FindProperty ("RotationReference");
		SerializedProperty _pUpdateMode = serializedObject.FindProperty("UpdateMode");
		SerializedProperty _pKeepAliveOnLoad = serializedObject.FindProperty("KeepAliveOnLoad");

		SerializedProperty _pUseRadar = serializedObject.FindProperty ("useRadar");
		SerializedProperty _pRadarMode = serializedObject.FindProperty ("radarMode");
		SerializedProperty _pRadarZoom = serializedObject.FindProperty ("radarZoom");
		SerializedProperty _pRadarRadius = serializedObject.FindProperty ("radarRadius");
		SerializedProperty _pRadarMaxRadius = serializedObject.FindProperty ("radarMaxRadius");
		SerializedProperty _pUseRadarHeightSystem = serializedObject.FindProperty ("useRadarHeightSystem");
		SerializedProperty _pRadarDistanceAbove = serializedObject.FindProperty ("radarDistanceAbove");
		SerializedProperty _pRadarDistanceBelow = serializedObject.FindProperty ("radarDistanceBelow");
		SerializedProperty _pShowRadarHeightGizmos = serializedObject.FindProperty ("showRadarHeightGizmos");
		SerializedProperty _pRadarHeightGizmoSize = serializedObject.FindProperty ("radarHeightGizmoSize");
		SerializedProperty _pRadarHeightGizmoColor = serializedObject.FindProperty ("radarHeightGizmoColor");

		SerializedProperty _pUseCompassBar = serializedObject.FindProperty ("useCompassBar");
		SerializedProperty _pCompassBarRadius = serializedObject.FindProperty ("compassBarRadius");

		SerializedProperty _pUseIndicators = serializedObject.FindProperty ("useIndicators");
		SerializedProperty _pIndicatorRadius = serializedObject.FindProperty ("indicatorRadius");
		SerializedProperty _pIndicatorHideDistance = serializedObject.FindProperty ("indicatorHideDistance");
		SerializedProperty _pUseOffscreenIndicators = serializedObject.FindProperty ("useOffscreenIndicators");
		SerializedProperty _pIndicatorOffscreenBorder = serializedObject.FindProperty ("indicatorOffscreenBorder");
		SerializedProperty _pUseIndicatorScaling = serializedObject.FindProperty ("useIndicatorScaling");
		SerializedProperty _pIndicatorScaleRadius = serializedObject.FindProperty ("indicatorScaleRadius");
		SerializedProperty _pIndicatorMinScale = serializedObject.FindProperty ("indicatorMinScale");
		SerializedProperty _pUseIndicatorFading = serializedObject.FindProperty ("useIndicatorFading");
		SerializedProperty _pIndicatorFadeRadius = serializedObject.FindProperty ("indicatorFadeRadius");
		SerializedProperty _pIndicatorMinFade = serializedObject.FindProperty ("indicatorMinFade");

		SerializedProperty _pUseMinimap = serializedObject.FindProperty ("useMinimap");
		SerializedProperty _pMinimapProfile = serializedObject.FindProperty ("minimapProfile");
		SerializedProperty _pMinimapMode = serializedObject.FindProperty ("minimapMode");
		SerializedProperty _pMinimapScale = serializedObject.FindProperty ("minimapScale");
		SerializedProperty _pMinimapRadius = serializedObject.FindProperty ("minimapRadius");
		SerializedProperty _pShowMinimapBounds = serializedObject.FindProperty ("showMinimapBounds");
		SerializedProperty _pMinimapBoundsGizmoColor = serializedObject.FindProperty ("minimapBoundsGizmoColor");
		SerializedProperty _pUseMinimapHeightSystem = serializedObject.FindProperty ("useMinimapHeightSystem");
		SerializedProperty _pMinimapDistanceAbove = serializedObject.FindProperty ("minimapDistanceAbove");
		SerializedProperty _pMinimapDistanceBelow = serializedObject.FindProperty ("minimapDistanceBelow");
		SerializedProperty _pShowMinimapHeightGizmos = serializedObject.FindProperty ("showMinimapHeightGizmos");
		SerializedProperty _pMinimapHeightGizmoSize = serializedObject.FindProperty ("minimapHeightGizmoSize");
		SerializedProperty _pMinimapHeightGizmoColor = serializedObject.FindProperty ("minimapHeightGizmoColor");

		// REFERENCES
		EditorGUILayout.BeginVertical ();

		EditorGUILayout.PropertyField (_pPlayerCamera, new GUIContent ("Player Camera"));
		EditorGUILayout.PropertyField (_pPlayerController, new GUIContent ("Player Transform"));
		//GUILayout.Space (8); // SPACE
		EditorGUILayout.BeginHorizontal ();
		EditorGUILayout.PropertyField (_pIsEnabled, new GUIContent ("Enabled / Active", "Disable, if you want to e.g. start HNS manually. Can also be changed at runtime!"));
		EditorGUILayout.LabelField ((_pIsEnabled.boolValue) ? "ENABLED" : "DISABLED", (_pIsEnabled.boolValue) ? enabledStyle : disabledStyle, GUILayout.Width (100));
		EditorGUILayout.EndHorizontal ();

		EditorGUILayout.EndVertical ();

		// FEATURES
		GUILayout.Space (8); // SPACE	

		EditorGUILayout.BeginHorizontal ();
		EditorGUILayout.PropertyField (_pUseCompassBar, new GUIContent ("Compass Bar Feature"));
		EditorGUILayout.LabelField ((hudTarget.useCompassBar) ? "ENABLED" : "DISABLED", (hudTarget.useCompassBar) ? enabledStyle : disabledStyle, GUILayout.Width (100));
		EditorGUILayout.EndHorizontal ();

		EditorGUILayout.BeginHorizontal ();
		EditorGUILayout.PropertyField (_pUseIndicators, new GUIContent ("Indicator Feature"));
		EditorGUILayout.LabelField ((hudTarget.useIndicators) ? "ENABLED" : "DISABLED", (hudTarget.useIndicators) ? enabledStyle : disabledStyle, GUILayout.Width (100));
		EditorGUILayout.EndHorizontal ();
		
		GUILayout.Space (8); // SPACE

		// SYSTEM SETTINGS
		EditorGUILayout.BeginVertical(boxStyle);
		_system_ = EditorGUILayout.BeginToggleGroup("< System Settings >", _system_);
		if (_system_)
		{
			GUILayout.Space(4); // SPACE
			// CONTENT BEGIN
			EditorGUILayout.PropertyField(_pRotationReference, new GUIContent("Rotation Reference", "The transform you want to use as rotation reference."));
			EditorGUILayout.PropertyField(_pUpdateMode, new GUIContent("Update Mode", "Change, if indicators are not positioned correctly on fast character/camera movements."));
			EditorGUILayout.PropertyField(_pKeepAliveOnLoad, new GUIContent("Don't Destroy On Load", "If enabled, the system will automatically persist between scene changes. DontDestroyOnLoad()."));
			// CONTENT ENDOF
		}
		EditorGUILayout.EndToggleGroup();
		EditorGUILayout.EndVertical();	

		// COMPASS BAR SETTINGS
		if (hudTarget.useCompassBar) {
			EditorGUILayout.BeginVertical (boxStyle);
			_compassBar_ = EditorGUILayout.BeginToggleGroup ("Compass Bar Settings", _compassBar_);
			if (_compassBar_) {
				GUILayout.Space (4); // SPACE
				// CONTENT BEGIN
				EditorGUILayout.Slider (_pCompassBarRadius, 1f, 500f, "Compass Bar Radius");
				// CONTENT ENDOF
			}
			EditorGUILayout.EndToggleGroup ();
			EditorGUILayout.EndVertical ();
		}

		// INDICATOR SETTINGS
		if (hudTarget.useIndicators) {
			EditorGUILayout.BeginVertical (boxStyle);
			_indicator_ = EditorGUILayout.BeginToggleGroup ("Indicator Settings", _indicator_);
			if (_indicator_) {
				GUILayout.Space (4); // SPACE
				// CONTENT BEGIN
				EditorGUILayout.Slider (_pIndicatorRadius, 1f, 500f, "Indicator Radius");
				EditorGUILayout.Slider (_pIndicatorHideDistance, 0f, 50f, "Indicator Hide Distance");

				// off-screen indicator settings
				GUILayout.Space (4); // SPACE
				EditorGUILayout.BeginVertical (boxStyle);
				_pUseOffscreenIndicators.boolValue = EditorGUILayout.ToggleLeft ("Enable Offscreen Indicators", _pUseOffscreenIndicators.boolValue, subHeaderStyle);
				if (hudTarget.useOffscreenIndicators) {
					GUILayout.Space (4); // SPACE
					EditorGUILayout.Slider (_pIndicatorOffscreenBorder, 0f, 1f, "Screen Border");
				}
				EditorGUILayout.EndVertical ();

				// indicator scaling settings
				GUILayout.Space (4); // SPACE
				EditorGUILayout.BeginVertical (boxStyle);
				_pUseIndicatorScaling.boolValue = EditorGUILayout.ToggleLeft ("Enable Distance Scaling", _pUseIndicatorScaling.boolValue, subHeaderStyle);
				if (hudTarget.useIndicatorScaling) {
					GUILayout.Space (4); // SPACE
					EditorGUILayout.BeginVertical ();
					EditorGUILayout.Slider (_pIndicatorScaleRadius, 1f, 500f, "Scale Radius");
					if (hudTarget.indicatorScaleRadius > hudTarget.indicatorRadius)
						hudTarget.indicatorScaleRadius = hudTarget.indicatorRadius;
					EditorGUILayout.Slider (_pIndicatorMinScale, .1f, 1f, "Minimum Scale");
					if (showHelpboxes)
						EditorGUILayout.HelpBox ("Indicator will be scaled by distance within the defined radius.", MessageType.Info);
					EditorGUILayout.EndVertical ();
				}
				EditorGUILayout.EndVertical ();

				// indicator fading settings
				GUILayout.Space (4); // SPACE
				EditorGUILayout.BeginVertical (boxStyle);
				_pUseIndicatorFading.boolValue = EditorGUILayout.ToggleLeft ("Enable Distance Fading", _pUseIndicatorFading.boolValue, subHeaderStyle);
				if (hudTarget.useIndicatorFading) {
					GUILayout.Space (4); // SPACE
					EditorGUILayout.BeginVertical ();
					EditorGUILayout.Slider (_pIndicatorFadeRadius, 1f, 500f, "Fade Radius");
					if (hudTarget.indicatorFadeRadius > hudTarget.indicatorRadius)
						hudTarget.indicatorFadeRadius = hudTarget.indicatorRadius;
					EditorGUILayout.Slider (_pIndicatorMinFade, 0f, 1f, "Minimum Opacity");
					if (showHelpboxes)
						EditorGUILayout.HelpBox ("Indicator will be faded by distance within the defined radius.", MessageType.Info);
					EditorGUILayout.EndVertical ();
				}
				EditorGUILayout.EndVertical ();
				// CONTENT ENDOF
			}
			EditorGUILayout.EndToggleGroup ();
			EditorGUILayout.EndVertical ();
		}
		

		// show/hide expand button
		showExpandButton = hudTarget.useCompassBar || hudTarget.useIndicators;

		// apply modified properties
		serializedObject.ApplyModifiedProperties ();
	}


	protected override void OnExpandSettings (bool value)
	{
		base.OnExpandSettings (value);
		_system_ = _radar_ = _compassBar_ = _indicator_ = _minimap_ = value;
	}
	#endregion
}
