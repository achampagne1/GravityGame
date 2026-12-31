using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using System.Reflection;
using UnityEngine.Rendering.Universal;
using System.Linq;
using System;

public struct UIFrame
{
    public Texture2D frame;
    public float holdTime;
}

public class UIAnimation
{
    private VisualElement visualElement;
    private List<UIFrame> frames = new List<UIFrame>();
    private Coroutine animationCoroutine;
    private bool running = false;
    private int frameIndex;

    public UIAnimation(VisualElement visualElement)
    {
        this.visualElement = visualElement;
    }

    public void addFrame(Texture2D frame, float holdTime)
    {
        frames.Add(new UIFrame { frame = frame, holdTime = holdTime });
    }

    public void startAnimation()
    {
        if(frames.Count == 0)
        {
            Debug.LogWarning("No frames added to the animation.");
            return;
        }

        if (running)
        {
            return;
        }

        running = true;
        if (animationCoroutine == null)
        {
            animationCoroutine = UIHandler.instance.StartCoroutine(animateFrames());
        }
    }

    public void stopAnimation()
    {
        running = false;

        if(animationCoroutine != null)
        {
            UIHandler.instance.StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private IEnumerator animateFrames()
    {
        while (true)
        {
            frameIndex = (frameIndex + 1) % frames.Count;
            UIFrame currentFrame = frames[frameIndex];
            visualElement.style.backgroundImage =
                    new StyleBackground(currentFrame.frame);
            yield return new WaitForSeconds(currentFrame.holdTime);
        }
    }
}

public class UIHandler : MonoBehaviour
{
    //game variables
    public float movePercent = 0f;
    private float parentTop = 0f;
    private float healthBuffer = 0f;
    private float fuelBuffer = 0f;
    private bool pauseOpen = false;
    private bool eClicked = false;
    private bool coroutineRunning = false;
    private bool acknowledgeComs = false;
    private bool revealOverride = false;
    private bool up = false;
    private float healthLevel = 100f;
    private float shieldLevel = 100f;
    private int leftRightFrameIndex = 0;
    [SerializeField] bool playLeftRightAnimation = false;
    [SerializeField] bool playSpaceAnimation = false;
    [SerializeField] bool playEAnimation = false;
    [SerializeField] float speed = .05f;
    [SerializeField] float shiftNum = 4f;
    [SerializeField] float screenTextScaler = 100f;
    [SerializeField] float textRevealSpeed = 1f;
    [SerializeField] float fadeSpeed = 2f;
    [SerializeField] Texture2D heartTexture;
    [SerializeField] Texture2D heartBrokenTexture;
    [SerializeField] List<Texture2D> leftRightFrames = new List<Texture2D>();
    [SerializeField] List<Texture2D> spaceFrames     = new List<Texture2D>();
    [SerializeField] List<Texture2D> eFrames         = new List<Texture2D>();


    //object creation
    public static UIHandler instance { get; private set; }
    public event Action<bool> pauseStateChanged;

    private VisualElement fuelBar;
    private VisualElement shieldBar;
    private VisualElement heartContainer;
    private VisualElement[] hearts = new VisualElement[10];
    private VisualElement warning;
    private VisualElement pauseMenu;
    //private VisualElement darken;
    //private VisualElement pauseContainer;
    //private VisualElement objectiveContainer;
    //private VisualElement exitGameButton;
    //private VisualElement overlayContainerPause;
    //private VisualElement overlayContainerEnd;
    //private VisualElement[] overlayArrayPause = new VisualElement[25];
    //private VisualElement[] overlayArrayEnd = new VisualElement[25];
    //private VisualElement endScreen;
    //private VisualElement levelComplete;
    //private VisualElement levelFailed;
    //private VisualElement comsOverlay;
    //private VisualElement textBubble;
    private VisualElement leftRight;
    private VisualElement space;
    private VisualElement e;

    private Button returnButton;
    //private Label bubbleText;

    //private Objective currentObjective;
    private InputSystemHelper escapeKey;
    //private InputSystemHelper eKey;
    //private InputSystemHelper rKey;

    //private AudioSource comsStaticAudioSource;
    //private AudioSource comsAcknowledgeAudioSource;
    //private AudioSource tabletHumAudioSource;

    //private Coroutine moveScanLinesCoroutine = null;
    //private Coroutine revealBubbleTextCoroutine = null;
    private Coroutine warningCoroutineVariable = null;

    private UIAnimation leftRightAnimation;
    private UIAnimation spaceAnimation;
    private UIAnimation eAnimation;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject); 
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        fuelBar                    = uiDocument.rootVisualElement.Q<VisualElement>("fuel");
        shieldBar                  = uiDocument.rootVisualElement.Q<VisualElement>("shield");
        heartContainer             = uiDocument.rootVisualElement.Q<VisualElement>("heartContainer");
        hearts                     = heartContainer.Query<VisualElement>("heart").ToList().ToArray();
        warning                    = uiDocument.rootVisualElement.Q<VisualElement>("warning");
        pauseMenu                  = uiDocument.rootVisualElement.Q<VisualElement>("pauseMenu");
        returnButton               = uiDocument.rootVisualElement.Q<Button>("return");
        //pauseContainer             = uiDocument.rootVisualElement.Q<VisualElement>("pauseContainer");
        //darken                     = uiDocument.rootVisualElement.Q<VisualElement>("darken");
        //exitGameButton             = uiDocument.rootVisualElement.Q<Button>("exitGameButton");
        //objectiveContainer         = uiDocument.rootVisualElement.Q<VisualElement>("text");
        //overlayContainerPause      = uiDocument.rootVisualElement.Q<VisualElement>("overlayContainer");
        //overlayArrayPause          = overlayContainerPause.Query<VisualElement>("overlay").ToList().ToArray();
        //overlayContainerEnd        = uiDocument.rootVisualElement.Q<VisualElement>("overlayContainerEnd");
        //overlayArrayEnd            = overlayContainerEnd.Query<VisualElement>("overlayEnd").ToList().ToArray();
        //endScreen                  = uiDocument.rootVisualElement.Q<VisualElement>("endScreen");
        //levelComplete              = uiDocument.rootVisualElement.Q<VisualElement>("levelComplete");
        //levelFailed                = uiDocument.rootVisualElement.Q<VisualElement>("levelFailed");
        //comsOverlay                = uiDocument.rootVisualElement.Q<VisualElement>("coms");
        //textBubble                 = uiDocument.rootVisualElement.Q<VisualElement>("textBubble");
        //bubbleText                 = uiDocument.rootVisualElement.Q<Label>("bubbleText");
        leftRight                  = uiDocument.rootVisualElement.Q<VisualElement>("leftRight");
        space                      = uiDocument.rootVisualElement.Q<VisualElement>("space");
        e                          = uiDocument.rootVisualElement.Q<VisualElement>("e");
        //pauseContainer.style.opacity = 0f;
        //objectiveContainer.style.opacity = 0f;
        //pauseMenu.style.transitionDuration = new List<TimeValue> { new TimeValue(0.25f, TimeUnit.Second) };
        //comsOverlay.style.transitionDuration = new List<TimeValue> { new TimeValue(0.25f, TimeUnit.Second) };
        escapeKey = new InputSystemHelper(Keyboard.current.escapeKey);
        //eKey = new InputSystemHelper(Keyboard.current.eKey);
        //rKey = new InputSystemHelper(Keyboard.current.rKey);
        //pauseMenu.style.top = Length.Percent(110);
        //comsStaticAudioSource = (GetComponents<AudioSource>())[0];
        //comsAcknowledgeAudioSource = (GetComponents<AudioSource>())[1];
        //tabletHumAudioSource = (GetComponents<AudioSource>())[2];

        returnButton.RegisterCallback<ClickEvent>(onReturnClicked);

        for (int i = 0; i < 10; i++)
        {
            hearts[i].style.left = Length.Percent(i*10.1f); //10.1 is the amount each heart is shifted by
        }

        warning.style.opacity = 0f;

        //exitGameButton.RegisterCallback<ClickEvent>(exitGame); //gotta figure this out

        leftRightAnimation = new UIAnimation(leftRight);
        leftRightAnimation.addFrame(leftRightFrames[0], 1f);
        leftRightAnimation.addFrame(leftRightFrames[1], .75f);
        leftRightAnimation.addFrame(leftRightFrames[0], 1f);
        leftRightAnimation.addFrame(leftRightFrames[2], .75f);

        spaceAnimation = new UIAnimation(space);
        spaceAnimation.addFrame(spaceFrames[0], 1f);
        spaceAnimation.addFrame(spaceFrames[1], .5f);
        spaceAnimation.addFrame(spaceFrames[0], .5f);
        spaceAnimation.addFrame(spaceFrames[1], 1f);

        eAnimation = new UIAnimation(e);
        eAnimation.addFrame(eFrames[0], 1f);
        eAnimation.addFrame(eFrames[1], .75f);

        List<Button> pauseButtons = pauseMenu.Query<Button>().ToList();

        foreach (Button button in pauseButtons)
        {
            button.RegisterCallback<GeometryChangedEvent>(
                createButtonResizeCallback(button)
            );
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (shieldLevel == 0 && warningCoroutineVariable == null)
            warningCoroutineVariable = StartCoroutine(warningCoroutine());
        else if (shieldLevel != 0 && warningCoroutineVariable != null)
        {
            warning.style.opacity = 0f;
            StopCoroutine(warningCoroutineVariable);
            warningCoroutineVariable = null;
        }

        if (escapeKey.wasPressedWithCooldown())
        {
            pause();
        }

        if (playLeftRightAnimation)
        {
            leftRightAnimation.startAnimation();
        }
        else
        {
            leftRightAnimation.stopAnimation();
        }

        if (playSpaceAnimation)
        {
            spaceAnimation.startAnimation();
        }
        else
        {
            spaceAnimation.stopAnimation();
        }

        if (playEAnimation)
        {
            eAnimation.startAnimation();
        }
        else
        {
            eAnimation.stopAnimation();
        }

    }

    private void exitGame(ClickEvent evt)
    {
        Application.Quit();
    }

    private void pause()
    {
        if (!pauseOpen)
        {
            Time.timeScale = 0;
            pauseMenu.visible = true;
            pauseOpen = true;
        }
        else
        {
            Time.timeScale = 1;
            pauseMenu.visible = false;
            pauseOpen = false;
        }
        pauseStateChanged?.Invoke(pauseOpen);
    }

    private void onReturnClicked(ClickEvent evt)
    {
        pause();
    }

    private IEnumerator warningCoroutine()
    {
        while (true)
        {
            float opacity = (Mathf.Sin(Time.time*fadeSpeed) + 1f) / 2f;
            warning.style.opacity = opacity;
            yield return new WaitForSeconds(.05f);
        }
    }

    public void setElementVisible(string name, bool visible)
    {
        VisualElement element = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>(name);
        if (element != null)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
        else
        {
            Debug.LogWarning($"Element with name '{name}' not found.");
        }
    }

    public void runAnimation(string name, bool run)
    {
        UIAnimation animation = this.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(this) as UIAnimation;
        if(animation == null)
        {
            return;
        }

        if (name == nameof(leftRightAnimation))
        {
            playLeftRightAnimation = run;
        }
        else if (name == nameof(spaceAnimation))
        {
            playSpaceAnimation = run;
        }
        else if (name == nameof(eAnimation))
        {
            playEAnimation = run;
        }

        if (run)
        {
            animation.startAnimation();
        }
        else
        {
            animation.stopAnimation();
        }
    }

    private EventCallback<GeometryChangedEvent> createButtonResizeCallback(Button button)
    {
        bool initialized = false;

        float initialWidth = 0f;
        float initialFontSize = 0f;

        float initialTopLeftRadius = 0f;
        float initialTopRightRadius = 0f;
        float initialBottomLeftRadius = 0f;
        float initialBottomRightRadius = 0f;

        return evt =>
        {
            float currentWidth = evt.newRect.width;

            if (currentWidth <= 0f)
                return;

            // Capture the original UXML values after the initial layout.
            if (!initialized)
            {
                initialWidth = currentWidth;

                initialFontSize = button.resolvedStyle.fontSize;

                initialTopLeftRadius = button.resolvedStyle.borderTopLeftRadius;
                initialTopRightRadius = button.resolvedStyle.borderTopRightRadius;
                initialBottomLeftRadius = button.resolvedStyle.borderBottomLeftRadius;
                initialBottomRightRadius = button.resolvedStyle.borderBottomRightRadius;

                initialized = true;
            }

            // Scale everything relative to the original button width.
            float scale = currentWidth / initialWidth;

            button.style.fontSize = initialFontSize * scale;

            button.style.borderTopLeftRadius = initialTopLeftRadius * scale;
            button.style.borderTopRightRadius = initialTopRightRadius * scale;
            button.style.borderBottomLeftRadius = initialBottomLeftRadius * scale;
            button.style.borderBottomRightRadius = initialBottomRightRadius * scale;
        };
    }

    public void setHealthValue(float health)
    {
        if (healthBuffer == health)
            return;

        healthBuffer = health;
        health -= 1;
        for(int i = 9; i > health; i--)
        {
            hearts[i].style.backgroundImage = new StyleBackground(heartBrokenTexture);
        }
    }

    public void setFuelValue(float fuelLevel)
    {
        if (fuelBuffer == fuelLevel)
            return;

        fuelBuffer = fuelLevel;
        float initialOffset = 42f; //I dont know why its this number
        float finalOffset = 54f;
        float fuelScaler = .6f;
        fuelLevel *= fuelScaler;
        fuelBar.style.width = Length.Percent(fuelLevel);
        fuelBar.style.left = Length.Percent(finalOffset - (fuelLevel / 100f) * (finalOffset - initialOffset));
    }
    public void setShieldValue(float shieldLevel)
    {
        float initialOffset = -41f; //I dont know why its this number
        float finalOffset = 46f;
        float shieldScaler = .6f;
        shieldLevel *= shieldScaler;
        shieldBar.style.width = Length.Percent(shieldLevel);
        shieldBar.style.left = Length.Percent(finalOffset - (shieldLevel / 100f) * (finalOffset - initialOffset));
        this.shieldLevel= shieldLevel;
    }
}