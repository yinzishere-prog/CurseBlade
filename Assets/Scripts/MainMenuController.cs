using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    private const int START_INDEX = 0;
    private const int CONTROLS_INDEX = 1;
    private const int EXIT_INDEX = 2;

    private const float INPUT_DELAY = 0.2f;

    private static readonly Color SELECTED_COLOR = Color.red;
    private static readonly Color NORMAL_COLOR = Color.white;

    [SerializeField] private RectTransform selector;
    [SerializeField] private TMP_Text[] menuItems;

    private int currentIndex;
    private float lastInputTime;

    private void Start()
    {
        currentIndex = START_INDEX;
        UpdateSelector();
    }

    private void Update()
    {
        HandleNavigation();
        HandleSelection();
    }

    private void HandleNavigation()
    {
        if (Time.time < lastInputTime + INPUT_DELAY)
        {
            return;
        }

        bool moveUpPressed =
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow);

        bool moveDownPressed =
            Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.DownArrow);

        float verticalInput = Input.GetAxisRaw("Vertical");

        if (moveUpPressed || verticalInput > 0.5f)
        {
            MoveUp();
            lastInputTime = Time.time;
        }
        else if (moveDownPressed || verticalInput < -0.5f)
        {
            MoveDown();
            lastInputTime = Time.time;
        }
    }

    private void HandleSelection()
    {
        bool keyboardSelect =
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return);

        bool gamepadSelect =
            Input.GetButtonDown("Submit");

        if (keyboardSelect || gamepadSelect)
        {
            Select();
        }
    }

    private void MoveUp()
    {
        currentIndex--;

        if (currentIndex < 0)
        {
            currentIndex = menuItems.Length - 1;
        }

        UpdateSelector();
    }

    private void MoveDown()
    {
        currentIndex++;

        if (currentIndex >= menuItems.Length)
        {
            currentIndex = 0;
        }

        UpdateSelector();
    }

    private void UpdateSelector()
    {
        if (menuItems.Length == 0)
        {
            return;
        }

        selector.position = new Vector3(
            selector.position.x,
            menuItems[currentIndex].transform.position.y,
            selector.position.z);

        for (int index = 0; index < menuItems.Length; index++)
        {
            menuItems[index].color = NORMAL_COLOR;
            menuItems[index].fontStyle = FontStyles.Normal;
        }

        menuItems[currentIndex].color = SELECTED_COLOR;
        menuItems[currentIndex].fontStyle = FontStyles.Bold;
    }

    private void Select()
    {
        switch (currentIndex)
        {
            case START_INDEX:
                GameManager.Instance.LoadSceneWithTransition("Intro");
                break;

            case CONTROLS_INDEX:
                GameManager.Instance.LoadSceneWithTransition("Controls");
                break;

            case EXIT_INDEX:
                Application.Quit();
                break;
        }
    }
}