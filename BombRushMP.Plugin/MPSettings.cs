using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BepInEx.Configuration;
using UnityEngine;
using BombRushMP.Common;
using BombRushMP.NetworkInterfaceProvider;
using BombRushMP.Common.Networking;
using Reptile;
using BombRushMP.Plugin.Gamemodes;

namespace BombRushMP.Plugin
{
    public class MPSettings
    {
        public static MPSettings Instance { get; private set; }
        private const byte Version = 0;

        public string Directory { get; private set; }

        public TMPFilter.Criteria ChatCriteria = new TMPFilter.Criteria(
            [
                "b",
                "color",
                "i",
                "mark",
                "s",
                "sub",
                "sup",
                "u",
                ]
            , TMPFilter.Criteria.Kinds.Whitelist
        );

        public ReflectionQualities ReflectionQuality
        {
            get
            {
                return _reflectionQuality.Value;
            }

            set
            {
                _reflectionQuality.Value = value;
            }
        }
        public bool PlayerAudioEnabled
        {
            get
            {
                return _playerAudioEnabled.Value;
            }

            set
            {
                _playerAudioEnabled.Value = value;
            }
        }
        public bool PlayerDopplerEnabled
        {
            get
            {
                return _playerDopplerEnabled.Value;
            }

            set
            {
                _playerDopplerEnabled.Value = value;
            }
        }
        public string ServerAddress
        {
            get
            {
                return _serverAddress.Value;
            }

            set
            {
                _serverAddress.Value = value;
            }
        }

        public int ServerPort
        {
            get
            {
                return _serverPort.Value;
            }
            set
            {
                _serverPort.Value = value;
            }
        }

        public string PlayerName
        {
            get
            {
                var nam = _playerName.Value;
                if (nam.Length > Constants.MaxNameLength)
                    nam = nam.Substring(0, Constants.MaxNameLength);
                return nam;
            }
            set
            {
                _playerName.Value = value;
            }
        }

        public string CrewName
        {
            get
            {
                var nam = _crewName.Value;
                if (nam.Length > Constants.MaxCrewNameLength)
                    nam = nam.Substring(0, Constants.MaxCrewNameLength);
                return nam;
            }
            set
            {
                _crewName.Value = value;
            }
        }

        public bool ShowNamePlates
        {
            get
            {
                return _showNamePlates.Value;
            }

            set
            {
                _showNamePlates.Value = value;
            }
        }

        public bool ShowMinimap
        {
            get
            {
                return _showMinimap.Value;
            }

            set
            {
                _showMinimap.Value = value;
            }
        }

        public bool ShowNotifications
        {
            get
            {
                return _showNotifications.Value;
            }

            set
            {
                _showNotifications.Value = value;
            }
        }

        public bool LeaveJoinMessages
        {
            get
            {
                return _leaveJoinMessages.Value;
            }

            set
            {
                _leaveJoinMessages.Value = value;
            }
        }

        public bool ShowAFKEffects
        {
            get
            {
                return _showAFKEffects.Value;
            }

            set
            {
                _showAFKEffects.Value = value;
            }
        }

        public bool AFKMessages
        {
            get
            {
                return _afkMessages.Value;
            }

            set
            {
                _afkMessages.Value = value;
            }
        }

        public bool InviteMessages
        {
            get
            {
                return _inviteMessages.Value;
            }

            set
            {
                _inviteMessages.Value = value;
            }
        }

        public KeyCode TalkKey
        {
            get
            {
                return _talkKey.Value;
            }

            set
            {
                _talkKey.Value = value;
            }
        }

        public KeyCode ReadyKey
        {
            get
            {
                return _readyKey.Value;
            }

            set
            {
                _readyKey.Value = value;
            }
        }

        public KeyCode ChatKey
        {
            get
            {
                return _chatKey.Value;
            }

            set
            {
                _chatKey.Value = value;
            }
        }

#if DEBUG
        public bool FilterProfanity
        {
            get
            {
                return _filterProfanity.Value;
            }

            set
            {
                _filterProfanity.Value = value;
            }
        }

