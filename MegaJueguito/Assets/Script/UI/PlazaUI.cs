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

    bool withWolf;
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

    private void OnDisable()
    {
        interactAction?.Disable();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (withWolf && interactAction != null && interactAction.WasPressedThisFrame())
        {
            Debug.Log("Esta listo para cambiar de scena");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            eButton.SetActive(true);
            withWolf = true;
        }
    }

}
