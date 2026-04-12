using UnityEngine;

public enum BlockType { Air, Grass, Stone, Water }

public class Tile : MonoBehaviour
{
    public BlockType blockType;

    public Tile[] upNeighbours;       
    public Tile[] rightNeighbours;  
    public Tile[] downNeighbours;    
    public Tile[] leftNeighbours;     
    public Tile[] aboveNeighbours;    
    public Tile[] belowNeighbours;    
}