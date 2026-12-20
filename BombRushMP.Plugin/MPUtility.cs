using BepInEx;
using BepInEx.Bootstrap;
using BombRushMP.Common;
using BombRushMP.Common.Packets;
using BombRushMP.Mono.Runtime;
using BombRushMP.Plugin.Patches;
using Reptile;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

namespace BombRushMP.Plugin
{
    public static class MPUtility
    {
        public static string GetOrCreateSystemGUID()
        {
            var guidDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NetworkInformation");
            Directory.CreateDirectory(guidDir);
            var guidPath = Path.Combine(guidDir, "cryptokey.dat");
            var guid = "";
            if (File.Exists(guidPath))
            {
                try
                {
                    guid = File.ReadAllText(guidPath);
                    if (!guid.IsNullOrWhiteSpace() && Guid.TryParse(guid, out _))
                        return guid;
                }
                catch
                {
                    
                }
            }
            guid = Guid.NewGuid().ToString();
            try
            {
                File.WriteAllText(guidPath, guid);
            }
            catch { 

            }
            return guid;
        }

        public static string GetHierarchyPath(GameObject go)
        {
            var path = go.name;
            var tf = go.transform;

            while (tf.parent != null)
            {
                tf = tf.parent;
                path = tf.name + "/" + path;
            }

            return path;
        }

        public static List<string> GetMyFlaggedMods(string[] bannedMods)
        {
            var myMods = Chainloader.PluginInfos.Keys;
            var flaggedMods = new List<string>();

            foreach (var mod in myMods)
            {
                var parsedMod = mod.ToLowerInvariant().Trim();
                if (parsedMod.IsNullOrWhiteSpace()) continue;
                foreach (var bannedMod in bannedMods)
                {
                    if (parsedMod.Contains(bannedMod))
                    {
                        flaggedMods.Add(mod);
                    }
                }
            }

            return flaggedMods;
        }

        public static int GenerateGameObjectID(GameObject obj)
        {
            string path = GetHierarchyPath(obj);
            return Compression.HashString(path + $"${obj.transform.GetSiblingIndex()}");
        }

        public static string ParseMessageEmojis(string message)
        {
            var builda = new StringBuilder();
            var inEmoji = false;
            var emojiContents = "";
            for(var i = 0; i < message.Length; i++)
            {
                if (!inEmoji)
                {
                    if (message[i] == ':')
                    {
                        inEmoji = true;
                        emojiContents = "";
                        continue;
                    }
                    else
                    {
                        builda.Append(message[i]);
                        continue;
                    }
                }
                else
                {
                    if (message[i] == ':')
                    {
                        inEmoji = false;
                        var finalEmoji = emojiContents.ToLowerInvariant();
                        if (MPAssets.Instance.Emojis.Sprites.TryGetValue(finalEmoji, out var finalSprite))
                        {
                            builda.Append($"<sprite={finalSprite}>");
                        }
                        else
                        {
                            builda.Append($":{emojiContents}:");
                        }
                        emojiContents = "";
                        continue;
                    }
                    else
                    {
                        emojiContents += message[i];
                        continue;
                    }
                }
            }
            if (inEmoji)
            {
                builda.Append($":{emojiContents}");
            }
            return builda.ToString();
        }

        public static string GetTeamName(LobbyState lobbyState, Team team, byte teamId)
        {
            var teamPlayers = lobbyState.Players.Where((x) => x.Value.Team == teamId);
            var setCrewName = false;
            var lastCrewName = "";
            foreach(var teamPlayer in teamPlayers)
            {
                var crewName = ClientController.Instance.Players[teamPlayer.Key].ClientState.CrewName;
                if (!setCrewName)
                {
                    setCrewName = true;
                    lastCrewName = crewName;
                }
                else
                {
                    if (crewName != lastCrewName)
                        return "";
                }
            }
            return lastCrewName;
        }

        public static string GetCrewDisplayName(string name)
        {
            name = TMPFilter.Sanitize(name);
            name = TMPFilter.FilterTags(name, MPSettings.Instance.ChatCriteria);
            name = TMPFilter.CloseAllTags(name);
            if (ProfanityFilter.TMPContainsProfanity(name))
            {
                if (MPSettings.Instance.FilterProfanity)
                    name = "";
                else
                    name += ProfanityFilter.FilteredIndicator;
            }
            name = name.Trim();
            if (TMPFilter.RemoveAllTags(name).IsNullOrWhiteSpace())
                name = "";
            return name;
        }

