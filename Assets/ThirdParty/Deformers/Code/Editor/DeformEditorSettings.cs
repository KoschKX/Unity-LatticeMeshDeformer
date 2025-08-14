using UnityEngine;
using UnityEditor;

namespace DeformEditor
{
	public static class DeformEditorSettings
	{
		[InitializeOnLoadMethod]
		private static void EnsureSettingsAsset ()
		{

		}

		/* KOSCH HERE */
			public static Color SolidHandleColor = Color.red;
			public static Color LightHandleColor = Color.red;
			public static float DottedLineSize = 5f;
			public static float ScreenspaceSliderHandleCapSize = 0.0275f;
			public static float ScreenspaceHandleCapSize = 0.0275f;
			public static float ScreenspaceAngleHandleSize = 1.25f;
			public static float ScreenspaceLatticeCapSize = 0.035f;
			public static float ScreenspaceLatticeHandleCapSize = 0.035f;
			public static bool ModelsReadableByDefault = true;
			public static BuildStrippingMode BuildStrippingMode = BuildStrippingMode.NoStripping;

		/*
		private static DeformEditorSettingsAsset settingsAsset;
		public static DeformEditorSettingsAsset SettingsAsset
		{
			get
			{
				EnsureSettingsAsset ();
				return settingsAsset;
			}
		}

		public static Color SolidHandleColor
		{
			get => solidHandleColor;
			set
			{
				solidHandleColor = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}
		public static Color LightHandleColor
		{
			get => lightHandleColor;
			set
			{
				lightHandleColor = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}

		public static float DottedLineSize
		{
			get => dottedLineSize;
			set
			{
				dottedLineSize = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}
		public static float ScreenspaceSliderHandleCapSize
		{
			get => screenspaceHandleCapSize;
			set
			{
				screenspaceHandleCapSize = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}
		public static float ScreenspaceAngleHandleSize
		{
			get => screenspaceAngleHandleSize;
			set
			{
				screenspaceAngleHandleSize = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}
		public static float ScreenspaceLatticeHandleCapSize
		{
			get => screenspaceLatticeCapSize;
			set
			{
				screenspaceLatticeCapSize = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}

		public static bool ModelsReadableByDefault
		{
			get => modelsReadableByDefault;
			set
			{
				modelsReadableByDefault = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}

		public static BuildStrippingMode BuildStrippingMode
		{
			get => buildStripping;
			set
			{
				buildStripping = value;
				EditorUtility.SetDirty (SettingsAsset);
			}
		}

		public static void SelectSettingsAsset ()
		{
			Selection.activeObject = SettingsAsset;
		}

		[MenuItem ("Window/Deform/Settings", priority = 10000)]
		[MenuItem ("Tools/Deform/Settings", priority = 10000)]
		public static void ShowWindow ()
		{
			SelectSettingsAsset();
			EditorApplication.ExecuteMenuItem("Window/General/Inspector");
		}
		*/

	}
}
