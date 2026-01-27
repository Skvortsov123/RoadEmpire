using UnityEngine;

public class Square
{
    private PathTracer pt;
	private int[] cord = new int[2]; //x, y TODO:Nahyi?
	private int distance = -1;	//Distance to goal, -1 means not defined.
	
	public Square(PathTracer pt, int x, int y, int dis){
		this.pt = pt;
		cord[0] = x;
		cord[1] = y;
		this.distance = dis;
	}
	
	public virtual void refresh(){	//find closest neighbor, set distance+1
		for(int i=0; i<4; i++){
			Square sqr = getNeighbors()[i];
			if(sqr != null && sqr.getDistance() != -1 &&
				(getDistance() == -1 ||
	 				(sqr.getDistance() < getDistance() - 1))){ //Refresh self
				setDistance(sqr.getDistance()+1);
				refreshNeighbors();
			}
		}
	}
	
	public void refreshNeighbors(){
		for(int i=0; i<4; i++){
			Square sqr = getNeighbors()[i];
			if(sqr != null){	//Refresh neighbor
				sqr.refresh();
			}
		}
	}
	
	public void setCord(int[] cord){
		this.cord = cord;
	}
	
	public void setDistance(int dis){
		this.distance = dis;
	}
	
	public Square[] getNeighbors(){
		return pt.getNeighbors(getCord()[0], getCord()[1]);
	}
	
	public int[] getCord(){
		return cord;
	}
	
	public virtual int getDistance(){
		return distance;
	}
	
	public override string ToString(){
		return "[x"+cord[0] + " y" + cord[1]+" dis"+getDistance()+"]";
	}
}