        public static string GetPlayerDisplayName(string name)
        {
            name = TMPFilter.Sanitize(name);
            name = TMPFilter.FilterTags(name, MPSettings.Instance.ChatCriteria);
            name = TMPFilter.CloseAllTags(name);
            if (ProfanityFilter.TMPContainsProfanity(name))
            {
                if (MPSettings.Instance.FilterProfanity)
                    name = ProfanityFilter.CensoredName;
                else
                    name += ProfanityFilter.FilteredIndicator;
            }
            name = name.Trim();
            if (TMPFilter.RemoveAllTags(name).IsNullOrWhiteSpace())
                name = MPSettings.DefaultName;
            return name;
        }

        public static string GetPlayerDisplayNameWithoutTags(ClientState clientState)
        {
            var name = clientState.Name;
            name = TMPFilter.RemoveAllTags(GetPlayerDisplayName(name));
            var user = clientState.User;
            if (AprilClient.GetAprilEventEnabled())
            {
                name = $"<sprite={AprilClient.GetBadgeForName(clientState.Name)}> {name}";
            }
            if (clientState.ShowBadges)
            {
                foreach (var badge in user.Badges)
                {
                    name = $"<sprite={badge}> {name}";
                }
            }
            return name;
        }

        public static int[] FilterBadgesToPreferences(int[] badges)
        {
            if (MPSettings.Instance.ChatBadgeDisplayMode == MPSettings.BadgeDisplayModes.Full)
                return badges;
            var newBadges = new List<int>();
            var oldBadges = badges.Reverse();
            foreach(var badge in oldBadges)
            {
                if (badge == 0)
                {
                    newBadges.Add(0);
                }
                else
                {
                    if (MPSettings.Instance.ChatBadgeDisplayMode == MPSettings.BadgeDisplayModes.None) break;
                    if (MPSettings.Instance.ChatBadgeDisplayMode == MPSettings.BadgeDisplayModes.Compact)
                    {
                        newBadges.Add(badge);
                        break;
                    }
                }
            }
            newBadges.Reverse();
            return newBadges.ToArray();
        }

        public static string GetPlayerDisplayName(ClientState clientState, bool forChat)
        {
            var name = clientState.Name;
            name = GetPlayerDisplayName(name);
            var user = clientState.User;
            if (AprilClient.GetAprilEventEnabled())
            {
                name = $"<sprite={AprilClient.GetBadgeForName(clientState.Name)}> {name}";
            }
            if (clientState.ShowBadges)
            {
                var badges = user.Badges;
                if (forChat)
                    badges = FilterBadgesToPreferences(user.Badges);
                foreach (var badge in badges)
                {
                    name = $"<sprite={badge}> {name}";
                }
            }
            return name;
        }

        public static void PlaceCurrentPlayer(Vector3 position, Quaternion rotation)
        {
            PlacePlayer(WorldHandler.instance.GetCurrentPlayer(), position, rotation);
        }

        public static void PlacePlayer(Player player, Vector3 position, Quaternion rotation)
        {
            player.CompletelyStop();
            WorldHandler.instance.PlacePlayerAt(player, position, rotation, true);
            player.CompletelyStop();
            player.SetPosAndRotHard(position, rotation);
        }

        public static void PlayerHitboxesToEnemy(Player player)
        {
            var allTransforms = player.GetComponentsInChildren<Transform>(true);
            foreach (var transform in allTransforms)
            {
                if (transform.gameObject.layer == Layers.PlayerHitbox)
                    transform.gameObject.layer = Layers.EnemyHitbox;
            }
        }

