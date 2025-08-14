/** 
    USING https://github.com/keenanwoodall/Deform
    Copyright (c) 2019 Keenan Woodall
**/

using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;
using UnityEngine.SceneManagement;

namespace Deform
{
	/// <summary>
	/// The implementation of IDeformable meant for deforming a MeshFilter or SkinnedMeshRenderer's mesh.
	/// </summary>
	[ExecuteAlways, DisallowMultipleComponent]
	[HelpURL("https://github.com/keenanwoodall/Deform/wiki/Deformable")]
	public class DeformableSurrogate : MonoBehaviour
	{
		/// <summary>
		/// Assigning Auto sets Manager to the default manager.
		/// Assigning Stop resets data and mesh and prevents prescheduling, scheduling and applying.
		/// Assigning Custom sets Manager to null.
		/// </summary>
		public UpdateMode UpdateMode
		{
			get => updateMode;
			set
			{
				switch (value)
				{
					case UpdateMode.Auto:
						if (Application.isPlaying)
						{

						}
						break;
					case UpdateMode.Stop:
						Complete();
						data.ResetData(DataFlags.All);
						ResetMesh();
						break;
					case UpdateMode.Custom:
						Complete();
						break;
				}
				updateMode = value;
			}
		}

		public CullingMode CullingMode
		{
			get => cullingMode;
			set => cullingMode = value;
		}
		public NormalsRecalculation NormalsRecalculation
		{
			get => normalsRecalculation;
			set => normalsRecalculation = value;
		}
		public BoundsRecalculation BoundsRecalculation
		{
			get => boundsRecalculation;
			set => boundsRecalculation = value;
		}
		public ColliderRecalculation ColliderRecalculation
		{
			get => colliderRecalculation;
			set => colliderRecalculation = value;
		}
		public MeshCollider MeshCollider
		{
			get => meshCollider;
			set => meshCollider = value;
		}
		public Bounds CustomBounds
		{
			get => customBounds;
			set => customBounds = value;
		}

		public DataFlags ModifiedDataFlags => lastModifiedDataFlags;
		public virtual UpdateFrequency UpdateFrequency => UpdateFrequency.Default;

		public bool assignOriginalMeshOnDisable = true;

		[SerializeField, HideInInspector] protected UpdateMode updateMode = UpdateMode.Auto;
		[SerializeField, HideInInspector] protected CullingMode cullingMode = CullingMode.DontUpdate;
		[SerializeField, HideInInspector] protected NormalsRecalculation normalsRecalculation = NormalsRecalculation.Auto;
		[SerializeField, HideInInspector] protected BoundsRecalculation boundsRecalculation = BoundsRecalculation.Auto;
		[SerializeField, HideInInspector] protected ColliderRecalculation colliderRecalculation = ColliderRecalculation.None;
		[SerializeField, HideInInspector] protected MeshCollider meshCollider;

		[SerializeField, HideInInspector] protected MeshData data;
		[SerializeField, HideInInspector] protected Bounds customBounds = new Bounds(Vector3.zero, Vector3.one * 0.5f);

		[HideInInspector] protected DeformableManager manager;
		protected JobHandle handle;

		protected DataFlags currentModifiedDataFlags = DataFlags.None;
		protected DataFlags lastModifiedDataFlags = DataFlags.None;

		protected virtual void OnEnable()
		{
			AllocateData();

#if UNITY_EDITOR
			UnityEditor.SceneManagement.EditorSceneManager.sceneSaving += OnSceneSaving;
#endif

			InitializeData();
		}

		protected virtual void OnDisable()
		{
			Complete();
			DisposeData();

#if UNITY_EDITOR
			UnityEditor.SceneManagement.EditorSceneManager.sceneSaving -= OnSceneSaving;
#endif
		}

#if UNITY_EDITOR
		private void OnSceneSaving(Scene scene, string path)
		{
			data?.Target?.SetMesh(data.OriginalMesh);
		}
#endif