        public bool DebugLocalPlayer
        {
            get
            {
                return _debugLocalPlayer.Value;
            }

            set
            {
                _debugLocalPlayer.Value = value;
            }
        }

        public bool DebugInfo
        {
            get
            {
                return _debugInfo.Value;
            }

            set
            {
                _debugInfo.Value = value;
            }
        }
#else
        public bool FilterProfanity => true;
        public bool DebugLocalPlayer => false;
        public bool DebugInfo => false;
#endif

        public bool ShowChat
        {
            get
            {
                return _showChat.Value;
            }
            set
            {
                _showChat.Value = value;
            }
        }

        public NetworkInterfaces NetworkInterface
        {
            get
            {
                return _networkInterface.Value;
            }
			set
			{
				_networkInterface.Value = value;
            }
        }
            

        public BalanceUI.Types BalanceUIType
        {
            get
            {
                return _balanceUIType.Value;
            }

            set
            {
                _balanceUIType.Value = value;
            }
        }

        public bool UseNativeSockets
        {
            get
            {
                return _useNativeSockets.Value;
            }

            set
            {
                _useNativeSockets.Value = value;
            }
        }

        public bool HostServer
        {
            get
            {
                return _hostServer.Value;
            }

            set
            {
                _hostServer.Value = value;
            }
        }

        public float TicksPerSecond
        {
            get
            {
                return _ticksPerSecond.Value;
            }

            set
            {
                _ticksPerSecond.Value = value;
            }
        }

        public ushort MaxPlayers
        {
            get
            {
                return _maxPlayers.Value;
            }

            set
            {
                _maxPlayers.Value = value;
            }
        }

        public bool Offline
        {
            get
            {
                return _offline.Value;
            }

            set
            {
                _offline.Value = value;
            }
        }

        public string AuthKey
        {
            get
            {
                return _authKey;
            }

            set
            {
                _authKey = value;
            }
        }

        public CharacterNames FallbackCharacter
        {
            get
            {
                return _fallbackCharacter.Value;
            }
            set
            {
                _fallbackCharacter.Value = value;
            }
        }

        public int FallbackOutfit
        {
            get
            {
                return _fallbackOutfit.Value;
            }

            set
            {
                _fallbackOutfit.Value = value;
            }
        }

#if DEBUG
        public bool Invisible
        {
            get
            {
                return _invisible.Value;
            }
            set
            {
                _invisible.Value = value;
            }
        }
#else
        public bool Invisible => false;
#endif
        public KeyCode PlayerListKey
        {
            get
            {
                return _playerListKey.Value;
            }
            set
            {
                _playerListKey.Value = value;
            }
        }

        public bool DontAutoScrollChatIfFocused
        {
            get
            {
                return _dontAutoScrollChatIfFocused.Value;
            }

            set
            {
                _dontAutoScrollChatIfFocused.Value = value;
            }
        }

        public bool DeathMessages
        {
            get
            {
                return _deathMessages.Value;
            }

            set
            {
                _deathMessages.Value = value;
            }
        }

        public bool HidePlayersOutOfView
        {
            get
            {
                return _hidePlayersOutOfView.Value;
            }

            set
            {
                _hidePlayersOutOfView.Value = value;
            }
        }

        public float PlayerDrawDistance
        {
            get
            {
                return _playerDrawDistance.Value;
            }

            set
            {
                _playerDrawDistance.Value = value;
            }
        }

        public float PlayerLodDistance
        {
            get
            {
                return _playerLodDistance.Value;
            }

            set
            {
                _playerLodDistance.Value = value;
            }
        }

        public bool PlayerLodEnabled
        {
            get
            {
                return _playerLodEnabled.Value;
            }

            set
            {
                _playerLodEnabled.Value = value;
            }
        }

        public bool HidePlayersInInactiveChunks
        {
            get
            {
                return _hidePlayersInInactiveChunks.Value;
            }

            set
            {
                _hidePlayersInInactiveChunks.Value = value;
            }
        }