        public static Player CreateMultiplayerPlayer(Characters character, int outfit, MPPlayer multiplayerPlayer)
        {
            if (character == Characters.NONE)
                character = Characters.metalHead;
            if (outfit < 0 || outfit > 3)
                outfit = 0;
            var clientController = ClientController.Instance;
            var worldHandler = WorldHandler.instance;
            Player player = UnityEngine.Object.Instantiate(worldHandler.playerPrefab, Vector3.zero, Quaternion.identity).GetComponent<Player>();
            player.tf.SetAsFirstSibling();
            player.motor._rigidbody.isKinematic = true;
            player.motor._rigidbody.useGravity = false;
            worldHandler.RegisterPlayer(player);
            worldHandler.InitPlayer(player, character, outfit, PlayerType.NONE, MoveStyle.SKATEBOARD, Crew.PLAYERS);
            clientController.MultiplayerPlayerByPlayer[player] = multiplayerPlayer;
            Core.OnCoreUpdatePaused -= player.OnCoreUpdatePaused;
            Core.OnCoreUpdateUnPaused -= player.OnCoreUpdateUnPaused;
            PlayerHitboxesToEnemy(player);
            if (!MPSettings.Instance.PlayerDopplerEnabled)
            {
                var audios = player.GetComponentsInChildren<AudioSource>(true);
                foreach(var audio in audios)
                {
                    audio.dopplerLevel = 0f;
                }
            }
            PlayerComponent.Get(player).SkinLoaded += multiplayerPlayer.OnSkinLoaded;
            return player;
        }

        public static string RemoveCrewTag(string text)
        {
            var rich = new Regex(@"\[[^\]]*\]");
            text = rich.Replace(text, string.Empty);
            return text;
        }

        public static bool IsMultiplayerPlayer(Player player)
        {
            var clientController = ClientController.Instance;
            if (clientController == null) return false;
            return clientController.MultiplayerPlayerByPlayer.ContainsKey(player);
        }

        public static MPPlayer GetMuliplayerPlayer(Player player)
        {
            if (!IsMultiplayerPlayer(player)) return null;
            var clientController = ClientController.Instance;
            return clientController.MultiplayerPlayerByPlayer[player];
        }

        public static void PlayAnimationOnMultiplayerPlayer(Player player, int newAnim, bool forceOverwrite = false, bool instant = false, float atTime = -1)
        {
            PlayerPatch.PlayAnimPatchEnabled = false;
            try
            {
                player.PlayAnim(newAnim, forceOverwrite, instant, atTime);
            }
            finally
            {
                PlayerPatch.PlayAnimPatchEnabled = true;
            }
        }

        public static bool GetRagdollAllowed()
        {
            var ply = PlayerComponent.GetLocal();
            if (ply.HasPropDisguise) 
                return false;
            var clientController = ClientController.Instance;
            if (!clientController.Connected)
                return true;
            var user = clientController.GetLocalUser();
            if (user != null && user.IsModerator)
                return true;
            if (clientController.ServerState.Tags.Contains(PlayerRagdoll.RagdollDisallowedTag))
                return false;
            return true;
        }

        public static void SetUpPlayerForGameStateUpdate()
        {
            var playerComp = PlayerComponent.GetLocal();
            if (playerComp.Ragdoll.Active)
            {
                playerComp.Ragdoll.StopRagdoll();
            }
            if (MinecraftPlayer.Instance != null)
            {
                MinecraftPlayer.Instance.Kill();
            }
            CloseMenusAndSpectator();
            var uiManager = Core.Instance.UIManager;
            if (uiManager.menuNavigationController.IsMenuPartOfMenuStack(uiManager.pauseMenu))
            {
                uiManager.pauseMenu.ResumeCurrentGame();
            }
            Core.Instance.UIManager.PopAllMenusInstant();
            var grafGame = GameObject.FindObjectOfType<GraffitiGame>();
            if (grafGame != null)
                grafGame.CancelGame();
            var player = WorldHandler.instance.GetCurrentPlayer();
            if (player.IsDead())
                Revive();
            var tps = GameObject.FindObjectsOfType<Teleport>();
            foreach(var tp in tps)
            {
                if (tp.teleportRoutine != null)
                {
                    tp.StopAllCoroutines();
                    tp.teleportRoutine = null;
                }
            }
            Core.Instance.UIManager.effects.fullScreenFade.gameObject.SetActive(false);
        }

        public static void CloseMenusAndSpectator()
        {
            var spectatorController = SpectatorController.Instance;
            if (spectatorController != null)
                spectatorController.EndSpectating();
            var playerList = PlayerListUI.Instance;
            if (playerList != null)
                playerList.Displaying = false;
            var statsUi = StatsUI.Instance;
            if (statsUi != null && statsUi.Displaying)
                statsUi.Deactivate();
            var textInput = TextInput.Instance;
            if (textInput != null && textInput.Open)
                textInput.Cancel();
        }

        public static bool AnyMenusOpen()
        {
            var playerList = PlayerListUI.Instance;
            if (playerList.Displaying)
                return true;
            var statsUi = StatsUI.Instance;
            if (statsUi.Displaying)
                return true;
            return false;
        }