		private void OnBecameVisible()
		{
			#if UNITY_EDITOR
			if (!Application.isPlaying)
				ForceImmediateUpdate();
			#endif

		}

		/// <summary>
		/// Initializes mesh data.
		/// </summary>
		public virtual void AllocateData()
		{
			// Don't create a new instance if one already exists because it'll will lose any serialized data from the previous instance.
			if (data == null)
				data = new MeshData();
			data.Initialize(gameObject);
		}

		public virtual void InitializeData()
		{
#if UNITY_EDITOR
			if (!Application.isPlaying && handle.IsCompleted)
				ForceImmediateUpdate();
#endif
		}

		/// <summary>
		/// Disposed mesh data.
		/// </summary>
		public virtual void DisposeData()
		{
			data.Dispose(assignOriginalMeshOnDisable);
		}

#if UNITY_EDITOR
		protected void Update()
		{
			if (!Application.isPlaying)
			{
			}
		}
#endif
		protected bool IsVisible() => data.Target.GetRenderer().isVisible;

		/// <summary>
		/// Sends native mesh data to the mesh, updates the mesh collider if required and then resets the native mesh data.
		/// </summary>
		public virtual void ApplyData(bool ignoreCullingMode)
		{
			if (!CanUpdate())
				return;

			data.ApplyData(currentModifiedDataFlags | lastModifiedDataFlags);

			if (BoundsRecalculation == BoundsRecalculation.Custom)
				data.DynamicMesh.bounds = CustomBounds;

			if (ColliderRecalculation == ColliderRecalculation.Auto)
				RecalculateMeshCollider();

			ResetDynamicData();
		}

		public void ApplyData() => ApplyData(false);

		/// <summary>
		/// Copies the original mesh data to the mesh.
		/// </summary>
		public void ResetMesh()
		{
			data.ApplyOriginalData();
		}

		/// <summary>
		/// Completes any scheduled work.
		/// </summary>
		public void Complete()
		{
			handle.Complete();
		}

		public void ForceImmediateUpdate()
		{
			ApplyData(true);
		}

		/// <summary>
		/// Sends the original native mesh data to the dynamic mesh data.
		/// </summary>
		protected void ResetDynamicData()
		{
			data.ResetData(currentModifiedDataFlags);

			lastModifiedDataFlags = currentModifiedDataFlags;
			currentModifiedDataFlags = DataFlags.None;
		}

		/// <summary>
		/// Updates the mesh collider, if it exists.
		/// </summary>
		public void RecalculateMeshCollider()
		{
			if (MeshCollider != null)
				MeshCollider.sharedMesh = GetMesh();
		}

		/// <summary>
		/// Returns true if this deformable can update.
		/// </summary>
		public bool CanUpdate()
		{
			return handle.IsCompleted && (UpdateMode == UpdateMode.Auto || UpdateMode == UpdateMode.Custom) && isActiveAndEnabled && data.EnsureData();
		}

		public void ChangeMesh(Mesh mesh)
		{
			Complete();
			data.ChangeMesh(mesh);
		}

		/// <summary>
		/// Returns the dynamic mesh.
		/// </summary>
		public Mesh GetMesh()
		{
			return data.DynamicMesh;
		}

		/// <summary>
		/// Returns the original mesh.
		/// </summary>
		public Mesh GetOriginalMesh()
		{
			return data.OriginalMesh;
		}

		public Mesh GetCurrentMesh()
		{
			return data.Target.GetMesh();
		}

		/// <summary>
		/// Returns the target's renderer.
		/// </summary>
		/// <returns></returns>
		public Renderer GetRenderer()
		{
			return data.Target.GetRenderer();
		}

		/// <summary>
		/// Returns true if the target exists.
		/// </summary>
		public bool HasTarget()
		{
			return data.Target.Exists();
		}
	}
}