        public bool OptimizeOnePlayerAtATime
        {
            get
            {
                return _optimizeOnePlayerAtATime.Value;
            }

            set
            {
                _optimizeOnePlayerAtATime.Value = value;
            }
        }

        public bool LoadCharactersAsync
        {
            get
            {
                return _loadCharactersAsync.Value;
            }

            set
            {
                _loadCharactersAsync.Value = value;
            }
        }

        public bool ReloadCharactersInLoadingScreens
        {
            get
            {
                return _reloadCharactersInLoadingScreens.Value;
            }

            set
            {
                _reloadCharactersInLoadingScreens.Value = value;
            }
        }

        public bool StatsScreenMusic
        {
            get
            {
                return _statsScreenMusic.Value;
            }

            set
            {
                _statsScreenMusic.Value = value;
            }
        }

        public bool AllowTeleports
        {
            get
            {
                return _allowTeleports.Value;
            }

            set
            {
                _allowTeleports.Value = value;
            }
        }

        public float ChatFontSize
        {
            get
            {
                return _chatFontSize.Value;
            }

            set
            {
                _chatFontSize.Value = value;
            }
        }

        public bool DeathSequence
        {
            get
            {
                return _deathSequence.Value;
            }

            set
            {
                _deathSequence.Value = value;
            }
        }

        public bool ShowBadges
        {
            get
            {
                return _showBadges.Value;
            }

            set
            {
                _showBadges.Value = value;
            }
        }

        public bool GraceTimer
        {
            get
            {
                return _graceTimer.Value;
            }
            set
            {
                _graceTimer.Value = value;
            }
        }

        public Gamemode.PlayerSort GamemodePlayerSort
        {
            get
            {
                return _gamemodePlayerSort.Value;
            }
            set
            {
                _gamemodePlayerSort.Value = value;
            }
        }

        public bool SmoothSprites {
            get
            {
                return _smoothSprites.Value;
            }
            set
            {
                _smoothSprites.Value = value;
            }
        }

        public string Theme
        {
            get
            {
                return _theme.Value;
            }

            set
            {
                _theme.Value = value;
            }
        }

        public string BannedMods
        {
            get
            {
                return _bannedMods.Value;
            }

            set
            {
                _bannedMods.Value = value;
            }
        }

        public bool RagdollOnHit
        {
            get
            {
                return _ragdollOnHit.Value;
            }

            set
            {
                _ragdollOnHit.Value = value;
            }
        }

        public KeyCode RagdollKey
        {
            get
            {
                return _ragdollKey.Value;
            }

            set
            {
                _ragdollKey.Value = value;
            }
        }

#if DEBUG
        public float SpriteBaseline
        {
            get
            {
                return _spriteBaseline.Value;
            }
            set
            {
                _spriteBaseline.Value = value;
            }
        }
        public Limb.ContinuousDetectionMode ContinuousDetectionMode
        {
            get
            {
                return _continuousDetectionMode.Value;
            }

            set
            {
                _continuousDetectionMode.Value = value;
            }
        }

#else
        public float SpriteBaseline => 0.8f;
        public Limb.ContinuousDetectionMode ContinuousDetectionMode => Limb.ContinuousDetectionMode.Unity;
#endif
        public bool FreeroamTraffic
        {
            get
            {
                return _freeroamTraffic.Value;
            }
            set
            {
                _freeroamTraffic.Value = value;
            }
        }

        public bool PvP
        {
            get
            {
                return _pvp.Value;
            }
            set
            {
                _pvp.Value = value;
            }
        }

        public enum BadgeDisplayModes
        {
            Full,
            Compact,
            None
        }

        public BadgeDisplayModes ChatBadgeDisplayMode
        {
            get
            {
                return _chatBadgeDisplayMode.Value;
            }
            set
            {
                _chatBadgeDisplayMode.Value = value;
            }
        }