        public static bool IsCarNormalHarmful(Car car, Vector3 normal)
        {
            var bwDot = Vector3.Dot(normal, -car.transform.forward);
            if (bwDot >= 0.2f) return false;
            var upDot = Vector3.Dot(normal, car.transform.up);
            if (upDot >= 0.5f) return false;
            return true;
        }

        public static void Revive()
        {
            var playerComp = PlayerComponent.GetLocal();
            if (playerComp.Ragdoll.Active)
            {
                playerComp.Ragdoll.StopRagdoll();
            }
            var deathSequence = DeathSequenceController.Instance;
            if (deathSequence != null)
            {
                deathSequence.End();
            }
            var dieMenu = Core.instance.UIManager.dieMenu;
            var player = WorldHandler.instance.GetCurrentPlayer();
            player.Revive();
            player.cam.cam.clearFlags = CameraClearFlags.Skybox;
            player.cam.cam.cullingMask = WorldHandler.GetGameplayCameraCullingMask();
            player.CompletelyStop();
            dieMenu.baseModule.UnPauseGame(PauseType.GameOver);
            dieMenu.StopAllCoroutines();
            dieMenu.uIManager.PopAllMenusInstant();
            player.ui.TurnOn(true);
            var currentStageProgress = Core.Instance.SaveManager.CurrentSaveSlot.GetCurrentStageProgress();
            PlaceCurrentPlayer(currentStageProgress.respawnPos, Quaternion.Euler(currentStageProgress.respawnRot));
            player.motor.SetKinematic(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (MinecraftPlayer.Instance != null)
            {
                MinecraftPlayer.Instance.Kill();
            }
        }

        public static PublicToilet GetCurrentToilet()
        {
            var sequenceHandler = SequenceHandler.instance;

            if (sequenceHandler.IsInSequence())
            {
                var sequence = sequenceHandler.sequence;
                if (sequence != null && sequence.state == UnityEngine.Playables.PlayState.Playing)
                {
                    var toilet = sequence.GetComponentInParent<PublicToilet>(true);
                    if (toilet != null)
                    {
                        return toilet;
                    }
                }
            }

            return null;
        }

        public static bool IsChristmas()
        {
            return true;
        }

        public static void PingInMap(GameObject go, float duration)
        {
            var mapController = Mapcontroller.Instance;
            var pin = mapController.CreatePin(MapPin.PinType.StoryObjectivePin);

            pin.AssignGameplayEvent(go);
            pin.InitMapPin(MapPin.PinType.StoryObjectivePin);
            pin.OnPinEnable();

            // THX SLOPCREW! For code below.
            var pinInObj = pin.transform.Find("InViewVisualization").gameObject;
            var meshRender = pinInObj.GetComponentInChildren<MeshRenderer>();
            GameObject.Destroy(meshRender);

            pin.SetLocation();

            var temp = pin.gameObject.AddComponent<TemporaryMapPin>();
            temp.Initialize(duration, pin);
        }

        public static void MakePlayerDance(Player ply)
        {
            ply.PlayAnim(ply.characterVisual.bounceAnimHash, true, true);
        }

        public static void BreakAllBreakables()
        {
            var breakables = GameObject.FindObjectsOfType<BreakableObject>(true);
            foreach (var breakable in breakables)
            {
                breakable.gameObject.SetActive(false);
            }
        }

        public static void ResetProps()
        {
            WorldHandler.instance.SceneObjectsRegister.stageChunks.ForEach(chunk =>
            {
                var junkBehaviour = chunk.junkBehaviour;
                junkBehaviour.kickedJunkIndex = 0;
                junkBehaviour.nonupdatingJunkIndex = 0;
                foreach (var junk in junkBehaviour.totalJunk)
                {
                    JunkBehaviour.RestoreSingle(junkBehaviour, junk);
                }
            });

            var junkStageHandlers = GameObject.FindObjectsOfType<JunkStageHandler>();
            foreach (var junkStageHandler in junkStageHandlers)
            {
                var junkBehaviour = junkStageHandler.junkBehaviour;
                junkBehaviour.kickedJunkIndex = 0;
                junkBehaviour.nonupdatingJunkIndex = 0;
                foreach (var junk in junkBehaviour.totalJunk)
                {
                    JunkBehaviour.RestoreSingle(junkBehaviour, junk);
                }
            }
        }
    }
}
