using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public enum LobbyRole { None, Host, Client }

public class ConnectionUI : MonoBehaviour
{
    private const string GameSceneName = "MultiplayerFinal";

    [Header("Panels")]
    public GameObject panelMainMenu;
    public GameObject panelHost;
    public GameObject panelClient;

    [Header("Host UI")]
    public TMP_Text hostStatusText;
    public TMP_Text hostPlayerSlot1;
    public TMP_Text hostPlayerSlot2;
    public TMP_Text hostPlayerSlot3;
    public Button hostStartButton;

    [Header("Client UI")]
    public TMP_Text clientStatusText;
    public TMP_Text clientHostNameText;
    public Button clientReadyButton;

    LobbyRole currentRole = LobbyRole.None;
    int connectedPlayers = 1;
    string hostName = "You";

    void Start()
    {
        ShowMainMenu();
        if (hostStartButton) hostStartButton.interactable = true; // allow even with 1 player for now
    }

    void ShowMainMenu()
    {
        panelMainMenu.SetActive(true);
        panelHost.SetActive(false);
        panelClient.SetActive(false);
    }

    public void OnClickHost()
    {
        currentRole = LobbyRole.Host;
        panelMainMenu.SetActive(false);
        panelHost.SetActive(true);
        panelClient.SetActive(false);

        hostPlayerSlot1.text = hostName + " (Host)";
        hostPlayerSlot2.text = "Empty";
        hostPlayerSlot3.text = "Empty";
        connectedPlayers = 1;
        UpdateHostStatus();

        var session = RpsMultiplayerSession.Instance;
        if (session != null)
        {
            session.isHost = true;
            session.myPlayerId = 0;
            session.myName = hostName;
        }

        WifiDirectBridge.Instance.StartHost();
    }

    public void OnClickJoin()
    {
        currentRole = LobbyRole.Client;
        panelMainMenu.SetActive(false);
        panelHost.SetActive(false);
        panelClient.SetActive(true);

        clientStatusText.text = "Connecting to host…";
        clientHostNameText.text = "Host";

        var session = RpsMultiplayerSession.Instance;
        if (session != null)
        {
            session.isHost = false;
            session.myPlayerId = 1; // fine for now
            session.myName = "Client";
        }

        WifiDirectBridge.Instance.StartClient();
    }

    public void OnClickBack()
    {
        currentRole = LobbyRole.None;
        ShowMainMenu();
    }

    public void OnClickHostStartGame()
    {
        var msg = new NetMessage { type = "GAME_START", payload = "" };
        WifiDirectBridge.Instance.SendToAll(JsonUtility.ToJson(msg));
        SceneManager.LoadScene(GameSceneName);
    }

    public void OnClickClientReady()
    {
        clientReadyButton.interactable = false;
        clientStatusText.text = "Ready – waiting for host…";
    }

    void UpdateHostStatus()
    {
        if (hostStatusText)
            hostStatusText.text = $"Waiting for players… {connectedPlayers}/3";
    }

    public void OnGameStart()
    {
        SceneManager.LoadScene(GameSceneName);
    }
    public void CPU()
    {
        SceneManager.LoadScene("SinglePlayer");
    }
}
