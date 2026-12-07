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
    public GameObject roomCurrentlyIn;
    public GameObject roomToMove;

    [Header ("References")]    
    public RoomManager roomManager;
    void Start()
    {
        roomManager = FindFirstObjectByType<RoomManager>();
    }
}
