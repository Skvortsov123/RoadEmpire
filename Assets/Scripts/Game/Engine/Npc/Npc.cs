using UnityEngine;

public class Npc : MonoBehaviour
{
    private float speed = 3;
    private PathTracerWrapper ptw;
    private Vector2Int targetSquare;	//npc goes to it

    void Update()
    {
		stepMove();
    }

	private void stepMove()
	{
		if(ptw != null && moveTo(new Vector3(targetSquare.x, targetSquare.y), Time.deltaTime)){	//TODO: closestSquare.getDistance() != -1 -> closestSquare != null
			targetSquare = getClosestPos();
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

    private Vector2Int getClosestPos(){	//2 termology: distance, squareDistance. Its different!
		//Variabels
		Vector2Int npcPos = new Vector2Int((int)Mathf.Floor(transform.position.x), (int)Mathf.Floor(transform.position.y));
		int npcDistance = ptw.getSquareDistance(npcPos);
		int[] checkPos = {1,0 , 1,1 , 0,1 , -1,1 , -1,0 , -1,-1 , 0,-1 , 1,-1};	//Directions to test
		Vector2Int? sqMinPos = null;
		for(int i=0; i<checkPos.Length; i+=2){
			Vector2Int sqrPos = new Vector2Int(npcPos.x + checkPos[i], npcPos.y + checkPos[i+1]);	//Square coord for testing
			int sqrDistance = ptw.getSquareDistance(sqrPos);
			//Logic
			bool isClose = Mathf.Abs(npcDistance - sqrDistance) <= 2;	//Check if sq is close enough to go there, prevent 45 move between walls
			bool isCloser = sqMinPos == null || (sqrDistance + distanceToPos(sqrPos) < ptw.getSquareDistance((Vector2Int)sqMinPos));	//Check if sq is closer to target than sqMinDis
			if(isClose && isCloser){
				sqMinPos = sqrPos;
			}
		}	//TODO: if sqMinDis = -1 (not refreshed) then return null
		print(sqMinPos);
		return (Vector2Int)sqMinPos;
	}
	
	private float distanceToPos(Vector2Int pos){	//Length that Npc must move to coords
		int npcX = (int)Mathf.Floor(transform.position.x);
		int npcY = (int)Mathf.Floor(transform.position.y);
		return Mathf.Sqrt(Mathf.Pow(npcX - pos.x, 2) + Mathf.Pow(npcY - pos.y, 2));
	}

    public void setSpeed(float speed)
    {
        this.speed = speed;
    }

	public void setPtw(PathTracerWrapper ptw)
	{
		this.ptw = ptw;
	}
}
