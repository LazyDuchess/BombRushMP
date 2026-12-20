using Reptile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BombRushMP.Common;
using BombRushMP.Common.Packets;
using BombRushMP.Common.Networking;
using BombRushMP.Plugin.Gamemodes;
using BepInEx.Bootstrap;
using System.IO;
using BombRushMP.PluginCommon;

namespace BombRushMP.Plugin
{
    public class ChatUI : MonoBehaviour
    {
        public static ChatUI Instance { get; private set; }
        private static List<string> History = new();
        private const int MaxHistory = 100;
        private int _currentHistory = -1;

        private float FontSize => MPSettings.Instance.ChatFontSize;
        private const int MaxMessages = 250;
        private Button _sendButton;
        private TMP_InputField _inputField;
        private ScrollRect _scrollRect;
        private Image _scrollRectImage;
        private Image[] _scrollBarImages;
        private GameObject _chatWindow;
        private TextMeshProUGUI _referenceText;
        private List<TextMeshProUGUI> _messages = new();
        public Action<string> OnTrySendMessage;

        private const float TimeForMessagesToHide = 30f;
        private bool _messagesHidden = false;
        private float _messageHideTimer = 0f;

        public enum States
        {
            None,
            Unfocused,
            Focused
        }
        public States State { get; private set; } = States.None;

        private void AddToHistory(string message)
        {
            History.Add(message);
            while (History.Count > MaxHistory)
            {
                History.RemoveAt(0);
            }
        }

        private bool _supressTextChangedEvent = false;
        private void TextChanged(string newText)
        {
            if (_supressTextChangedEvent) return;
            _currentHistory = -1;
        }

        private void Awake()
        {
            Instance = this;
            _chatWindow = transform.Find("Canvas").Find("Chat Window").gameObject;
            _sendButton = _chatWindow.transform.Find("Send Button").GetComponent<Button>();
            _inputField = _chatWindow.transform.Find("Input Field").GetComponent<TMP_InputField>();
            _inputField.characterLimit = Constants.MaxMessageLength;
            _inputField.onValueChanged.AddListener(TextChanged);
            _scrollRect = _chatWindow.transform.Find("Scroll View").GetComponent<ScrollRect>();
            _scrollBarImages = _scrollRect.transform.Find("Scrollbar Vertical").GetComponentsInChildren<Image>(true);
            _scrollRectImage = _scrollRect.GetComponent<Image>();
            _referenceText = _scrollRect.content.Find("Text").GetComponent<TextMeshProUGUI>();
            _referenceText.gameObject.SetActive(false);
            _sendButton.onClick.AddListener(TrySendChatMessage);
            _referenceText.spriteAsset = MPAssets.Instance.Sprites;
            ClientController.PacketReceived += OnPacketReceived;
            SetState(States.Unfocused);
        }

        private void OnDestroy()
        {
            ClientController.PacketReceived -= OnPacketReceived;
        }

        private void OnPacketReceived(Packets packetId, Packet packet)
        {
            var mpSettings = MPSettings.Instance;
            var clientController = ClientController.Instance;
            var lobbyManager = clientController.ClientLobbyManager;
            switch (packetId)
            {
                case Packets.ServerChat:
                    HandleServerMessage((ServerChat)packet);
                    break;
                case Packets.ServerLobbyInvite:
                    if (!mpSettings.InviteMessages) break;
                    var invitePacket = (ServerLobbyInvite)packet;
                    var inviter = invitePacket.InviterId;
                    var invitee = invitePacket.InviteeId;
                    var lobby = invitePacket.LobbyId;
                    if (invitee != clientController.LocalID) return;
                    var inviterName = MPUtility.GetPlayerDisplayName(clientController.Players[inviter].ClientState, true);
                    var gamemodeName = clientController.ClientLobbyManager.GetLobbyName(lobby);

                    var inviteMessage = ClientConstants.LobbyInviteMessage;
                    var inviterUser = clientController.GetUser(inviter);
                    if (inviterUser.HasTag(SpecialPlayerUtils.SpecialPlayerTag))
                        inviteMessage = SpecialPlayerUtils.SpecialPlayerInviteMessage;

                    AddMessage(string.Format(inviteMessage, inviterName, gamemodeName));
                    break;
            }
            
        }

