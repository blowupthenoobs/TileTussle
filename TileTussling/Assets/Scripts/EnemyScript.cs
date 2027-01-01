using System.Collections;
using System.Collections.Generic;
using MapStuff;
using UnityEngine;

public class EnemyScript : TileItemScript
{
    public static EnemyScript Instance;
    public enum MoveAction {up, down, left, right, attackUp, attackDown, attackLeft, attackRight};
    [SerializeField] int obstacleInPathPenalty;
    [SerializeField] float moveSpeed;
    [SerializeField] int moveActions;
    public bool executingMoves;

    //Animation Stuff
    [SerializeField] Animator enemySpriteAnimator;
    [SerializeField] Animator swordAnimator;
    [SerializeField] GameObject swordHolder;
    [SerializeField] Vector2 initialOffset;

    private struct path
    {
        public List<MoveAction> actionList;
        public int actionCost;
        public TileScript finalPosition;

        public static path startNewPath()
        {
            path obj = new path();
            obj.actionList = new List<MoveAction>();
            obj.actionCost = 0;
            return obj;
        }

        public static path branchFromPath(path previous)
        {
            path obj = new path();
            obj.actionList = new List<MoveAction>(previous.actionList);
            obj.actionCost = previous.actionCost;
            return obj;
        }
    }

    private path invalid = new path();

    private List<path> paths = new List<path>();

