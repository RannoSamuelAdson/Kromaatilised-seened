using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PoliceStateCutoff : PoliceState
{
    // Tries to cutoff the player, by walking between the player and the nearest Hotspot
    public override Vector3 UpdateState(Player player, ArrayList polices, Police self)
    {

        // When close enough, go straight at the player
        if ((player.transform.position - self.transform.position).magnitude <= 6f)
        {
            return player.transform.position - self.transform.position;
        }

        Hotspot[] HotspotObjects = GameObject.FindObjectsByType<Hotspot>();
        Vector3 NearestPos = getClosestHotspot(HotspotObjects, player.transform.position);


        // Go between Hotspot and player TODO
        Vector3 betweenVector = NearestPos;
        return betweenVector - self.transform.position;
    }


    private Vector3 getClosestHotspot(Hotspot[] HotspotObjects, Vector3 playerPos) 
    {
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

}