        private void HandleServerMessage(ServerChat serverMessage)
        {
            serverMessage.Badges = MPUtility.FilterBadgesToPreferences(serverMessage.Badges);
            var mpSettings = MPSettings.Instance;
            var text = serverMessage.Message;
            if (serverMessage.MessageType == ChatMessageTypes.ClearChat)
            {
                Clear();
                return;
            }
            if (serverMessage.MessageType == ChatMessageTypes.PlayerJoinedOrLeft && mpSettings.LeaveJoinMessages == false)
                return;
            if (serverMessage.MessageType == ChatMessageTypes.PlayerAFK && mpSettings.AFKMessages == false)
                return;
            var authorname = serverMessage.Author;
            if (string.IsNullOrEmpty(authorname))
                authorname = "";
            authorname = MPUtility.GetPlayerDisplayName(authorname);
            if (AprilClient.GetAprilEventEnabled())
            {
                authorname = $"<sprite={AprilClient.GetBadgeForName(serverMessage.Author)}> {authorname}";
            }
            foreach (var badge in serverMessage.Badges)
            {
                authorname = $"<sprite={badge}> {authorname}";
            }
            if (serverMessage.MessageType == ChatMessageTypes.Chat)
            {
                text = TMPFilter.CloseAllTags(TMPFilter.FilterTags(TMPFilter.Sanitize(text), MPSettings.Instance.ChatCriteria));
                if (ProfanityFilter.TMPContainsProfanity(text))
                {
                    if (MPSettings.Instance.FilterProfanity)
                        text = ProfanityFilter.CensoredMessage;
                    else
                        text += ProfanityFilter.FilteredIndicator;
                }
                text = MPUtility.ParseMessageEmojis(text);
                text = string.Format(ClientConstants.ChatMessage, authorname, text);
            }
            else
            {
                if (!string.IsNullOrEmpty(serverMessage.Author))
                    text = string.Format(text, authorname);
            }
            AddMessage(text);
        }

        public void UpdateSizes()
        {
            foreach(var message in _messages)
            {
                message.fontSize = FontSize;
            }
        }

        private void Clear()
        {
            foreach(var message in _messages)
            {
                Destroy(message.gameObject);
            }
            _messages.Clear();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.RectTransform());
            _scrollRect.normalizedPosition = new Vector2(0, 0);
        }

