using UnityEngine;

public class Npc : MonoBehaviour
{
    private float speed = 3;	//3
    private PathTracerWrapper ptw;
    private Vector3 targetSquare;    //npc goes to it

	public void init(PathTracerWrapper ptw)
	{
		this.ptw = ptw;
		targetSquare = (Vector3Int)getClosestCord();
	}

    public void onTick()
    {
		stepMove();
    }

	private void stepMove()
	{
		if(ptw != null && moveTo(targetSquare + new Vector3(0.5f, 0.5f), Time.deltaTime)){	//TODO: closestSquare.getDistance() != -1 -> closestSquare != null
			targetSquare = (Vector3Int)getClosestCord();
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
		Vector2Int npcCord = new Vector2Int((int)Mathf.Floor(transform.position.x), (int)Mathf.Floor(transform.position.y));
		int[] directions = {1,0 , 1,1 , 0,1 , -1,1 , -1,0 , -1,-1 , 0,-1 , 1,-1};	//Directions to test
		Vector2Int? minDisCord = null;
		for(int i=0; i<directions.Length; i+=2){
			Vector2Int cordToCheck = new Vector2Int(npcCord.x + directions[i], npcCord.y + directions[i+1]);	//Square coord for testing
			//Logic
			bool isClose = Mathf.Abs(ptw.getSquareDistance(npcCord) - ptw.getSquareDistance(cordToCheck)) <= 2;	//Check if sq is close enough to go there, prevent 45 move between walls
			bool isCloser = minDisCord == null || (ptw.getSquareDistance(cordToCheck) + distanceToPos(cordToCheck) < ptw.getSquareDistance((Vector2Int)minDisCord) + distanceToPos((Vector2Int)minDisCord));	//Check if sq is closer to target than sqMinDis'
			bool isValid = ptw.getSquareDistance(cordToCheck) > -1;
			if(isClose && isCloser && isValid){
				minDisCord = cordToCheck;
			}
		}
		return minDisCord;
	}
	
	private float distanceToPos(Vector2Int pos){	//Length that Npc must move to coords
		int npcX = (int)Mathf.Floor(transform.position.x);	//Use vector2int
		int npcY = (int)Mathf.Floor(transform.position.y);
		return Mathf.Sqrt(Mathf.Pow(npcX - pos.x, 2) + Mathf.Pow(npcY - pos.y, 2));
	}

    public void setSpeed(float speed)
    {
        this.speed = speed;
    }
}
