using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject missionSelectPanel;
    public GameObject infoPanel; // Added the new Info Panel

    [Header("Mission UI Elements")]
    public TMP_Text dayTitleText;
    public TMP_Text dayStoryText;
    public GameObject beginButton;

    private int selectedDay = 1;

    void Start()
    {
        // Reset everything to the main menu on start
        mainMenuPanel.SetActive(true);
        missionSelectPanel.SetActive(false);
        infoPanel.SetActive(false);
    }

    // --- MAIN MENU NAVIGATION ---

    public void OpenMissionSelect()
    {
        mainMenuPanel.SetActive(false);
        missionSelectPanel.SetActive(true);

        dayTitleText.text = "Select a Day";
        dayStoryText.text = "";
        beginButton.SetActive(false);
    }

    public void CloseMissionSelect()
    {
        missionSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Opens the combined How to Play & Credits screen
    public void OpenInfoPanel()
    {
        mainMenuPanel.SetActive(false);
        infoPanel.SetActive(true);
    }

    // Closes the Info screen and goes back to the main menu
    public void CloseInfoPanel()
    {
        infoPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit!");
        Application.Quit();
    }

    // --- MISSION SELECT LOGIC ---

    public void SelectDay(int dayNumber)
    {
        selectedDay = dayNumber;
        dayTitleText.text = "Day " + selectedDay;
        beginButton.SetActive(true);

        switch (selectedDay)
        {
            case 1:
                dayStoryText.text = "They told us this was a standard reconnaissance drop. Just get in, secure the perimeter, and wait for extraction. They lied. We didn't even make it past the first hour before the ambush hit. I watched my entire squad get torn apart in this god damn fog. When I keyed my radio for backup, Command just... cut the feed. I've been walking for hours, praying the Alpha bunker would have survivors, or at least a working comms relay. But the blast doors are rusted open. It's completely dead inside. I'm entirely on my own now. \nTo make matters worse, the noise from the drop attracted things. The old intel logs called them Vermin. Disgusting, fast-moving things that charge straight out of the mist. They don't hide or stalk, they hunt in a pack. If I see one rushing down the street at me, I need to make sure I got all the bullets and drop them quickly before they get any closer. And if one of those things manages to grab me... I just have to fight like hell to break its grip before it's over.";
                break;
            case 2:
                dayStoryText.text = "Bravo bunker was a ghost town, just like the first. Command really left us all to die out here. The fog is getting thicker, now I'm seeing what folks call them the Fright. They don't have eyes, but their hearing is unnaturally sharp. Every time I fire my weapon, the echo acts like a dinner bell. I hope I won't miss, or else the noise will bring them right to my throat. \nThe intel report from yesterday also came with a warning: 'Pay attention to your surrounding sounds. If you hear any rushing noise, aim toward the sound and fire before you see it. But remember… sound can be deceiving, will you really trust your ears?'";
                break;
            case 3:
                dayStoryText.text = "Made it to Charlie bunker. Found a few military cots covered in blood, but no survivors. The isolation is getting to me. Or maybe it's that thing in the distance... the Watcher. It just stands at the edge of the fog, staring. If I look away, it gets more comfortable. It usually waits for me to let my guard down to attack. The only way to survive is to aim my weapon and stare right back into its eyes until it gets bored.";
                break;
            case 4:
                dayStoryText.text = "Delta bunker. Empty again. For a second, I thought I saw another survivor out there. God, I want to believe I'm not the only one left. But you can't trust anything in this fog. The Uninvited mimic us. They slip right up next to you, looking like a fellow civillian. But if you watch them closely, their face... shifts. If I see something is wrong, I can't hesitate. I have to put a bullet in it immediately.";
                break;
            case 5:
                dayStoryText.text = "This is it. The final extraction bunker. If this one is empty... then this street will officially be my grave. The air feels too heavy today. There are stories about something out here called Homesick, trying to find its way back aimlessly. A Behemoth so massive you can't even see its face in the fog, you just hear the deafening stomps. You can't fight it. If the earth starts shaking, I have to freeze completely. One step, and it will crush me.";
                break;
        }
    }

    public void BeginGame()
    {
        // This dynamically loads "day1", "day2", "day3", etc. based on the button you clicked!
        string sceneToLoad = "day" + selectedDay;

        Debug.Log("Loading Scene: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }
}