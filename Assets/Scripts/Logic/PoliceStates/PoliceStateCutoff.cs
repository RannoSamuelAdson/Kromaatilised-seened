using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PoliceStateCutoff : PoliceState
{

    // Tries to cutoff the player, by walking between the player and the nearest Hotspot
    public override void UpdateState(Player player, Police self)
    {
        Vector3 WalkDir = Vector3.zero;
        // When close enough, go straight at the player
        if ((player.transform.position - self.transform.position).magnitude <= 2f)
        {
            WalkDir = (player.transform.position - self.transform.position).normalized;
            self.transform.position += WalkDir * self.BaseMoveSpeed * Time.deltaTime;
            self.transform.rotation = Quaternion.LookRotation(WalkDir);
            return;
        }

        Hotspot[] HotspotObjects = GameObject.FindObjectsByType<Hotspot>();
        Vector3 NearestPos = getClosestHotspot(HotspotObjects, player.transform.position);


        // Go between Hotspot and player TODO
        Vector3 betweenVector = NearestPos - (NearestPos - player.transform.position) * 0.5f;

        WalkDir = (betweenVector - self.transform.position).normalized;
        self.transform.position += WalkDir * self.BaseMoveSpeed * Time.deltaTime;
        self.transform.rotation = Quaternion.RotateTowards(self.transform.rotation, player.transform.rotation, 1f);

        animator.ResetTrigger("Stand");
        animator.ResetTrigger("Walk");
        animator.SetTrigger("Run");
    }


    private Vector3 getClosestHotspot(Hotspot[] HotspotObjects, Vector3 playerPos) 
    {
        if (HotspotObjects.Length == 0) return playerPos;
        Vector3 closestHotspot = HotspotObjects[0].transform.position;

        Vector3 closestToPlayer = closestHotspot - playerPos;
        for (int i = 0; i < HotspotObjects.Length; i++) 
        {
            if (closestToPlayer.sqrMagnitude > (playerPos - HotspotObjects[i].transform.position).sqrMagnitude)
            {
                closestHotspot = HotspotObjects[i].transform.position;
                closestToPlayer = closestHotspot - playerPos;
            }
        }

        return closestHotspot;
    }

    public override void SetSpeed(float speed) 
    {
        MoveSpeed = speed * 6f;
    }

}
