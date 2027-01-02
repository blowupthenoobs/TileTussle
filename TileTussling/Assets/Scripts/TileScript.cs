using System.Collections;
using System.Collections.Generic;
using MapStuff;
using UnityEngine;
using UnityEngine.Events;

public class TileScript : MonoBehaviour
{
    private SpriteRenderer image;
    public TileType tileType;
    public GameObject heldItem;

    public TileScript topTile, rightTile, bottomTile, leftTile;
    public Sprite grassTile;
    public Sprite redFlowerTile;
    public Sprite whiteFlowerTile;
    public Sprite sandTile;
    public Sprite waterTile;
    public static UnityAction clearTileEffects;
    [SerializeField] GameObject highlighter;
    [SerializeField] float opacityNumber;
    
    void Awake()
    {
        image = gameObject.GetComponent<SpriteRenderer>();
    }

    public void Spawn(TileType type)
    {
        tileType = type;
        GetNeighbors();
        clearTileEffects += ResetTileColor;

        if(type == TileType.rockGrass)
        {
            ObtainItem(Instantiate(TileManagerScript.Instance.rock, transform.position, transform.rotation));
            tileType = TileType.grass;    
        }
        if(type == TileType.rockSand)
        {
            ObtainItem(Instantiate(TileManagerScript.Instance.rock, transform.position, transform.rotation));
            tileType = TileType.sand;    
        }
        if(type == TileType.treeGrass)
        {
            ObtainItem(Instantiate(TileManagerScript.Instance.tree, transform.position, transform.rotation));
            tileType = TileType.grass;
        }
        if(type == TileType.playerGrass)
        {
            ObtainItem(Instantiate(TileManagerScript.Instance.playerPrefab, transform.position, transform.rotation));
            tileType = TileType.grass;    
        }
        if(type == TileType.enemyGrass)
        {
            ObtainItem(Instantiate(TileManagerScript.Instance.enemyPrefab, transform.position, transform.rotation));
            tileType = TileType.grass;    
        }
        
        GetComponent<SpriteRenderer>().color = Color.white;
        GetComponent<SpriteRenderer>().sprite = GetTileSprite(tileType);
    }

    public void ObtainItem(GameObject item)
    {
        heldItem = item;
        item.transform.SetParent(transform);
        heldItem.SendMessage("UpdateSpriteOrder", transform.position.y);
    }

    public void RelinquishItem()
    {
        heldItem = null;
    }

    public void DamageHeldItem()
    {
        heldItem.SendMessage("AttackItem");
    }

    void GetNeighbors()
    {
        leftTile = TileManagerScript.Instance.GetTile((int)transform.position.x - 1, (int)transform.position.y)?.GetComponent<TileScript>();
        bottomTile = TileManagerScript.Instance.GetTile((int)transform.position.x, (int)transform.position.y - 1)?.GetComponent<TileScript>();

        leftTile?.GiveRightNeighbor(this);
        bottomTile?.GiveTopNeighbor(this);
    }

    public void MakeBlue()
    {
        var blu = Color.blue;
        blu.a = opacityNumber/255f;
        highlighter.GetComponent<SpriteRenderer>().color = blu;
        highlighter.SetActive(true);
    }

    public void MakeRed()
    {
        if(heldItem != null)
        {
            var reed = Color.red;
            reed.a = opacityNumber/255f;
            highlighter.GetComponent<SpriteRenderer>().color = reed;
            highlighter.SetActive(true);
        }
    }

    public void GetTilesOfDistance(int distance, Vector2 start)
    {
        if(heldItem != null && start != (Vector2)transform.position)
            MakeRed();
        else if(tileType != TileType.empty)
        {
            MakeBlue();

            if(distance > 0)
            {
                rightTile.GetTilesOfDistance(distance - 1, start);
                topTile.GetTilesOfDistance(distance - 1, start);
                leftTile.GetTilesOfDistance(distance - 1, start);
                bottomTile.GetTilesOfDistance(distance - 1, start);    
            }
            if(distance == 0)
            {
                rightTile.MakeRed();
                topTile.MakeRed();
                leftTile.MakeRed();
                bottomTile.MakeRed();
            }
        }
    }

    public void PassHeldItemToDirection(Vector2 direction)
    {
        GetNeighborOfDirection(direction).ObtainItem(heldItem);
        heldItem = null;
    }



    public TileScript GetNeighborOfDirection(Vector2 direction)
    {
        if(direction == Vector2.up)
            return topTile;
        if(direction == Vector2.down)
            return bottomTile;
        if(direction == Vector2.left)
            return leftTile;
        if(direction == Vector2.right)
            return rightTile;
        
        Debug.Log("no tile for following direction");
        Debug.Log(direction);
        return this;    
    }

    public void GiveRightNeighbor(TileScript neighbor)
    {
        rightTile = neighbor;
    }

    public void GiveTopNeighbor(TileScript neighbor)
    {
        topTile = neighbor;
    }
    private void ResetTileColor()
    {
        GetComponent<SpriteRenderer>().color = Color.white;
        highlighter.SetActive(false);
    }

    public Sprite GetTileSprite(TileType type)
    {
        switch(type)
        {
            case TileType.empty:
                return waterTile;
            case TileType.grass:
                return grassTile;
            case TileType.redFlowerGrass:
                return redFlowerTile;
            case TileType.whiteFlowerGrass:
                return whiteFlowerTile;
            case TileType.sand:
                return sandTile;
            case TileType.playerGrass:
                return grassTile;
            case TileType.enemyGrass:
                return grassTile;
            default:
                return waterTile;
        }
    }

    // public Color GetTileColor(TileType type) //Depricated
    // {
    //     switch(type)
    //     {
    //         case TileType.empty:
    //             return new Color(64f/255f, 64f/255f, 64f/255f, 1);
    //         case TileType.grass:
    //             return Color.green;
    //         case TileType.sand:
    //             return Color.yellow;
    //         case TileType.playerGrass:
    //             return Color.green;
    //         case TileType.enemyGrass:
    //             return Color.green;
    //         default:
    //             return Color.magenta;
    //     }
    // }
}
