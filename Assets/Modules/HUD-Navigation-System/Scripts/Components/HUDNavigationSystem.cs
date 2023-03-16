using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SickscoreGames.HUDNavigationSystem
{
	[AddComponentMenu (HNS.Name + "/HUD Navigation System"), DisallowMultipleComponent]
	public class HUDNavigationSystem : MonoBehaviour
	{
		private static HUDNavigationSystem _Instance;
		public static HUDNavigationSystem Instance {
			get {
				if (_Instance == null) {
					_Instance = FindObjectOfType<HUDNavigationSystem> ();
				}
				return _Instance;
			}
		}
		#region Variables
		// SYSTEM
		public bool isEnabled // use the EnableSystem(bool) method to change this value.
		{
			get { return _isEnabled; }
			private set { _isEnabled = value; }
		}
		[SerializeField]private bool _isEnabled = true;

		// REFERENCES
        [HideInInspector]
		public Camera PlayerCamera;
        [HideInInspector]
        public Transform PlayerController;
		public _RotationReference RotationReference = _RotationReference.Camera;
		public _UpdateMode UpdateMode = _UpdateMode.LateUpdate;
		public bool KeepAliveOnLoad = true;		

		// COMPASS BAR
		[Tooltip("Enable, if you want to use the compass bar feature.")]
		public bool useCompassBar = true;
		[Tooltip("Define the compass radius. Elements that don't ignore the radius will be hidden outside this radius.")]
		public float compassBarRadius = 150f;

		// INDICATOR
		[Tooltip("Enable, if you want to use the indicator feature. Must be separately enabled on each element.")]
		public bool useIndicators = true;
		[Tooltip("Define the indicator radius. Indicators that don't ignore the radius will be hidden outside this radius.")]
		public float indicatorRadius = 25f;
		[Tooltip("Define the distance below which the indicator will automatically be hidden. (0 = no auto-hide)")]
		public float indicatorHideDistance = 3f;
		[Tooltip("Enable, if you want to use an offscreen indicator, when the element is not on screen.")]
		public bool useOffscreenIndicators = true;
		[Tooltip("Increase this value to move the indicators further away from the screen borders.")]
		public float indicatorOffscreenBorder = .075f;
		[Tooltip("Enable, if you want to scale the indicator by distance and within defined radius.")]
		public bool useIndicatorScaling = true;
		[Tooltip("Define the indicator scale radius. Indicator will scale when inside this radius. Must be smaller or equal to indicator radius.")]
		public float indicatorScaleRadius = 15f;
		[Tooltip("Minimum scale of the indicator. Set value to 1, if you don't want your indicator to scale.")]
		public float indicatorMinScale = .8f;
		[Tooltip("Enable, if you want to fade the indicator by distance and within defined radius.")]
		public bool useIndicatorFading = true;
		[Tooltip("Define the indicator fade radius. Indicator will fade when inside this radius. Must be smaller or equal to indicator radius.")]
		public float indicatorFadeRadius = 15f;
		[Tooltip("Minimum opacity of the indicator. Set value to 0, to completely fade-out the indicator.")]
		public float indicatorMinFade = 0f;

		[HideInInspector]
		public List<HUDNavigationElement> NavigationElements;

		private HUDNavigationCanvas _HUDNavigationCanvas;
		#endregion


		#region Main Methods
		void Awake ()
		{
			//// destroy duplicate instances
			//if (_Instance != null) {
			//	Destroy (this.gameObject);
			//	return;
			//}

			//// dont destroy on load
			//if (KeepAliveOnLoad)
			//    DontDestroyOnLoad (this.gameObject);

			_Instance = this;
		}


		protected virtual void Start ()
		{
            if (PlayerCamera == null)
                PlayerCamera = Camera.main;
            if (PlayerController == null)
                PlayerController = GameObject.FindWithTag("Player").transform;

            // assign references
            if (_HUDNavigationCanvas == null) {
				_HUDNavigationCanvas = HUDNavigationCanvas.Instance;

				// check if HUDNavigationCanvas exists
				if (_HUDNavigationCanvas == null) {
					Debug.LogError ("HUDNavigationCanvas not found in scene!");
					this.enabled = false;
					return;
				}
			}

			// enable the system
			EnableSystem(isEnabled);

			// init all components
			InitAllComponents ();
		}


		void Update ()
		{
			if (UpdateMode == _UpdateMode.Update)
				UpdateAllComponents ();
		}


		void LateUpdate ()
		{
			if (UpdateMode == _UpdateMode.LateUpdate)
				UpdateAllComponents ();
		}


		/// <summary>
		/// Enable / Disable the entire system at runtime.
		/// </summary>
		/// <param name="value">value</param>
		public void EnableSystem (bool value)
		{
			// enable/disable system
			isEnabled = value;

			// enable/disable HNS canvas if value has changed
			if (_HUDNavigationCanvas != null && isEnabled != _HUDNavigationCanvas.isEnabled)
				_HUDNavigationCanvas.EnableCanvas (isEnabled);

			// try to automatically assign the player camera and transform if possible
			if (PlayerCamera == null) {
				HNSPlayerCamera hnsCamera = GameObject.FindObjectOfType<HNSPlayerCamera> ();
				if (hnsCamera != null)
					PlayerCamera = hnsCamera.GetComponent<Camera> ();
				else
					PlayerCamera = Camera.main;
				if (PlayerCamera == null)
					Debug.LogError("[HUDNavigationSystem] Player camera unassigned. Assign camera to resume system!");
			}
			if (PlayerController == null) {
				HNSPlayerController hnsTransform = GameObject.FindObjectOfType<HNSPlayerController> ();
				if (hnsTransform != null)
					PlayerController = hnsTransform.gameObject.transform;
                if (PlayerController == null)
                {
                    if (SceneManager.GetActiveScene().buildIndex == 0 || SceneManager.GetActiveScene().buildIndex == 1)
                    {
                        return;
                    }
                    else
                    {
                        PlayerController = GameObject.FindWithTag("Player").transform;
                    }
                   
                   // Debug.LogError("[HUDNavigationSystem] Player transform unassigned. Assign transform to resume system!");
                }              
               
			}

			// refresh references
			RefreshPlayerReferences ();
		}


		/// <summary>
		/// Change the currently assigned player camera at runtime.
		/// </summary>
		/// <param name="playerCamera">Player Camera.</param>
		public void ChangePlayerCamera (Camera playerCamera)
		{
			if (playerCamera == null || playerCamera == PlayerCamera)
				return;

			PlayerCamera = playerCamera;
			RefreshPlayerReferences ();
		}


		/// <summary>
		/// Change the currently assigned player controller at runtime.
		/// </summary>
		/// <param name="playerController">Player Controller.</param>
		public void ChangePlayerController (Transform playerController)
		{
			if (playerController == null || playerController == PlayerController)
				return;

			PlayerController = playerController;
			RefreshPlayerReferences ();
		}


		/// <summary>
		/// Add a navigation element to the collection.
		/// </summary>
		/// <param name="element">Element.</param>
		public void AddNavigationElement (HUDNavigationElement element)
		{
			if (element == null)
				return;

			// add element, if it doesn't exist yet
			if (!NavigationElements.Contains (element))
				NavigationElements.Add (element);
		}


		/// <summary>
		/// Remove a navigation element from the collection.
		/// </summary>
		/// <param name="element">Element.</param>
		public void RemoveNavigationElement (HUDNavigationElement element)
		{
			if (element == null)
				return;

			// remove element from list
			NavigationElements.Remove (element);
		}	


		/// <summary>
		/// Enable / Disable the compass bar feature at runtime.
		/// </summary>
		/// <param name="value">value</param>
		public void EnableCompassBar (bool value)
		{
			if (useCompassBar != value) {
				useCompassBar = value;
				_HUDNavigationCanvas.ShowCompassBar (value);
			}
		}


		/// <summary>
		/// Enable / Disable the indicator feature at runtime.
		/// </summary>
		/// <param name="value">value</param>
		public void EnableIndicators (bool value)
		{
			if (useIndicators != value) {
				useIndicators = value;
				_HUDNavigationCanvas.ShowIndicators (value);
			}
		}		
		#endregion


		#region Utility Methods
		void InitAllComponents ()
		{
			if (_HUDNavigationCanvas == null)
				return;			

			// init compass bar
			if (useCompassBar)
				_HUDNavigationCanvas.InitCompassBar ();
			else
				_HUDNavigationCanvas.ShowCompassBar (false);

			// init indicators
			if (useIndicators)
				_HUDNavigationCanvas.InitIndicators ();
			else
				_HUDNavigationCanvas.ShowIndicators (false);		
			
		}


		protected virtual void UpdateAllComponents ()
		{
			// return, if system is disabled
			if (!isEnabled)
				return;

			// return, if references are missing
			if (PlayerCamera == null || PlayerController == null)
				return;
			
			// update navigation elements
			UpdateNavigationElements ();

			// get rotation reference
			Transform rotationReference = GetRotationReference ();	

			// update compass bar
			if (useCompassBar)
				_HUDNavigationCanvas.UpdateCompassBar (rotationReference);
			
		}


		protected void UpdateNavigationElements ()
		{
			if (_HUDNavigationCanvas == null || NavigationElements.Count <= 0)
				return;

			// update navigation elements
			foreach (HUDNavigationElement element in NavigationElements) {
				if (element == null)
					continue;

				// check if element is active
				if (!element.IsActive) {
					// disable all marker instances				
					element.SetMarkerActive (NavigationElementType.CompassBar, false);				
					element.SetIndicatorActive (false);
					// skip the element
					continue;
				}

				// cache element values
				Vector3 _worldPos = element.GetPosition ();
				Vector3 _screenPos = PlayerCamera.WorldToScreenPoint (_worldPos);
				float _distance = element.GetDistance (PlayerController.transform);				

				// update compass bar
				if (useCompassBar && element.CompassBar != null)
					UpdateCompassBarElement (element, _screenPos, _distance);

				// update indicator
				if (useIndicators && element.Indicator != null)
					UpdateIndicatorElement (element, _screenPos, _distance);				
			}
		}


		protected Transform GetRotationReference ()
		{
			return (RotationReference == _RotationReference.Camera) ? PlayerCamera.transform : PlayerController;
		}


		void OnDrawGizmos ()
		{
			#if UNITY_EDITOR
			if (PlayerController == null || Selection.activeGameObject != this.gameObject)
				return;		
			#endif
		}


		void RefreshPlayerReferences ()
		{
			if (_HUDNavigationCanvas == null)
				return;

			// check for missing / newly assigned player references
			if (PlayerCamera == null || PlayerController == null)
				_HUDNavigationCanvas.EnableCanvas (false); // keep system enabled, but disable canvas
			else if (isEnabled && !_HUDNavigationCanvas.isEnabled)
				_HUDNavigationCanvas.EnableCanvas (true); // re-enable canvas, because all missing references were assigned
		}
		#endregion


	


		#region CompassBar Methods
		void UpdateCompassBarElement (HUDNavigationElement element, Vector3 screenPos, float distance)
		{			
			// check if element is hidden within the compass bar
			if (element.hideInCompassBar) {
				element.SetMarkerActive (NavigationElementType.CompassBar, false);
				return;
			}

			// check distance
			if (distance > compassBarRadius && !element.ignoreCompassBarRadius) {
				element.SetMarkerActive (NavigationElementType.CompassBar, false);

				// invoke events
				if (element.IsInCompassBarRadius) {
					element.IsInCompassBarRadius = false;
					element.OnLeaveRadius.Invoke (element, NavigationElementType.CompassBar);
				}
				return;
			}

			// invoke events
			if (!element.IsInCompassBarRadius) {
				element.IsInCompassBarRadius = true;
				element.OnEnterRadius.Invoke (element, NavigationElementType.CompassBar);
			}

			// set marker position
			if (screenPos.z <= 0) {
				// hide marker and skip element
				element.SetMarkerActive (NavigationElementType.CompassBar, false);
				return;
			}

			// show compass bar distance?
			element.ShowCompassBarDistance ((int)distance);

			// set marker active
			element.SetMarkerActive (NavigationElementType.CompassBar, true);

			// set marker position
			element.SetMarkerPosition (NavigationElementType.CompassBar, screenPos, _HUDNavigationCanvas.CompassBar.ElementContainer);
		}
		#endregion


		#region Indicator Methods
		protected virtual void UpdateIndicatorElement (HUDNavigationElement element, Vector3 screenPos, float distance)
		{
			if (useIndicators && element.showIndicator) {
				// check indicator distance
				if ((distance > indicatorRadius && !element.ignoreIndicatorRadius)) {
					element.SetIndicatorActive (false);

					// invoke events
					if (element.IsInIndicatorRadius) {
						element.IsInIndicatorRadius = false;
						element.OnLeaveRadius.Invoke (element, NavigationElementType.Indicator);
					}
				} else {
					// check if element is visible on screen
					bool _isElementOnScreen = element.IsVisibleOnScreen (screenPos);
					if (!_isElementOnScreen) {
						if (useOffscreenIndicators && element.showOffscreenIndicator) {
							// flip if indicator is behind us
							if (screenPos.z < 0f) {
								screenPos.x = Screen.width - screenPos.x;
								screenPos.y = Screen.height - screenPos.y;
							}

							// calculate off-screen position/rotation
							Vector3 screenCenter = new Vector3 (Screen.width, Screen.height, 0f) / 2f;
							screenPos -= screenCenter;
							float angle = Mathf.Atan2 (screenPos.y, screenPos.x);
							angle -= 90f * Mathf.Deg2Rad;
							float cos = Mathf.Cos (angle);
							float sin = -Mathf.Sin (angle);
							float cotangent = cos / sin;
							screenPos = screenCenter + new Vector3 (sin * 50f, cos * 50f, 0f);

							// is indicator inside the defined bounds?
							float offset = Mathf.Min (screenCenter.x, screenCenter.y);
							offset = Mathf.Lerp (0f, offset, indicatorOffscreenBorder);
							Vector3 screenBounds = screenCenter - new Vector3 (offset, offset, 0f);
							float boundsY = (cos > 0f) ? screenBounds.y : -screenBounds.y;
							screenPos = new Vector3 (boundsY / cotangent, boundsY, 0f);

							// when out of bounds, get point on appropriate side
							if (screenPos.x > screenBounds.x) // out => right
								screenPos = new Vector3 (screenBounds.x, screenBounds.x * cotangent, 0f);
							else if (screenPos.x < -screenBounds.x) // out => left
								screenPos = new Vector3 (-screenBounds.x, -screenBounds.x * cotangent, 0f);
							screenPos += screenCenter;

							// update indicator rotation
							element.SetIndicatorOffscreenRotation (Quaternion.Euler (0f, 0f, angle * Mathf.Rad2Deg));
						} else {
							// hide indicator offscreen
							element.SetIndicatorActive (false);
							return;
						}
					}

					// show indicator distance?
					element.ShowIndicatorDistance (_isElementOnScreen, (int)distance);

					// set indicator on/offscreen
					element.SetIndicatorOnOffscreen (_isElementOnScreen);

					// update indicator values
					element.SetIndicatorPosition (screenPos, _HUDNavigationCanvas.Indicator.ElementContainer);
					element.SetIndicatorScale (useIndicatorScaling, distance, indicatorScaleRadius, indicatorMinScale);
					element.SetIndicatorFade (useIndicatorFading, distance, indicatorFadeRadius, indicatorMinFade);
					element.SetIndicatorActive ((indicatorHideDistance > 0f && !element.ignoreIndicatorHideDistance) ? distance > indicatorHideDistance : true);

					// invoke events
					if (!element.IsInIndicatorRadius) {
						element.IsInIndicatorRadius = true;
						element.OnEnterRadius.Invoke (element, NavigationElementType.Indicator);
					}
				}
			} else {
				element.SetIndicatorActive (false);
			}
		}
		#endregion


	


		#region Configuration Methods
		/// <summary>
		/// Applies a new scene configuration.
		/// </summary>
		/// <param name="config">Scene Configuration.</param>
		public void ApplySceneConfiguration (HNSSceneConfiguration config)
		{
			if (config == null)
				return;			

			// override compass bar settings
			if (config.overrideCompassBarSettings) {
				// compass bar usage changed?
				if (_HUDNavigationCanvas != null && this.useCompassBar != config.useCompassBar)
					_HUDNavigationCanvas.ShowCompassBar (config.useCompassBar);
				
				this.useCompassBar = config.useCompassBar;
				this.compassBarRadius = config.compassBarRadius;
			}

			// override indicator settings
			if (config.overrideIndicatorSettings) {
				// indicator usage changed?
				if (_HUDNavigationCanvas != null && this.useIndicators != config.useIndicators)
					_HUDNavigationCanvas.ShowIndicators (config.useIndicators);
				
				this.useIndicators = config.useIndicators;
				this.indicatorRadius = config.indicatorRadius;
				this.indicatorHideDistance = config.indicatorHideDistance;
				this.useOffscreenIndicators = config.useOffscreenIndicators;
				this.indicatorOffscreenBorder = config.indicatorOffscreenBorder;
				this.useIndicatorScaling = config.useIndicatorScaling;
				this.indicatorScaleRadius = config.indicatorScaleRadius;
				this.indicatorMinScale = config.indicatorMinScale;
				this.useIndicatorFading = config.useIndicatorFading;
				this.indicatorFadeRadius = config.indicatorFadeRadius;
				this.indicatorMinFade = config.indicatorMinFade;
			}			
		}
		#endregion
	}


	#region Subclasses
	[System.Serializable]
	public enum _RotationReference
	{
		Camera, Controller
	}


	[System.Serializable]
	public enum _UpdateMode
	{
		Update, LateUpdate
	}


	[System.Serializable]
	public enum RadarModes
	{
		RotateRadar, RotatePlayer
	}


	[System.Serializable]
	public enum MinimapModes
	{
		RotateMinimap, RotatePlayer
	}
	#endregion
}
