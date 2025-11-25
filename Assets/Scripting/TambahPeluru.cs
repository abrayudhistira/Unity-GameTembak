using UnityEngine;
using UnityEngine.InputSystem;

public class TambahPeluru : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Peluru;

    public InputActionAsset inputActions;

    public InputAction tembakAction;

    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    void Start()
    {
        tembakAction = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        if (tembakAction.IsPressed())
        {
            Tembak();  
        }
    }

    void Tembak() 
    {
        Instantiate(Peluru, transform.position, Peluru.transform.rotation);
    }
}
