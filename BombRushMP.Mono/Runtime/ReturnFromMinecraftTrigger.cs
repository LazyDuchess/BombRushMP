using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
#if PLUGIN
using Reptile;
using BombRushMP.PluginCommon;
#endif

namespace BombRushMP.Mono.Runtime
{
    public class ReturnFromMinecraftTrigger : MonoBehaviour
    {
#if PLUGIN
        private void OnTriggerEnter(Collider other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player == null) return;
            if (player.isAI) return;
            if (!player.IsGrounded()) return;
            var currentStageProgress = Core.Instance.SaveManager.CurrentSaveSlot.GetCurrentStageProgress();
            player.CompletelyStop();
            WorldHandler.instance.PlacePlayerAt(player, currentStageProgress.respawnPos, Quaternion.Euler(currentStageProgress.respawnRot), true);
            player.CompletelyStop();
            player.SetPosAndRotHard(currentStageProgress.respawnPos, Quaternion.Euler(currentStageProgress.respawnRot));
            if (MinecraftPlayer.Instance != null)
                MinecraftPlayer.Instance.Kill();
            var exitSkins = new Common.SpecialSkins[] { Common.SpecialSkins.Steve, Common.SpecialSkins.RedMinecraft };
            SharedUtils.SetLocalSpecialSkin(exitSkins[UnityEngine.Random.Range(0, exitSkins.Length)]);
        }
#endif
    }
}