    void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        invalid.actionCost = 10000;
        invalid.actionList = null;
    }

    public void Update()
    {
        // if(Input.GetKeyDown(KeyCode.Space))
        //     GetToPlayer();
    }

    public void GetToPlayer()
    {
        StartCoroutine(FollowPath(new List<MoveAction>(GetPathToPlayer().actionList)));
    }

    private IEnumerator FollowPath(List<MoveAction> trail)
    {
        
        executingMoves = true;
        yield return null;

        enemySpriteAnimator.SetBool("Moving", true);
        var lastWayPoint = transform.position;
        var spacesTraveled = 0;
        var brokeWall = false;

        while(spacesTraveled < moveActions && spacesTraveled < trail.Count && !brokeWall)
        {
            if(transform.parent.gameObject.GetComponent<TileScript>().GetNeighborOfDirection(GetDirectionOfAction(trail[spacesTraveled])).heldItem == null)
            {
                transform.position = Vector2.MoveTowards(transform.position, (Vector2)lastWayPoint + GetDirectionOfAction(trail[spacesTraveled]), moveSpeed * Time.deltaTime);

                if(transform.position == lastWayPoint + (Vector3)GetDirectionOfAction(trail[spacesTraveled]))
                {
                    transform.parent.gameObject.GetComponent<TileScript>().PassHeldItemToDirection(GetDirectionOfAction(trail[spacesTraveled]));
                    lastWayPoint = transform.position;
                    spacesTraveled++;
                }
                yield return null;
            }
            else
            {
                enemySpriteAnimator.SetBool("Moving", false);
                while(!enemySpriteAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
                {
                    yield return null;
                }

                swordHolder.transform.position = transform.position + (Vector3)initialOffset + (Vector3)GetDirectionOfAction(trail[spacesTraveled]);

                swordAnimator.SetTrigger("AttackAnimation");
                yield return null;
                while(swordAnimator.gameObject.transform.rotation.eulerAngles.z != 110)
                {
                    yield return null;
                }

                transform.parent.gameObject.GetComponent<TileScript>().GetNeighborOfDirection(GetDirectionOfAction(trail[spacesTraveled])).DamageHeldItem();
                // Debug.Log("Did an attack >:D");
                brokeWall = true;

                
                while(!swordAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
                {
                    yield return null;
                }
                swordHolder.transform.position = transform.position;
            }
        }

        if(spacesTraveled == trail.Count && !brokeWall)
        {
            
            enemySpriteAnimator.SetBool("Moving", false);
            while(!enemySpriteAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                yield return null;
            }

            swordHolder.transform.position = transform.position + (Vector3)initialOffset + PlayerScript.player.transform.position - transform.position;

            swordAnimator.SetTrigger("AttackAnimation");
            yield return null;
            while(swordAnimator.gameObject.transform.rotation.eulerAngles.z != 110)
            {
                yield return null;
            }

            transform.parent.gameObject.GetComponent<TileScript>().GetNeighborOfDirection(PlayerScript.player.transform.position - transform.position).DamageHeldItem();
            // Debug.Log("Did an attack >:D");
            brokeWall = true;

            
            while(!swordAnimator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                yield return null;
            }
            swordHolder.transform.position = transform.position;
            MenuControlsScript.Instance.LoseGame();
            // Debug.Log("Caught Player :O");
        }
        
        enemySpriteAnimator.SetBool("Moving", false);
        executingMoves = false;
    }

    private path GetPathToPlayer()
    {
        CalculateCostToEachTile();
        var target = PlayerScript.player.transform.parent.GetComponent<TileScript>();
        var topPath = GetPathToTile(target.topTile);
        var bottomPath = GetPathToTile(target.bottomTile);
        var leftPath = GetPathToTile(target.leftTile);
        var rightPath = GetPathToTile(target.rightTile);

        List<path> cheapestPaths = new List<path>();
        int cheapestCost = topPath.actionCost;
        if(bottomPath.actionCost < cheapestCost)
            cheapestCost = bottomPath.actionCost;
        if(leftPath.actionCost < cheapestCost)
            cheapestCost = leftPath.actionCost;
        if(rightPath.actionCost < cheapestCost)
            cheapestCost = rightPath.actionCost;

        if(cheapestCost == topPath.actionCost)
            cheapestPaths.Add(topPath);
        if(cheapestCost == bottomPath.actionCost)
            cheapestPaths.Add(bottomPath);
        if(cheapestCost == leftPath.actionCost)
            cheapestPaths.Add(leftPath);
        if(cheapestCost == rightPath.actionCost)
            cheapestPaths.Add(rightPath);
        
        return cheapestPaths[Random.Range(0, cheapestPaths.Count)];
    }

    private path GetPathToTile(TileScript target)
    {
        List<path> possiblePaths = new List<path>();
        foreach(path potential in paths)
        {
            if(potential.finalPosition == target)
                possiblePaths.Add(potential);;
        }

        if(possiblePaths.Count > 0)
            return possiblePaths[Random.Range(0, possiblePaths.Count)];
        else
        {
            // Debug.Log("invalid Tile");
            return invalid;
        }
    }

    private void CalculateCostToEachTile()
    {
        // trick is to start from your tile, and get every direction from there. After assigning those tiles a path, you make new paths continuing from the old ones.
        //If the paths lead up to the same spaces as a previous path, compare costs. If one of them is higher, delete it from the list.
        //Should theoretically end once all tiles have been assigned a cost to get to them

        paths.Clear(); //Remove them old invalid paths
        var startingTile = transform.parent.gameObject.GetComponent<TileScript>();
        var pathStart = path.startNewPath();
        pathStart.finalPosition = startingTile;
        pathStart.actionCost = 0;
        paths.Add(pathStart);
        CalculateAdjacentPathings(pathStart);
    }

    private void CalculateAdjacentPathings(path originalPath)
    {
        var topTile = originalPath.finalPosition.topTile;
        var leftTile = originalPath.finalPosition.leftTile;
        var bottomTile = originalPath.finalPosition.bottomTile;
        var rightTile = originalPath.finalPosition.rightTile;

        BranchPathToTile(originalPath, topTile, MoveAction.up);
        BranchPathToTile(originalPath, leftTile, MoveAction.left);
        BranchPathToTile(originalPath, bottomTile, MoveAction.down);
        BranchPathToTile(originalPath, rightTile, MoveAction.right);
    }

    private void BranchPathToTile(path originalPath, TileScript newTile, MoveAction direction)
    {
        if(TileIsValidPath(newTile))
        {
            var newPath = path.branchFromPath(originalPath);
            newPath.finalPosition = newTile;
            newPath.actionList.Add(direction);
            newPath.actionCost++;

            if(newTile.heldItem != null)
                newPath.actionCost += obstacleInPathPenalty;
            // if(newTile.heldItem != null) //This thing causes a lot of lag, lol
            //     Debug.Log(newTile.heldItem);
            bool isCheapestPath = true;
            for(int i = 0; i < paths.Count; i++)
            {
                if(paths[i].finalPosition == newTile)
                {
                    if(paths[i].actionCost > newPath.actionCost)
                    {
                        paths.RemoveAt(i);
                        i--; // Needs to repeat the index since we're removing the one it's currently on
                    }
                    else if(paths[i].actionCost < newPath.actionCost)
                    {
                        isCheapestPath = false;
                        break;
                    }
                }
            }

            if(isCheapestPath)
            {
                paths.Add(newPath);
                CalculateAdjacentPathings(newPath);
            }
        }
    }

    private bool TileIsValidPath(TileScript tile)
    {
        return (tile.tileType != TileType.empty);
    }

    private void CalculatePathToPlayer()
    {
        // First get distance between the player
        // Maybe use A* algorithm?
        var distanceToCross = PlayerScript.player.transform.position - transform.position;

    }
    
    public MoveAction GetActionFromDirection(Vector2 direction)
    {
        if(direction == Vector2.up)
            return MoveAction.up;
        if(direction == Vector2.down)
            return MoveAction.down;
        if(direction == Vector2.left)
            return MoveAction.left;
        if(direction == Vector2.right)
            return MoveAction.right;
        
        Debug.Log("no listed action for following direction");
        Debug.Log(direction);
        return MoveAction.up;
    }
    public MoveAction GetAttackFromDirection(Vector2 direction)
    {
        if(direction == Vector2.up)
            return MoveAction.attackUp;
        if(direction == Vector2.down)
            return MoveAction.attackDown;
        if(direction == Vector2.left)
            return MoveAction.attackLeft;
        if(direction == Vector2.right)
            return MoveAction.attackRight;
        
        Debug.Log("no listed action for following direction");
        Debug.Log(direction);
        return MoveAction.up;
    }

    public Vector2 GetDirectionOfAction(MoveAction action)
    {
        if(action == MoveAction.up || action == MoveAction.attackUp)
            return Vector2.up;
        if(action == MoveAction.down || action == MoveAction.attackDown)
            return Vector2.down;
        if(action == MoveAction.left || action == MoveAction.attackLeft)
            return Vector2.left;
        if(action == MoveAction.right || action == MoveAction.attackRight)
            return Vector2.right;
        
        Debug.Log("unlisted action: " + action);
        return Vector2.zero;
    }

    public override int MovableSpaces()
    {
        return moveActions;
    }
}
