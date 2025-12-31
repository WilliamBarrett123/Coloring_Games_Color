using System;
using System.Collections.Generic;
using UnityEngine;

public class MainThreadDispatcher : MonoBehaviour
{
	private static MainThreadDispatcher instance;

	private readonly Queue<Action> actions;

	public static MainThreadDispatcher Instance => null;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Enqueue(Action action)
	{
	}
}