        public void AddMessage(string text)
        {
            var scrollToBottom = true;
            if (State == States.Focused && _scrollRect.normalizedPosition.y > 0.1f)
                scrollToBottom = false;
            if (State == States.Focused && MPSettings.Instance.DontAutoScrollChatIfFocused)
                scrollToBottom = false;
            if (MPSettings.Instance.ShowChat)
                ShowMessages();
            if (_messages.Count >= MaxMessages)
            {
                var oldestMessage = _messages[0];
                Destroy(oldestMessage.gameObject);
                _messages.RemoveAt(0);
            }
            var newText = Instantiate(_referenceText.gameObject);
            newText.SetActive(true);
            newText.transform.SetParent(_scrollRect.content, false);
            var label = newText.GetComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = FontSize;
            _messages.Add(label);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.RectTransform());
            if (scrollToBottom)
                _scrollRect.normalizedPosition = new Vector2(0, 0);
        }

        private bool CanOpen()
        {
            if (MPUtility.AnyMenusOpen()) return false;
            var gameInput = Core.Instance.gameInput;
            var enabledMaps = gameInput.GetAllCurrentEnabledControllerMapCategoryIDs(0);
            return enabledMaps.controllerMapCategoryIDs.Contains(0) && enabledMaps.controllerMapCategoryIDs.Contains(6) && !Core.Instance.IsCorePaused;
        }

        public void TrySendChatMessage()
        {
            var message = _inputField.text;
            OnTrySendMessage?.Invoke(message);
            _inputField.text = "";
            SetState(States.Unfocused);
            if (!TMPFilter.IsValidChatMessage(message)) return;
            AddToHistory(message);
            var clientController = ClientController.Instance;
            clientController.SendChatPacket(message);
            if (message[0] == Constants.CommandChar)
                ProcessLocalCommand(message);
        }

        private void ProcessLocalCommand(string message)
        {
            var cmd = message.Substring(1);
            var args = cmd.Split(' ');
            ClientLogger.Log($"Processing chat command {args[0]}");
            switch (args[0]) {
                case "ragdoll":
                    if (ClientController.Instance.GetLocalUser().IsModerator && args.Length >= 4)
                    {
                        if (ushort.TryParse(args[1], out var playerId) && float.TryParse(args[2], out var force) && float.TryParse(args[3], out var upForce))
                        {
                            var point = WorldHandler.instance.GetCurrentPlayer().transform.position;
                            var clientController = ClientController.Instance;
                            var pack = new RagdollLaunchPacket(point, force, upForce);
                            using var ms = new MemoryStream();
                            using var writer = new BinaryWriter(ms);
                            pack.Write(writer);
                            clientController.SendCustomPacketToPlayer(ms.ToArray(), PlayerRagdoll.RagdollEventLaunchPacketId, playerId, IMessage.SendModes.ReliableUnordered);
                        }
                    }
                    break;
                case "ragdoll_list":
                    if (ClientController.Instance.GetLocalUser().IsModerator && args.Length >= 4)
                    {
                        if (float.TryParse(args[2], out var force) && float.TryParse(args[3], out var upForce))
                        {
                            var playerIdSplit = args[1].Split(',');
                            var finalIds = new List<ushort>();
                            foreach(var id in playerIdSplit)
                            {
                                if (string.IsNullOrWhiteSpace(id)) continue;
                                if (ushort.TryParse(id, out var result))
                                {
                                    finalIds.Add(result);
                                }
                            }

                            var point = WorldHandler.instance.GetCurrentPlayer().transform.position;
                            var clientController = ClientController.Instance;
                            var pack = new RagdollLaunchPacket(point, force, upForce);
                            using var ms = new MemoryStream();
                            using var writer = new BinaryWriter(ms);
                            pack.Write(writer);

                            clientController.SendCustomPacketToPlayers(ms.ToArray(), PlayerRagdoll.RagdollEventLaunchPacketId, finalIds.ToArray(), IMessage.SendModes.ReliableUnordered);
                        }
                    }
                    break;
                case "emoji_search":
                    {
                        if (args.Length > 1)
                        {
                            var query = args[1].ToLowerInvariant();
                            var emojis = MPAssets.Instance.Emojis.Sprites.OrderBy(x => x.Key, StringComparer.InvariantCultureIgnoreCase).Where(x => x.Key.Contains(query)).ToArray();
                            var emojiStr = $"Search results for '{query}'\n";
                            foreach(var emoji in emojis)
                            {
                                emojiStr += $"<sprite={emoji.Value}> - :{emoji.Key}:\n";
                            }
                            AddMessage(emojiStr);
                        }
                    }
                    break;
                case "emojis":
                    {
                        const int pageSize = 10;

                        var page = 1;
                        if (args.Length > 1)
                            page = int.Parse(args[1]);

                        var emojis = MPAssets.Instance.Emojis.Sprites.OrderBy(x => x.Key, StringComparer.InvariantCultureIgnoreCase).ToArray();
                        var totalPages = Mathf.CeilToInt((float)emojis.Length / pageSize);

                        if (page > 0 && page <= totalPages)
                        {
                            var zeroIndexPage = page - 1;
                            var pageBegin = zeroIndexPage * pageSize;

                            var emojiStr = $"Page {page}/{totalPages}\n";

                            for (var i = pageBegin; i < pageBegin + pageSize && i < emojis.Length; i++)
                            {
                                var emoji = emojis[i];
                                emojiStr += $"<sprite={emoji.Value}> - :{emoji.Key}:\n";
                            }

                            if (page < totalPages)
                                emojiStr += $"Type {Constants.CommandChar}emojis {page + 1} for next page\n";

                            AddMessage(emojiStr);
                        }
                    }
                    break;
                case "mods":
                    var modStr = "Installed mods:\n";
                    var mods = Chainloader.PluginInfos.Keys;
                    foreach (var mod in mods)
                    {
                        modStr += $"{mod}\n";
                    }
                    AddMessage(modStr);
                    break;
                case "hide":
                    MPSettings.Instance.ShowChat = false;
                    break;
                case "show":
                    MPSettings.Instance.ShowChat = true;
                    break;
                case "clear":
                    Clear();
                    break;
#if DEBUG
                case "lodme":
                    PlayerComponent.GetLocal().MakeLOD();
                    break;
                case "streamcb":
                    var playerComp = PlayerComponent.GetLocal();
                    var guid = Guid.Empty;
                    var outfit = 0;
                    if (args.Length > 1)
                        guid = Guid.Parse(args[1]);
                    if (args.Length > 2)
                        outfit = int.Parse(args[2]);
                    playerComp.SetStreamedCharacter(guid, outfit);
                    ClientController.Instance.SendClientState();
                    break;
#endif
                case "parent":
                    var play = (ushort)0;
                    if (args.Length > 1)
                        play = ushort.Parse(args[1]);
                    ClientController.Instance.AttachToPlayerID(play);
                    break;

                case "prophunt":
                    if (ClientController.Instance.GetLocalUser().IsModerator)
                    {
                        var settings = GamemodeFactory.GetGamemodeSettings(GamemodeIDs.PropHunt);
                        var savedSettings = MPSaveData.Instance.GetSavedSettings(GamemodeIDs.PropHunt);
                        if (savedSettings != null)
                            settings.ApplySaved(savedSettings);
                        ClientController.Instance.ClientLobbyManager.SetGamemode(GamemodeIDs.PropHunt, settings);
                    }
                    break;

                case "jill":
                    if (ClientController.Instance.GetLocalUser().IsModerator)
                    {
                        var player = WorldHandler.instance.GetCurrentPlayer();
                        SpecialSkinManager.Instance.ApplySpecialSkinToPlayer(player, SpecialSkins.Jill);
                    }
                    break;

                case "specialskin":
                    if (args.Length > 1 && ClientController.Instance.GetLocalUser().IsAdmin)
                    {
                        var skin = (SpecialSkins)int.Parse(args[1]);
                        var player = WorldHandler.instance.GetCurrentPlayer();
                        SpecialSkinManager.Instance.ApplySpecialSkinToPlayer(player, skin);
                    }    
                    break;
            }
                
        }

        private void LateUpdate()
        {
            if (ShouldDisplay())
                _chatWindow.SetActive(true);
            else
            {
                SetState(States.Unfocused);
                _chatWindow.SetActive(false);
                return;
            }

            switch (State)
            {
                case States.Unfocused:
                    UnfocusedUpdate();
                    break;
                case States.Focused:
                    FocusedUpdate();
                    break;
            }
        }

        private void HideMessages()
        {
            _messageHideTimer = TimeForMessagesToHide;
            _messagesHidden = true;
            _scrollRect.gameObject.SetActive(false);
        }

        private void ShowMessages()
        {
            _messageHideTimer = 0f;
            _messagesHidden = false;
            _scrollRect.gameObject.SetActive(true);
        }

        private void UnfocusedUpdate()
        {
            _scrollRect.normalizedPosition = new Vector2(0, 0);
            _messageHideTimer += Time.deltaTime;
            if (_messageHideTimer >= TimeForMessagesToHide || !MPSettings.Instance.ShowChat)
                HideMessages();

            if (Input.GetKeyDown(MPSettings.Instance.ChatKey) && CanOpen())
                SetState(States.Focused);
        }

        private void FocusedUpdate()
        {
            SharedUtils.OverrideInput = true;
            try
            {
                _messageHideTimer = 0f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
                {
                    if (!RectTransformUtility.RectangleContainsScreenPoint(_chatWindow.RectTransform(), Input.mousePosition))
                    {
                        SetState(States.Unfocused);
                    }
                }
                if (Input.GetKeyDown(KeyCode.End))
                    _scrollRect.normalizedPosition = new Vector2(0, 0);
                if (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return) && EventSystem.current.currentSelectedGameObject == _inputField.gameObject)
                    TrySendChatMessage();
                if (Input.GetKeyDown(KeyCode.Escape))
                    SetState(States.Unfocused);
                if (Input.GetKeyDown(KeyCode.UpArrow) && EventSystem.current.currentSelectedGameObject == _inputField.gameObject)
                {
                    _supressTextChangedEvent = true;
                    try
                    {
                        if (_currentHistory == -1 && History.Count > 0)
                        {
                            _currentHistory = History.Count - 1;
                            _inputField.text = History[_currentHistory];
                            _inputField.caretPosition = _inputField.text.Length;
                        }
                        else
                        {
                            _currentHistory--;
                            if (_currentHistory < 0)
                                _currentHistory = 0;
                            _inputField.text = History[_currentHistory];
                            _inputField.caretPosition = _inputField.text.Length;
                        }
                    }
                    finally
                    {
                        _supressTextChangedEvent = false;
                    }
                }
                if (Input.GetKeyDown(KeyCode.DownArrow) && EventSystem.current.currentSelectedGameObject == _inputField.gameObject)
                {
                    _supressTextChangedEvent = true;
                    try
                    {
                        if (_currentHistory >= 0 && History.Count > 0)
                        {
                            _currentHistory++;
                            if (_currentHistory > History.Count)
                                _currentHistory = History.Count - 1;
                            _inputField.text = History[_currentHistory];
                            _inputField.caretPosition = _inputField.text.Length;
                        }
                    }
                    finally
                    {
                        _supressTextChangedEvent = false;
                    }
                }
            }
            finally
            {
                SharedUtils.OverrideInput = false;
            }
        }

        public void SetState(States newState)
        {
            if (State == newState) return;
            State = newState;
            switch (State)
            {
                case States.Unfocused:
                    EnterUnfocusedState();
                    break;

                case States.Focused:
                    EnterFocusedState();
                    break;
            }
        }

        private void EnterUnfocusedState()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            var gameInput = Core.Instance.GameInput;
            gameInput.DisableAllControllerMaps();
            gameInput.EnableControllerMaps(BaseModule.IN_GAME_INPUT_MAPS);
            if (SpectatorController.Instance != null)
                gameInput.EnableControllerMaps(BaseModule.MENU_INPUT_MAPS);
            _scrollRectImage.enabled = false;
            _inputField.gameObject.SetActive(false);
            _sendButton.gameObject.SetActive(false);
            foreach (var image in _scrollBarImages)
                image.enabled = false;
            EventSystem.current.SetSelectedGameObject(null);
        }

        private void EnterFocusedState()
        {
            var gameInput = Core.Instance.GameInput;
            gameInput.DisableAllControllerMaps();
            ShowMessages();
            _scrollRectImage.enabled = true;
            _inputField.gameObject.SetActive(true);
            _sendButton.gameObject.SetActive(true);
            foreach (var image in _scrollBarImages)
                image.enabled = true;
            _inputField.Select();
        }

        private bool ShouldDisplay()
        {
            var uiManager = Core.Instance.UIManager;
            if (uiManager == null || uiManager.gameplay == null || uiManager.gameplay.gameplayScreen == null) return false;
            if (!uiManager.gameplay.gameplayScreen.gameObject.activeInHierarchy)
            {
                if (SpectatorController.Instance == null)
                    return false;
            }
            return true;
        }


        public static void Create()
        {
            if (Instance != null)
                Destroy(Instance.gameObject);
            var mpAssets = MPAssets.Instance;
            var prefab = mpAssets.Bundle.LoadAsset<GameObject>("Chat UI");
            var chatUI = Instantiate(prefab);
            chatUI.transform.SetParent(Core.Instance.UIManager.transform, false);
            chatUI.AddComponent<ChatUI>();
        }
    }
}