        private ConfigEntry<BadgeDisplayModes> _chatBadgeDisplayMode;
        private ConfigEntry<ReflectionQualities> _reflectionQuality;
        private ConfigEntry<bool> _playerAudioEnabled;
        private ConfigEntry<bool> _playerDopplerEnabled;
        private ConfigEntry<string> _serverAddress;
        private ConfigEntry<string> _playerName;
        private ConfigEntry<string> _crewName;
        private ConfigEntry<int> _serverPort;
        private ConfigEntry<bool> _debugLocalPlayer;
        private ConfigEntry<bool> _showNamePlates;
        private ConfigEntry<bool> _showMinimap;
        private ConfigEntry<bool> _showNotifications;
        private ConfigEntry<bool> _leaveJoinMessages;
        private ConfigEntry<bool> _afkMessages;
        private ConfigEntry<bool> _inviteMessages;
        private ConfigEntry<bool> _showAFKEffects;
        private ConfigEntry<bool> _debugInfo;
        private ConfigEntry<KeyCode> _talkKey;
        private ConfigEntry<KeyCode> _chatKey;
        private ConfigEntry<KeyCode> _playerListKey;
        private ConfigEntry<KeyCode> _readyKey;
        private ConfigEntry<bool> _filterProfanity;
        private ConfigEntry<bool> _showChat;
        private ConfigEntry<BalanceUI.Types> _balanceUIType;
        private ConfigEntry<NetworkInterfaces> _networkInterface;
        private ConfigEntry<bool> _useNativeSockets;
        private ConfigEntry<bool> _hostServer;
        private ConfigEntry<float> _ticksPerSecond;
        private ConfigEntry<ushort> _maxPlayers;
        private ConfigEntry<bool> _offline;
        private string _authKey = "";
        private ConfigEntry<CharacterNames> _fallbackCharacter;
        private ConfigEntry<int> _fallbackOutfit;
        private ConfigEntry<bool> _invisible;
        private ConfigEntry<bool> _dontAutoScrollChatIfFocused;
        private ConfigEntry<bool> _deathMessages;
        private ConfigEntry<bool> _hidePlayersOutOfView;
        private ConfigEntry<bool> _hidePlayersInInactiveChunks;
        private ConfigEntry<float> _playerDrawDistance;
        private ConfigEntry<float> _playerLodDistance;
        private ConfigEntry<bool> _playerLodEnabled;
        private ConfigEntry<bool> _optimizeOnePlayerAtATime;
        private ConfigEntry<bool> _loadCharactersAsync;
        private ConfigEntry<bool> _reloadCharactersInLoadingScreens;
        private ConfigEntry<bool> _statsScreenMusic;
#if DEBUG
        public bool UpdatePlayers => _updatePlayers.Value;
        public bool UpdateLobbyUI => _updateLobbyUI.Value;
        public bool UpdateClientController => _updateClientController.Value;
        public bool UpdateLobbyController => _updateLobbyController.Value;
        public bool UpdateNetworkClient => _updateNetworkClient.Value;
        private ConfigEntry<bool> _updatePlayers;
        private ConfigEntry<bool> _updateLobbyUI;
        private ConfigEntry<bool> _updateClientController;
        private ConfigEntry<bool> _updateLobbyController;
        private ConfigEntry<bool> _updateNetworkClient;
        private ConfigEntry<float> _spriteBaseline;
        private ConfigEntry<Limb.ContinuousDetectionMode> _continuousDetectionMode;
#endif
        private ConfigEntry<bool> _allowTeleports;
        private ConfigEntry<float> _chatFontSize;
        private ConfigEntry<bool> _deathSequence;
        private ConfigEntry<bool> _showBadges;

        private ConfigEntry<Gamemode.PlayerSort> _gamemodePlayerSort;
        private ConfigEntry<bool> _graceTimer;
        private ConfigEntry<bool> _smoothSprites;
        private ConfigEntry<string> _theme;

        private ConfigEntry<string> _bannedMods;
        
