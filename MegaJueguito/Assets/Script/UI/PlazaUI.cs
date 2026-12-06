using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlazaUI : MonoBehaviour
{
    [SerializeField]
    string Dungeon;
    [SerializeField]
    GameObject eButton;
    [SerializeField]
    InputActionAsset playerInputActions;

    private readonly HashSet<Collider> playerCollidersInRange = new HashSet<Collider>();
    InputAction interactAction;

    private void Awake()
    {
        if (playerInputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions al PlazaUI en el Inspector.", this);
            enabled = false;
            return;
        }

        interactAction = playerInputActions.FindAction("DungeonMovement/Interact", throwIfNotFound: false);
        if (interactAction == null)
        {
            Debug.LogError("No se encontró DungeonMovement/Interact en Player.inputactions.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        interactAction?.Enable();
    }

    private void Start()
    {
        SetPromptVisible(false);
    }

    private void OnDisable()
    {
        playerCollidersInRange.Clear();
        SetPromptVisible(false);
        interactAction?.Disable();
    }

    private void Update()
    {
        if (playerCollidersInRange.Count > 0 && interactAction != null && interactAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(Dungeon);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Collider playerCollider = GetPlayerCollider(collision.collider);
        if (playerCollider == null) return;

        playerCollidersInRange.Add(playerCollider);
        SetPromptVisible(true);
    }

    private void OnCollisionExit(Collision collision)
    {
        Collider playerCollider = GetPlayerCollider(collision.collider);
        if (playerCollider == null) return;

        playerCollidersInRange.Remove(playerCollider);
        SetPromptVisible(playerCollidersInRange.Count > 0);
    }

    private static Collider GetPlayerCollider(Collider collider)
    {
        for (Transform current = collider.transform; current != null; current = current.parent)
            if (current.CompareTag("Player"))
                return collider;

        return null;
    }

    private void SetPromptVisible(bool visible)
    {
        if (eButton != null && eButton.activeSelf != visible)
            eButton.SetActive(visible);
    }
}
