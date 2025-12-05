using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Use this to BUILD the lobby UI in EDIT MODE so it persists.
/// 1. Add this script to an empty GameObject (e.g. UIBootstrapper).
/// 2. In the Inspector (NOT in Play mode), tick "Build Now".
/// 3. The Canvas + panels + buttons will be created and stay in the scene.
/// 4. Then you can delete this component if you want.
/// </summary>
[ExecuteAlways]
public class ConnectionUIBuilder : MonoBehaviour
{
    public bool buildNow = false;

    void Update()
    {
        // Only react when you toggle buildNow in Inspector
        if (!buildNow) return;

        // Reset the flag so it only runs once
        buildNow = false;

        if (Application.isPlaying)
        {
            Debug.LogWarning("Run the builder in EDIT MODE (not Play mode) so the UI is saved.");
            return;
        }

        Build();
        Debug.Log("Connection UI built in EDIT MODE. You can now remove the builder if you like.");
    }

    void Build()
    {
        // Create / find Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
        }

        // Create EventSystem if not present
        if (FindObjectOfType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // Create NetworkRoot with WifiDirectBridge
        WifiDirectBridge bridge = FindObjectOfType<WifiDirectBridge>();
        if (bridge == null)
        {
            GameObject netRoot = new GameObject("NetworkRoot");
            bridge = netRoot.AddComponent<WifiDirectBridge>();
        }

        // Root for ConnectionUI
        GameObject uiRoot = new GameObject("ConnectionUIRoot");
        uiRoot.transform.SetParent(canvas.transform, false);
        ConnectionUI connectionUI = uiRoot.AddComponent<ConnectionUI>();

        // Panels
        GameObject panelMain = CreatePanel("Panel_MainMenu", canvas.transform, new Color(0.9f, 0.9f, 0.9f, 1f));
        GameObject panelHost = CreatePanel("Panel_Host", canvas.transform, new Color(0.93f, 0.95f, 1f, 1f));
        GameObject panelClient = CreatePanel("Panel_Client", canvas.transform, new Color(1f, 0.95f, 0.93f, 1f));

        panelMain.SetActive(true);
        panelHost.SetActive(false);
        panelClient.SetActive(false);

        // ------ Main Menu UI ------
        var title = CreateText("Text_Title", panelMain.transform, "Rock Paper Scissors", 72, TextAlignmentOptions.Center);
        SetRect(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -150), new Vector2(800, 200));

        var hostBtn = CreateButton(panelMain.transform, "Button_Host", "Create Game");
        SetRect(hostBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(600, 160));

        var joinBtn = CreateButton(panelMain.transform, "Button_Join", "Join Game");
        SetRect(joinBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(600, 160));

        // ------ Host Panel UI ------
        var hostHeader = CreateText("Text_HostHeader", panelHost.transform, "Host Lobby", 64, TextAlignmentOptions.Center);
        SetRect(hostHeader.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -140), new Vector2(800, 150));

        var hostStatus = CreateText("Text_HostStatus", panelHost.transform, "Waiting for players… 1/3", 48, TextAlignmentOptions.Center);
        SetRect(hostStatus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -280), new Vector2(800, 120));

        var slot1 = CreateText("Text_PlayerSlot1", panelHost.transform, "You (Host)", 48, TextAlignmentOptions.Left);
        SetRect(slot1.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, 160), new Vector2(800, 100));

        var slot2 = CreateText("Text_PlayerSlot2", panelHost.transform, "Empty", 48, TextAlignmentOptions.Left);
        SetRect(slot2.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, 40), new Vector2(800, 100));

        var slot3 = CreateText("Text_PlayerSlot3", panelHost.transform, "Empty", 48, TextAlignmentOptions.Left);
        SetRect(slot3.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, -80), new Vector2(800, 100));

        var hostStartBtn = CreateButton(panelHost.transform, "Button_StartGame", "Start Game");
        SetRect(hostStartBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 220), new Vector2(500, 140));

        var hostBackBtn = CreateButton(panelHost.transform, "Button_BackHost", "Back");
        SetRect(hostBackBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160, -160), new Vector2(260, 100));

        // ------ Client Panel UI ------
        var clientHeader = CreateText("Text_ClientHeader", panelClient.transform, "Join Game", 64, TextAlignmentOptions.Center);
        SetRect(clientHeader.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -140), new Vector2(800, 150));

        var clientStatus = CreateText("Text_ClientStatus", panelClient.transform, "Searching for host…", 48, TextAlignmentOptions.Center);
        SetRect(clientStatus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -280), new Vector2(800, 120));

        var clientHostName = CreateText("Text_HostName", panelClient.transform, "Host: —", 48, TextAlignmentOptions.Center);
        SetRect(clientHostName.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 100), new Vector2(800, 100));

        var clientReadyBtn = CreateButton(panelClient.transform, "Button_Ready", "Ready");
        SetRect(clientReadyBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(500, 140));

        var clientBackBtn = CreateButton(panelClient.transform, "Button_BackClient", "Back");
        SetRect(clientBackBtn.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160, -160), new Vector2(260, 100));

        // ---------- Wire ConnectionUI references ----------
        connectionUI.panelMainMenu = panelMain;
        connectionUI.panelHost = panelHost;
        connectionUI.panelClient = panelClient;

        connectionUI.hostStatusText = hostStatus;
        connectionUI.hostPlayerSlot1 = slot1;
        connectionUI.hostPlayerSlot2 = slot2;
        connectionUI.hostPlayerSlot3 = slot3;
        connectionUI.hostStartButton = hostStartBtn;

        connectionUI.clientStatusText = clientStatus;
        connectionUI.clientHostNameText = clientHostName;
        connectionUI.clientReadyButton = clientReadyBtn;

        // ---------- Wire button events ----------
        hostBtn.onClick.AddListener(connectionUI.OnClickHost);
        joinBtn.onClick.AddListener(connectionUI.OnClickJoin);
        hostStartBtn.onClick.AddListener(connectionUI.OnClickHostStartGame);
        hostBackBtn.onClick.AddListener(connectionUI.OnClickBack);
        clientReadyBtn.onClick.AddListener(connectionUI.OnClickClientReady);
        clientBackBtn.onClick.AddListener(connectionUI.OnClickBack);
    }

    GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.GetComponent<Image>();
        img.color = color;

        return go;
    }

    TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.enableAutoSizing = false;

        return tmp;
    }

    Button CreateButton(Transform parent, string name, string label)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        var img = go.GetComponent<Image>();
        img.color = new Color(0.2f, 0.4f, 0.8f, 1f);

        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 120);

        // Label
        var text = CreateText("Label", go.transform, label, 48, TextAlignmentOptions.Center);
        var trt = text.rectTransform;
        trt.anchorMin = new Vector2(0, 0);
        trt.anchorMax = new Vector2(1, 1);
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        var btn = go.GetComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.5f, 0.9f, 1f);
        colors.pressedColor = new Color(0.1f, 0.3f, 0.7f, 1f);
        btn.colors = colors;

        return btn;
    }

    void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
    }
}
