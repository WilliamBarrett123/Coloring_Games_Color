using PaintCraft.Controllers;
using UnityEngine;

public class ApplePencilInputHandler : MonoBehaviour
{
	public static ApplePencilInputHandler instance;

	[SerializeField]
	private Camera mainCamera;

	private bool allowInput;

	private float _pressure;

	public PenState penState;

	public static bool penStarted;

	private CanvasController Canvas;

	public static bool wasUsingFinger;

	public static bool wasBeginCalledUsingFinger;

	public static Vector2 LastFingerPos;

	private void Awake()
	{
	}

	public void AllowRunUpdateLoop(bool status)
	{
	}

	private void Update()
	{
	}
}