        private string _savePath;
        private ConfigFile _configFile;

        private ConfigEntry<bool> _ragdollOnHit;
        private ConfigEntry<KeyCode> _ragdollKey;

        private ConfigEntry<bool> _freeroamTraffic;
        private ConfigEntry<bool> _pvp;

        private const string General = "1. General";
        private const string Settings = "2. Settings";
        private const string ChatSettings = "3. Chat Settings";
        private const string Input = "4. Input";
        private const string Debug = "5. Debug";
        private const string Visuals = "6. Visuals";
        private const string Advanced = "7. Advanced";
        private const string Server = "8. Server";
        private const string Optimization = "9. Optimization";
        private const string CrewBoom = "10. CrewBoom";
        private const string Misc = "11. Misc";

        private const string MainServerAddress = "free.soulisall.city";
        public const string DefaultName = "Big Slopper";

        public MPSettings(ConfigFile configFile, string dir, string configPath)
        {
            Directory = dir;
            Instance = this;
            _configFile = configFile;
            var authFilePath = Path.Combine(configPath, "auth.txt");
            System.IO.Directory.CreateDirectory(configPath);
            if (!File.Exists(authFilePath))
                File.Create(authFilePath);
            else
                _authKey = TMPFilter.Sanitize(File.ReadAllText(authFilePath));
            _chatBadgeDisplayMode = configFile.Bind(ChatSettings, "Badge Display Mode", BadgeDisplayModes.Full, "How to display badges in chat. Full shows all badges, Compact shows max 2 (1 Badge per player, Star and badge for staff), None shows only staff stars.");
            _reflectionQuality = configFile.Bind(Settings, "Reflection Quality", ReflectionQualities.High, "Quality of reflections on reflective surfaces.");
            _playerName = configFile.Bind(General, "Player Name", DefaultName, "Your player name.");
            _playerName.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _pvp = configFile.Bind(Misc, "PvP", false, "Whether to allow PvP in freeroam. If enabled, you can fight players who also have PvP enabled in their config when outside of a lobby.");
            _pvp.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                if (clientController == null) return;
                var playerComp = clientController.LocalPlayerComponent;
                if (playerComp == null) return;
                var prefs = playerComp.MakeLatestPreferencesPacket();
                clientController.BroadcastCustomPacket(prefs, PreferencesPacket.Id, IMessage.SendModes.ReliableUnordered);
            };
            _freeroamTraffic = configFile.Bind(Misc, "Dangerous Freeroam Traffic", false, "Makes traffic cars more dangerous when not in a lobby.");
            _showBadges = configFile.Bind(General, "Show Badges", true, "Whether to display your badges before your name, if you have any.");
            _showBadges.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _bannedMods = configFile.Bind(General, "Lobby Banned Mods", "TrickGod", "Comma separated list of mods to disallow on your lobbies.");
            _bannedMods.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.CacheBannedMods();
            };
            _crewName = configFile.Bind(General, "Crew Name", "", "Name of your crew.");
            _crewName.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _allowTeleports = configFile.Bind(Settings, "Allow Players to Teleport to you", true, "Whether to allow spectators to teleport to you.");
            _allowTeleports.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _chatFontSize = configFile.Bind(ChatSettings, "Chat Font Size", 25f, "Size of the chat font.");
            _chatFontSize.SettingChanged += (sender, args) =>
            {
                var chatUI = ChatUI.Instance;
                if (chatUI != null)
                    chatUI.UpdateSizes();
            };
            _serverAddress = configFile.Bind(General, "Server Address", MainServerAddress, "Address of the server to connect to.");
            _serverPort = configFile.Bind(General, "Server Port", 41585, "Port of the server to connect to.");
            _statsScreenMusic = configFile.Bind(Settings, "Stats Screen Music", true, "Play music when viewing the Stats screen.");
            _playerAudioEnabled = configFile.Bind(Settings, "Player Voices Enabled", true, "Whether to enable voices for other players' actions.");
            _playerDopplerEnabled = configFile.Bind(Settings, "Player Audio Doppler", false, "Whether to enable the doppler effect on other players' sound effects.");
            _showNamePlates = configFile.Bind(Settings, "Show Nameplates", true, "Whether to show nameplates above players.");
            _showMinimap = configFile.Bind(Settings, "Show Minimap", true, "Whether to always show the minimap in-game.");
            _showNotifications = configFile.Bind(Settings, "Show Notifications", true, "Whether to show notifications when you're invited to a lobby.");
            _showAFKEffects = configFile.Bind(Settings, "Show AFK Effects on Players", true, "Whether to render sleeping Z's on AFK players.");
            _leaveJoinMessages = configFile.Bind(ChatSettings, "Show Player Join/Leave Messages", true, "Whether to show player join/leave messages in chat.");
            _afkMessages = configFile.Bind(ChatSettings, "Show Player AFK Messages", true, "Whether to show a message in chat when a player goes AFK.");
            _inviteMessages = configFile.Bind(ChatSettings, "Show Lobby Invite Messages", true, "Whether to show a message in chat when you're invited to a lobby.");
            _talkKey = configFile.Bind(Input, "Talk Key", KeyCode.H, "Press this key to make your character talk.");
            _chatKey = configFile.Bind(Input, "Chat Key", KeyCode.Tab, "Press this key to open the chat.");
            _readyKey = configFile.Bind(Input, "(Lobby) Ready Key", KeyCode.R, "Press this key to toggle ready when in a lobby.");
            _playerListKey = configFile.Bind(Input, "Player List Key", KeyCode.J, "Press this key to toggle the player list.");
            _showChat = configFile.Bind(ChatSettings, "Show Chat", true, "Whether to display the chat.");
            _dontAutoScrollChatIfFocused = configFile.Bind(ChatSettings, "No auto scroll chat if focused", false, "If true, will not scroll to the bottom when messages are received if the chat window is open for typing/scrolling.");
            _balanceUIType = configFile.Bind(Visuals, "Balance UI", BalanceUI.Types.TypeC, "Balance UI theme.");
            _gamemodePlayerSort = configFile.Bind(Visuals, "Lobby Player List Sort", Gamemode.PlayerSort.Score, "Whether to sort the lobby player list by last score or by total wins.");
            _graceTimer = configFile.Bind(Visuals, "Graffiti Race Timer", true, "If true, will display a timer during Graffiti Races.");
#if DEBUG
            _continuousDetectionMode = configFile.Bind(Debug, "Limb Collision Detection Mode", Limb.ContinuousDetectionMode.Unity, "Whether to use Unity's continous collision detection or a custom solution for ragdoll limbs.");
            _filterProfanity = configFile.Bind(ChatSettings, "Filter Profanity", true, "Whether to filter offensive words in the chat.");
            _debugLocalPlayer = configFile.Bind(Debug, "Debug Local Player", false, "Render the networked local player in the game.");
            _debugInfo = configFile.Bind(Debug, "Debug Info", false, "Shows debug stuff.");
            _invisible = configFile.Bind(Debug, "Invisible", false);
            _updatePlayers = configFile.Bind(Debug, "Update Players", true, "FOR STRESS TEST: update mpplayers");
            _updateLobbyUI = configFile.Bind(Debug, "Update Lobby UI", true, "FOR STRESS TEST: update lobby ui");
            _updateClientController = configFile.Bind(Debug, "Update Client Controller", true, "FOR STRESS TEST: update client controller");
            _updateLobbyController = configFile.Bind(Debug, "Update Lobby Controller", true, "FOR STRESS TEST: update client lobby controller");
            _updateNetworkClient = configFile.Bind(Debug, "Update Network Client", true, "FOR STRESS TEST: update net interface client");
            _spriteBaseline = configFile.Bind(Visuals, "Sprite Baseline", 0.8f, "DEBUG visual sprite baseline.");
#endif
            _networkInterface = configFile.Bind(Advanced, "Network Interface", NetworkInterfaces.LiteNetLib, "Networking library to use. Should match the server.");
            _useNativeSockets = configFile.Bind(Advanced, "Use Native Sockets", true, "Whether the networking library should use native sockets if available. Potentially better performance. Currently only supported via LiteNetLib networking.");
            _useNativeSockets.SettingChanged += (sender, args) =>
            {
                NetworkingEnvironment.UseNativeSocketsIfAvailable = UseNativeSockets;
            };
            _hostServer = configFile.Bind(Server, "Host Server", false, "Host a local server.");
            _ticksPerSecond = configFile.Bind(Server, "Ticks per second", 1f / Constants.DefaultNetworkingTickRate, "Networking updates per second for local server.");
            _maxPlayers = configFile.Bind(Server, "Max players", (ushort)64, "Max players for local server.");
            _offline = configFile.Bind(General, "Offline", false, "Run All City Network in singleplayer, offline mode.");
            _fallbackCharacter = configFile.Bind(General, "Fallback Character", CharacterNames.Red, "Character to display to other players when you're using a CrewBoom character they don't have.");
            _fallbackCharacter.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _fallbackOutfit = configFile.Bind(General, "Fallback Character Outfit", 0, "Outfit number to use for your fallback character.");
            _fallbackOutfit.SettingChanged += (sender, args) =>
            {
                var clientController = ClientController.Instance;
                clientController.InfrequentClientStateUpdateQueued = true;
            };
            _deathMessages = configFile.Bind(ChatSettings, "Show Player Death Messages", true, "Whether to send messages in chat when players die.");
            _hidePlayersOutOfView = configFile.Bind(Optimization, "Cull Players out of view", false, "Whether to cull players that are out of view, to save on resources.");
            _playerDrawDistance = configFile.Bind(Optimization, "Player draw distance", 20000f, "Distance at which players will be hidden to save on resources.");
            _playerLodEnabled = configFile.Bind(Optimization, "Player LOD enabled", false, "Whether to reduce player quality at a certain distance.");
            _playerLodDistance = configFile.Bind(Optimization, "Player LOD distance", 2500f, "Distance at which players will render at a lower quality to save on resources.");
            _hidePlayersInInactiveChunks = configFile.Bind(Optimization, "Cull Players in inactive chunks", false, "Whether to cull players that are at culled stage chunks to save on resources.");
            _optimizeOnePlayerAtATime = configFile.Bind(Optimization, "Optimize one Player at a time", true, "Only update visibility and LODs for one player at a time, to avoid stutters.");
            _loadCharactersAsync = configFile.Bind(CrewBoom, "Load Characters Async", true, "Loads characters from your ACN CrewBoom folder asynchronously to prevent stutters.");
            _reloadCharactersInLoadingScreens = configFile.Bind(CrewBoom, "Reload Characters", true, "Reloads your CrewBoom folder during loading screens in between stages. Allows you to add new characters at runtime.");
            _deathSequence = configFile.Bind(Misc, "Death Sequence", true, "Whether to play the death sequence when you die.");
            _smoothSprites = configFile.Bind(Visuals, "Smooth Sprites", true, "Whether to smooth out emojis and badges on render.");
            _smoothSprites.SettingChanged += (sender, args) =>
            {
                MPAssets.Instance.Sprites.spriteSheet.filterMode = SmoothSprites ? FilterMode.Bilinear : FilterMode.Point;
            };
            _theme = configFile.Bind(Visuals, "Theme", "Default", "Name of the theme to use. Will look in plugin/(plugin)/themes and config/BombRushMP.Plugin/themes");
            _ragdollOnHit = configFile.Bind(Misc, "Ragdoll On Hit", true, "Whether to ragdoll when receiving knockback.");
            _ragdollKey = configFile.Bind(Misc, "Ragdoll Key", KeyCode.X, "Press this key to ragdoll on demand and get up.");
        }

        public void Save()
        {
            _configFile.Save();
        }
    }
}
