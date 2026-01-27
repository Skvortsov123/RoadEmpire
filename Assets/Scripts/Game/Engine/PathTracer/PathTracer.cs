using UnityEngine;

public class PathTracer
{   //Algorithm for path tracing
	private BoundsInt bounds;
	private Square[,] squareMesh;

	public PathTracer(BoundsInt bounds)
	{
		this.bounds = bounds;
		squareMesh = new Square[bounds.size.x, bounds.size.y];
		generateMesh();
	}

	public void generateMesh()
	{
		for (int x = 0; x < getWidth(); x++)
		{
			for (int y = 0; y < getHeight(); y++)
			{
				setWall(x, y);
			}
		}
	}

	public void refresh()
	{
		for (int y = 0; y < getHeight(); y++)
		{
			for (int x = 0; x < getWidth(); x++)
			{
				if (getSquare(x, y) != null && getSquare(x, y).getDistance() == getMinDistanceSquare().getDistance())
				{
					getSquare(x, y).refreshNeighbors();
				}
			}
		}
	}

	public bool setRoad(int x, int y, int distance)
	{
		if (isValidCoord(x, y))
		{
			squareMesh[x, y] = new Square(this, x, y, distance);    //x, y must be the same as array index
			return true;
		}
		return false;
	}

	public bool setWall(int x, int y)
	{
		if (isValidCoord(x, y))
		{
			squareMesh[x, y] = null;
			return true;
		}
		return false;
	}

	public bool isValidCoord(int x, int y)
	{
		return x >= 0 && y >= 0 && x < squareMesh.GetLength(0) && y < squareMesh.GetLength(1);
	}

	public Square[] getNeighbors(int offsetX, int offsetY)
	{   //Return even null! //TODO: move back to Square?
		Square[] sqr = new Square[4];
		int[,] dirs = {
			{ 1, 0}, // right
			{ 0, -1}, // up
			{-1, 0}, // left
			{ 0, 1}  // down
		};
		for (int i = 0; i < 4; i++)
		{
			int x = dirs[i, 0] + offsetX;
			int y = dirs[i, 1] + offsetY;
			if (x >= 0 && y >= 0 && x < getWidth() && y < getHeight())
			{
				sqr[i] = getSquare(x, y);
			}
		}
		return sqr;
	}

	public int getNeighborsAmount(int offsetX, int offsetY)
	{   //Remove?
		int amount = 0;
		foreach (Square sqr in getNeighbors(offsetX, offsetY))
		{
			if (sqr != null)
			{
				amount++;
			}
		}
		return amount;
	}

	public Square getMinDistanceSquare()
	{
		Square sqMinDistance = null;
		for (int y = 0; y < getBounds().size.y; y++)
		{
			for (int x = 0; x < getBounds().size.x; x++)
			{
				Square sq = getSquare(x, y);
				if (sq != null && sq.getDistance() != -1)
				{
					if (sqMinDistance == null || sq.getDistance() < sqMinDistance.getDistance())
					{
						sqMinDistance = sq;
					}
				}
			}
		}
		return sqMinDistance;
	}

	public BoundsInt getBounds()
	{
		return bounds;
	}

	public Square[,] getSquareMesh()
	{
		return squareMesh;
	}

	public Square getSquare(int x, int y)
	{
		if (x >= 0 && y >= 0 && x < getWidth() && y < getHeight())
		{
			return this.getSquareMesh()[x, y];
		}
		return null;
	}

	public int getWidth()
	{
		return this.getSquareMesh().GetLength(0);
	}

	public int getHeight()
	{
		return this.getSquareMesh().GetLength(1);
	}
}
