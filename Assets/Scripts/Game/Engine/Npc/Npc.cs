using UnityEngine;
using System;


public class Npc : MonoBehaviour
{
	private Vector3 offsetCord = new Vector3(0.5f, 0.5f);	//So npc moves at middle of the way
    private float speed = 3;	//3
    private PathTracerWrapper ptw;
    private Vector3 targetCord;	//npc moves to this target

	public void init(PathTracerWrapper ptw)
	{
		this.ptw = ptw;
		targetCord = (Vector3Int)getNpcCord();
	}

	public bool stepMove()
	{
		if(ptw != null && moveTo(targetCord + offsetCord, Time.deltaTime)){	//TODO: closestSquare.getDistance() != -1 -> closestSquare != null
			refreshTargetCord();
			if(ptw.getSquareDistance(getNpcCord()) == 1){
				return true; //road finish
			}
		}
		return false;
	}

	private void refreshTargetCord()
	{
		Vector2Int? closestCord = getClosestCord();
		if(closestCord != null){
			targetCord = (Vector3Int)closestCord;
		}
	}

    private bool moveTo(Vector3 posTarget, float delta) {
	//variables
		float disToTarget = Mathf.Abs((transform.position - posTarget).magnitude);
		Vector3 dirToTarget = (posTarget - transform.position).normalized;
		Vector3 stepToTarget = dirToTarget * delta * speed;
	//logic
		if (stepToTarget.magnitude <= disToTarget){
			transform.position += stepToTarget;
		}else{
			transform.position = posTarget;
		}
		if (disToTarget == 0)
			return true;
		else
			return false;
	}

    private Vector2Int? getClosestCord(){	//2 termology: distance, squareDistance. Its different!
		//Variabels
		int[] directions = {1,0 , 1,1 , 0,1 , -1,1 , -1,0 , -1,-1 , 0,-1 , 1,-1};	//Directions to test
		Vector2Int? minDisCord = null;
		for(int i=0; i<directions.Length; i+=2){
			Vector2Int cordToCheck = new Vector2Int(getNpcCord().x + directions[i], getNpcCord().y + directions[i+1]);	//Square coord for testing
			//Logic
			bool isClose = Mathf.Abs(ptw.getSquareDistance(getNpcCord()) - ptw.getSquareDistance(cordToCheck)) <= 2;	//Check if sq is close enough to go there, prevent 45 move between walls
			bool isCloser = minDisCord == null || (ptw.getSquareDistance(cordToCheck) + getDistanceToPos(cordToCheck) < ptw.getSquareDistance((Vector2Int)minDisCord) + getDistanceToPos((Vector2Int)minDisCord));	//Check if sq is closer to target than sqMinDis'
			bool isValid = ptw.getSquareDistance(cordToCheck) > -1;
			if(isClose && isCloser && isValid){
				minDisCord = cordToCheck;
			}
		}
		return minDisCord;
	}

	private float getDistanceToPos(Vector2Int pos){	//Length that Npc must move to coords
		return Mathf.Sqrt(Mathf.Pow(getNpcCord().x - pos.x, 2) + Mathf.Pow(getNpcCord().y - pos.y, 2));
	}

	private Vector2Int getNpcCord()	//return digital(step, int) cord
	{
		return new Vector2Int((int)Mathf.Floor(transform.position.x), (int)Mathf.Floor(transform.position.y));
	}

    public void setSpeed(float speed)
    {
        this.speed = speed;
    }

}
