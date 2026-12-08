using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerManager : MonoBehaviour
{
    [Header ("Player Data")]
    public string playerName;
    public int xPosition;
    public int yPosition;
    public GameObject roomCurrentlyIn;
    public GameObject roomToMove;

    [Header ("References")]
    public RoomManager roomManager;

    [Header ("Room Select")]
    public GameObject roomSelect;
    void Start()
    {
        roomManager = FindFirstObjectByType<RoomManager>();
    }
}
