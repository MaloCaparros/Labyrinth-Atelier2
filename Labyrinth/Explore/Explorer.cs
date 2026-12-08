using Labyrinth.Crawl;
using Labyrinth.Items;
using Labyrinth.Tiles;

namespace Labyrinth.Explore;

public class Explorer(ICrawler crawler, Random? random = null)
{
    private readonly Random _random = random ?? new Random();
    private readonly MyInventory _bag = new();

    public event EventHandler<CrawlingEventArgs>? PositionChanged;

    public event EventHandler<CrawlingEventArgs>? DirectionChanged;
    
    public IEnumerable<ICollectable> Bag => _bag.Items;
    
    public bool GetOut(int n)
    {
        for (var i = 0; i < n && crawler.FacingTile is not Outside; i++)
        {
            if (crawler.FacingTile is Door { IsLocked: true } door)
            {
                TryKeys(door);
            }
            switch (_random.Next(3))
            {
                case 0 when crawler.FacingTile.IsTraversable:
                    var reached = crawler.FacingTile;
                    var items = crawler.Walk();
                    if (reached is not Door)
                    {
                        Collect(items);
                    }
                    Raise(PositionChanged);
                    break;
                case 1:
                    crawler.Direction.TurnLeft();
                    Raise(DirectionChanged);
                    break;
                default:
                    crawler.Direction.TurnRight();
                    Raise(DirectionChanged);
                    break;
            }
        }
        return crawler.FacingTile is Outside;
    }

    private void Collect(Inventory room)
    {
        while (room.HasItems)
        {
            _bag.MoveItemFrom(room);
        }
    }

    private void TryKeys(Door door)
    {
        for (var tries = _bag.Items.Count(); tries > 0 && !door.Open(_bag); tries--)
        {
        }
    }

    // The direction is cloned because the crawler keeps turning the same instance after the event.
    private void Raise(EventHandler<CrawlingEventArgs>? handler) =>
        handler?.Invoke(this, new CrawlingEventArgs(crawler.X, crawler.Y, (Direction)crawler.Direction.Clone()));
}
