using UnityEngine;
public enum TutorialState
{
    Deactivated,
    Move,
    Pirate,
    Final
}

public class TutorialController : MonoBehaviour
{
    public GameObject MoveTutorial;
    public GameObject PirateTutorial;
    public GameObject FinalTutorial;
    public Timer Timer;
    public Police[] policeList;
    private TutorialState state = TutorialState.Deactivated;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (state == TutorialState.Move) { 
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)){
                MoveTutorial.gameObject.SetActive(false);
                PirateTutorial.gameObject.SetActive(true);
                state = TutorialState.Pirate;
            }
        }

    }
    public void ActivateTutorial()
    {
        MoveTutorial.SetActive(true);
        state = TutorialState.Move;
    }
    public void ActivateAvoidTutorial()
    {
        if (state == TutorialState.Pirate) { 
            PirateTutorial.SetActive(false);
            FinalTutorial.SetActive(true);
            Timer.timerActive = true;
        }
        foreach (Police police in policeList) police.gameObject.SetActive(true);
    }
}
